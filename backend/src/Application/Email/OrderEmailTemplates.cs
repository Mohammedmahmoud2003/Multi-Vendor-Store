using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Email;

public static class OrderEmailTemplates
{
    public static string OrderPlaced(Order order, string customerName, string sellerName, string trackUrl) =>
        Wrap(
            "Order confirmed",
            $"""
            <p>Hi {customerName},</p>
            <p>Thank you for your order <strong>{order.OrderNumber}</strong> from <strong>{sellerName}</strong>.</p>
            <p>Total: <strong>{order.TotalAmount:C}</strong></p>
            <p>Current status: <strong>{order.Status}</strong></p>
            <p><a href="{trackUrl}" style="{ButtonStyle}">Track your order</a></p>
            """);

    public static string StatusChanged(
        Order order,
        OrderStatus previousStatus,
        string customerName,
        string trackUrl) =>
        Wrap(
            $"Order {order.OrderNumber} — {order.Status}",
            $"""
            <p>Hi {customerName},</p>
            <p>Your order <strong>{order.OrderNumber}</strong> status changed from
            <strong>{previousStatus}</strong> to <strong>{order.Status}</strong>.</p>
            {(order.ShippedAt.HasValue ? $"<p>Shipped on: {order.ShippedAt:MMMM d, yyyy}</p>" : "")}
            {(order.DeliveredAt.HasValue ? $"<p>Delivered on: {order.DeliveredAt:MMMM d, yyyy}</p>" : "")}
            <p><a href="{trackUrl}" style="{ButtonStyle}">View order details</a></p>
            """);

    public static string OrderCancelled(Order order, string customerName, string? reason) =>
        Wrap(
            $"Order {order.OrderNumber} cancelled",
            $"""
            <p>Hi {customerName},</p>
            <p>Your order <strong>{order.OrderNumber}</strong> has been cancelled.</p>
            {(string.IsNullOrWhiteSpace(reason) ? "" : $"<p>Reason: {reason}</p>")}
            """);

    private const string ButtonStyle =
        "display:inline-block;padding:12px 24px;background:#4f46e5;color:#fff;text-decoration:none;border-radius:8px;font-weight:600;";

    private static string Wrap(string title, string body) => $"""
        <!DOCTYPE html>
        <html>
        <head><meta charset="utf-8"/></head>
        <body style="font-family:Segoe UI,Arial,sans-serif;background:#f8fafc;padding:24px;">
          <div style="max-width:560px;margin:0 auto;background:#fff;border-radius:12px;border:1px solid #e2e8f0;padding:32px;">
            <h1 style="color:#0f172a;font-size:22px;margin:0 0 16px;">{title}</h1>
            <div style="color:#475569;font-size:15px;line-height:1.6;">{body}</div>
            <p style="color:#94a3b8;font-size:12px;margin-top:32px;">Multi-Vendor Store</p>
          </div>
        </body>
        </html>
        """;
}
