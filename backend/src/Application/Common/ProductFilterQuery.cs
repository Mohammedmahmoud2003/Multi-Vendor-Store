namespace MultiVendorECommerce.Application.Common;

public class ProductFilterQuery : PaginationQuery
{
    public Guid? CategoryId { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public double? MinRating { get; set; }
    public bool? IsFeatured { get; set; }
    public bool InStockOnly { get; set; }
    public Guid? SellerId { get; set; }
}
