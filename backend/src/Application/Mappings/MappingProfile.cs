using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Addresses;
using MultiVendorECommerce.Application.DTOs.Categories;
using MultiVendorECommerce.Application.DTOs.Orders;
using MultiVendorECommerce.Application.DTOs.Products;
using MultiVendorECommerce.Application.DTOs.Vendors;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Enums;

namespace MultiVendorECommerce.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Product, ProductDto>()
            .ForMember(d => d.SellerName, opt => opt.MapFrom(s => s.Seller.StoreName))
            .ForMember(d => d.CategoryName, opt => opt.MapFrom(s => s.Category.Name))
            .ForMember(d => d.PrimaryImageUrl, opt => opt.MapFrom(s =>
                s.Images.OrderByDescending(i => i.IsPrimary).ThenBy(i => i.DisplayOrder)
                    .Select(i => i.ImageUrl).FirstOrDefault()));

        CreateMap<CreateProductDto, Product>()
            .ForMember(d => d.Slug, opt => opt.MapFrom(s => GenerateSlug(s.Name)));

        CreateMap<Seller, VendorDto>()
            .ForMember(d => d.Id, opt => opt.MapFrom(s => s.Id));
        CreateMap<Category, CategoryDto>();
        CreateMap<CreateCategoryDto, Category>()
            .ForMember(d => d.Slug, opt => opt.Ignore());
        CreateMap<UpdateCategoryDto, Category>()
            .ForMember(d => d.Slug, opt => opt.Ignore());

        CreateMap<ProductImage, ProductImageDto>();
        CreateMap<UpdateProductDto, Product>()
            .ForMember(d => d.Id, opt => opt.Ignore())
            .ForMember(d => d.SellerId, opt => opt.Ignore())
            .ForMember(d => d.Slug, opt => opt.Ignore());

        CreateMap<Product, ProductSummaryDto>();

        CreateMap<Address, AddressDto>()
            .ForMember(d => d.AddressType, opt => opt.MapFrom(s => s.AddressType.ToString()));

        CreateMap<CreateAddressDto, Address>()
            .ForMember(d => d.AddressType, opt => opt.MapFrom(s => ParseAddressType(s.AddressType)));

        CreateMap<UpdateAddressDto, Address>()
            .ForMember(d => d.AddressType, opt => opt.MapFrom(s => ParseAddressType(s.AddressType)));

        CreateMap<Order, OrderDetailDto>()
            .ForMember(d => d.Status, opt => opt.MapFrom(s => s.Status.ToString()))
            .ForMember(d => d.PaymentStatus, opt => opt.MapFrom(s => s.PaymentStatus.ToString()));

        CreateMap<OrderItem, OrderItemDto>();
        CreateMap<OrderStatusHistory, OrderStatusHistoryDto>()
            .ForMember(d => d.FromStatus, opt => opt.MapFrom(s => s.FromStatus.ToString()))
            .ForMember(d => d.ToStatus, opt => opt.MapFrom(s => s.ToStatus.ToString()));
    }

    private static AddressType ParseAddressType(string value) =>
        Enum.TryParse<AddressType>(value, true, out var result) ? result : AddressType.Shipping;

    private static string GenerateSlug(string name) =>
        name.ToLowerInvariant()
            .Replace(" ", "-")
            .Trim();
}
