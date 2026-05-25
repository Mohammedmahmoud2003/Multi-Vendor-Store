using MultiVendorECommerce.Application.DTOs.Checkout;

namespace MultiVendorECommerce.Application.Interfaces;

public interface ICheckoutService
{
    Task<CheckoutPreviewDto> PreviewForUserAsync(
        Guid userId,
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken = default);

    Task<CheckoutPreviewDto> PreviewGuestAsync(
        CheckoutPreviewRequestDto request,
        CancellationToken cancellationToken = default);

    Task<CheckoutResultDto> PlaceOrderAsync(
        Guid userId,
        PlaceCheckoutDto request,
        CancellationToken cancellationToken = default);

    Task<CheckoutResultDto> PlaceGuestOrderAsync(
        GuestCheckoutDto request,
        CancellationToken cancellationToken = default);
}
