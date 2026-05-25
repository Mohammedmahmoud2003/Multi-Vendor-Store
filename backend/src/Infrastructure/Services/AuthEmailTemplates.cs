namespace MultiVendorECommerce.Infrastructure.Services;

internal static class AuthEmailTemplates
{
    public static string ConfirmEmail(string displayName, string link) => $@"
<!DOCTYPE html><html><body style='font-family:Segoe UI,sans-serif'>
<h2>Confirm your email</h2>
<p>Hi {displayName},</p>
<p>Please confirm your account by clicking the link below:</p>
<p><a href='{link}' style='background:#4f46e5;color:#fff;padding:12px 24px;text-decoration:none;border-radius:6px'>Confirm Email</a></p>
<p>Or copy this URL: {link}</p>
<p>This link expires in 24 hours.</p>
</body></html>";

    public static string ResetPassword(string displayName, string link) => $@"
<!DOCTYPE html><html><body style='font-family:Segoe UI,sans-serif'>
<h2>Reset your password</h2>
<p>Hi {displayName},</p>
<p>We received a request to reset your password. Click below to choose a new password:</p>
<p><a href='{link}' style='background:#4f46e5;color:#fff;padding:12px 24px;text-decoration:none;border-radius:6px'>Reset Password</a></p>
<p>If you did not request this, you can ignore this email.</p>
</body></html>";
}
