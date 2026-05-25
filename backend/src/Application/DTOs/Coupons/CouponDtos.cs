namespace MultiVendorECommerce.Application.DTOs.Coupons;

public class ValidateCouponDto
{
    public string Code { get; set; } = string.Empty;
    public decimal SubTotal { get; set; }
    public Guid? SellerId { get; set; }
}

public class CouponValidationResultDto
{
    public bool IsValid { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal DiscountAmount { get; set; }
    public bool WaivesShipping { get; set; }
    public string Message { get; set; } = string.Empty;
}
