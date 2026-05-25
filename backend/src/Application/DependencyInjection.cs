using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Application.Services;

namespace MultiVendorECommerce.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = Assembly.GetExecutingAssembly();

        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);

        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IAddressService, AddressService>();
        services.AddScoped<IWishlistService, WishlistService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IOrderNotificationService, OrderNotificationService>();
        services.AddScoped<ISellerPortalService, SellerPortalService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IReviewService, ReviewService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<ICouponService, CouponService>();
        services.AddScoped<IAdminCouponService, AdminCouponService>();
        services.AddScoped<IAdminAnalyticsService, AdminAnalyticsService>();
        services.AddScoped<IBannerService, BannerService>();
        services.AddScoped<ICheckoutService, CheckoutService>();
        services.AddScoped<PaymentService>();
        services.AddScoped<IPaymentService>(sp => sp.GetRequiredService<PaymentService>());
        services.AddScoped<IPaymentWebhookHandler>(sp => sp.GetRequiredService<PaymentService>());

        return services;
    }
}
