using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using MultiVendorECommerce.Application.DTOs.Auth;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;
using MultiVendorECommerce.Domain.Interfaces;
using MultiVendorECommerce.Infrastructure.Settings;

namespace MultiVendorECommerce.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ITokenService _tokenService;
    private readonly IRefreshTokenService _refreshTokenService;
    private readonly IEmailService _emailService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly AppSettings _appSettings;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ITokenService tokenService,
        IRefreshTokenService refreshTokenService,
        IEmailService emailService,
        IUnitOfWork unitOfWork,
        IOptions<AppSettings> appSettings,
        IOptions<JwtSettings> jwtSettings)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _tokenService = tokenService;
        _refreshTokenService = refreshTokenService;
        _emailService = emailService;
        _unitOfWork = unitOfWork;
        _appSettings = appSettings.Value;
        _jwtSettings = jwtSettings.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(
        RegisterRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var role = NormalizeRole(request.Role);
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var result = await _userManager.CreateAsync(user, request.Password);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.Select(e => e.Description));
        }

        var isSellerRequest = role is UserRoles.Seller;
        var assignedRole = isSellerRequest ? UserRoles.Customer : role;
        await _userManager.AddToRoleAsync(user, assignedRole);

        if (isSellerRequest)
        {
            await _unitOfWork.Sellers.AddAsync(new Seller
            {
                UserId = user.Id,
                StoreName = request.StoreName!,
                Slug = Slugify(request.StoreName!),
                IsApproved = false,
                IsActive = true
            }, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        if (assignedRole == UserRoles.Customer)
        {
            await _unitOfWork.Carts.AddAsync(new Cart { UserId = user.Id }, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await SendConfirmationEmailAsync(user, cancellationToken);

        if (_appSettings.RequireConfirmedEmail)
        {
            return new AuthResponseDto
            {
                UserId = user.Id,
                Email = user.Email!,
                FirstName = user.FirstName,
                LastName = user.LastName,
                EmailConfirmed = false,
                RequiresEmailConfirmation = true,
                Roles = await _userManager.GetRolesAsync(user)
            };
        }

        return await IssueTokensAsync(user, null, cancellationToken);
    }

    public async Task<AuthResponseDto> LoginAsync(
        LoginRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new UnauthorizedException("Invalid email or password.");

        if (!user.IsActive || user.IsDeleted)
        {
            throw new UnauthorizedException("Account is deactivated.");
        }

        if (_appSettings.RequireConfirmedEmail && !user.EmailConfirmed)
        {
            throw new UnauthorizedException("Please confirm your email before signing in.");
        }

        var result = await _signInManager.CheckPasswordSignInAsync(user, request.Password, lockoutOnFailure: true);
        if (!result.Succeeded)
        {
            throw new UnauthorizedException(
                result.IsLockedOut
                    ? "Account locked. Try again later."
                    : "Invalid email or password.");
        }

        return await IssueTokensAsync(user, null, cancellationToken);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var (userId, _) = _tokenService.GetPrincipalFromExpiredToken(request.AccessToken);
        var storedToken = await _refreshTokenService.GetActiveByTokenAsync(request.RefreshToken, cancellationToken)
            ?? throw new UnauthorizedException("Invalid refresh token.");

        if (storedToken.UserId != userId)
        {
            throw new UnauthorizedException("Token user mismatch.");
        }

        if (!storedToken.IsActive)
        {
            throw new UnauthorizedException("Refresh token expired or revoked.");
        }

        var user = storedToken.User
            ?? await _userManager.FindByIdAsync(userId.ToString())
            ?? throw new UnauthorizedException("User not found.");

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
        var (_, rawRefresh) = await _refreshTokenService.CreateAsync(user.Id, null, cancellationToken);

        await _refreshTokenService.RevokeAsync(
            storedToken,
            null,
            _refreshTokenService.HashToken(rawRefresh),
            cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            AccessToken = accessToken,
            RefreshToken = rawRefresh,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles
        };
    }

    public async Task RevokeTokenAsync(
        Guid userId,
        RevokeTokenRequestDto request,
        string? ipAddress,
        CancellationToken cancellationToken = default)
    {
        if (!string.IsNullOrWhiteSpace(request.RefreshToken))
        {
            var token = await _refreshTokenService.GetActiveByTokenAsync(request.RefreshToken, cancellationToken);
            if (token is not null && token.UserId == userId)
            {
                await _refreshTokenService.RevokeAsync(token, ipAddress, cancellationToken: cancellationToken);
            }
        }
        else
        {
            await _refreshTokenService.RevokeAllForUserAsync(userId, ipAddress, cancellationToken);
        }
    }

    public async Task<MessageResponseDto> ForgotPasswordAsync(
        ForgotPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is not null)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var link = BuildFrontendLink("auth/reset-password",
                $"email={Uri.EscapeDataString(user.Email!)}&token={Uri.EscapeDataString(token)}");
            var body = AuthEmailTemplates.ResetPassword($"{user.FirstName} {user.LastName}", link);
            await _emailService.SendEmailAsync(user.Email!, "Reset your password", body, cancellationToken);
        }

        return new MessageResponseDto
        {
            Message = "If an account exists for that email, a password reset link has been sent."
        };
    }

    public async Task<MessageResponseDto> ResetPasswordAsync(
        ResetPasswordRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email)
            ?? throw new BadRequestException("Invalid reset request.");

        var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.Select(e => e.Description));
        }

        await _refreshTokenService.RevokeAllForUserAsync(user.Id, null, cancellationToken);

        return new MessageResponseDto { Message = "Password has been reset successfully. You can now sign in." };
    }

    public async Task<MessageResponseDto> ConfirmEmailAsync(
        ConfirmEmailRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByIdAsync(request.UserId.ToString())
            ?? throw new BadRequestException("Invalid confirmation link.");

        var result = await _userManager.ConfirmEmailAsync(user, request.Token);
        if (!result.Succeeded)
        {
            throw new BadRequestException(result.Errors.Select(e => e.Description));
        }

        return new MessageResponseDto { Message = "Email confirmed successfully. You can now sign in." };
    }

    public async Task<MessageResponseDto> ResendConfirmationAsync(
        ResendConfirmationRequestDto request,
        CancellationToken cancellationToken = default)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);
        if (user is not null && !user.EmailConfirmed)
        {
            await SendConfirmationEmailAsync(user, cancellationToken);
        }

        return new MessageResponseDto
        {
            Message = "If an unconfirmed account exists, a confirmation email has been sent."
        };
    }

    private async Task<AuthResponseDto> IssueTokensAsync(
        ApplicationUser user,
        string? ipAddress,
        CancellationToken cancellationToken,
        bool revokeExisting = true)
    {
        if (revokeExisting)
        {
            await _refreshTokenService.RevokeAllForUserAsync(user.Id, ipAddress, cancellationToken);
        }

        var roles = await _userManager.GetRolesAsync(user);
        var accessToken = await _tokenService.GenerateAccessTokenAsync(user, roles);
        var (_, rawRefresh) = await _refreshTokenService.CreateAsync(user.Id, ipAddress, cancellationToken);

        return new AuthResponseDto
        {
            UserId = user.Id,
            Email = user.Email!,
            FirstName = user.FirstName,
            LastName = user.LastName,
            AccessToken = accessToken,
            RefreshToken = rawRefresh,
            AccessTokenExpiresAt = DateTime.UtcNow.AddMinutes(_jwtSettings.AccessTokenExpirationMinutes),
            RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpirationDays),
            EmailConfirmed = user.EmailConfirmed,
            Roles = roles
        };
    }

    private async Task SendConfirmationEmailAsync(ApplicationUser user, CancellationToken cancellationToken)
    {
        var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
        var link = BuildFrontendLink("auth/confirm-email",
            $"userId={user.Id}&token={Uri.EscapeDataString(token)}");
        var body = AuthEmailTemplates.ConfirmEmail($"{user.FirstName} {user.LastName}", link);
        await _emailService.SendEmailAsync(user.Email!, "Confirm your email address", body, cancellationToken);
    }

    private string BuildFrontendLink(string path, string query) =>
        $"{_appSettings.FrontendBaseUrl.TrimEnd('/')}/{path}?{query}";

    private static string NormalizeRole(string role) =>
        role is UserRoles.Vendor ? UserRoles.Seller : role;

    private static string Slugify(string value) =>
        value.ToLowerInvariant().Replace(" ", "-").Trim();
}
