namespace MultiVendorECommerce.Application.DTOs.Products;

public class UpdateInventoryDto
{
    public int StockQuantity { get; set; }
    public int LowStockThreshold { get; set; } = 5;
}
