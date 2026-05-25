using AutoMapper;
using MultiVendorECommerce.Application.DTOs.Cart;
using MultiVendorECommerce.Application.Exceptions;
using MultiVendorECommerce.Application.Interfaces;
using MultiVendorECommerce.Domain.Entities;
using MultiVendorECommerce.Domain.Interfaces;

namespace MultiVendorECommerce.Application.Services;

public class CartService : ICartService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CartService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CartDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        return await MapCartAsync(cart.Id, cancellationToken);
    }

    public async Task<CartItemDto> AddItemAsync(
        Guid userId,
        AddToCartItemDto request,
        CancellationToken cancellationToken = default)
    {
        var product = await GetActiveProductAsync(request.ProductId, cancellationToken);

        if (request.Quantity < 1)
        {
            throw new BadRequestException("Quantity must be at least 1.");
        }

        if (product.StockQuantity < request.Quantity)
        {
            throw new BadRequestException($"Only {product.StockQuantity} items available in stock.");
        }

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var existingItems = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id, cancellationToken);

        var existing = existingItems.FirstOrDefault(i => i.ProductId == request.ProductId);
        if (existing is not null)
        {
            var newQty = existing.Quantity + request.Quantity;
            if (newQty > product.StockQuantity)
            {
                throw new BadRequestException($"Only {product.StockQuantity} items available in stock.");
            }

            existing.Quantity = newQty;
            existing.UnitPrice = product.Price;
            await _unitOfWork.Repository<CartItem>().UpdateAsync(existing, cancellationToken);
        }
        else
        {
            var item = new CartItem
            {
                CartId = cart.Id,
                ProductId = product.Id,
                Quantity = request.Quantity,
                UnitPrice = product.Price
            };
            await _unitOfWork.Repository<CartItem>().AddAsync(item, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        var cartDto = await MapCartAsync(cart.Id, cancellationToken);
        return cartDto.Items.First(i => i.ProductId == request.ProductId);
    }

    public async Task<CartItemDto> UpdateQuantityAsync(
        Guid userId,
        Guid productId,
        UpdateCartItemQuantityDto request,
        CancellationToken cancellationToken = default)
    {
        if (request.Quantity < 1)
        {
            throw new BadRequestException("Quantity must be at least 1.");
        }

        var product = await GetActiveProductAsync(productId, cancellationToken);
        if (request.Quantity > product.StockQuantity)
        {
            throw new BadRequestException($"Only {product.StockQuantity} items available in stock.");
        }

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id && i.ProductId == productId, cancellationToken);

        var item = items.FirstOrDefault()
            ?? throw new NotFoundException("Cart item", productId);

        item.Quantity = request.Quantity;
        item.UnitPrice = product.Price;
        await _unitOfWork.Repository<CartItem>().UpdateAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var cartDto = await MapCartAsync(cart.Id, cancellationToken);
        return cartDto.Items.First(i => i.ProductId == productId);
    }

    public async Task RemoveItemAsync(
        Guid userId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id && i.ProductId == productId, cancellationToken);

        var item = items.FirstOrDefault()
            ?? throw new NotFoundException("Cart item", productId);

        await _unitOfWork.Repository<CartItem>().DeleteAsync(item, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task ClearAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id, cancellationToken);

        foreach (var item in items)
        {
            await _unitOfWork.Repository<CartItem>().DeleteAsync(item, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<CartDto> MergeGuestCartAsync(
        Guid userId,
        MergeGuestCartDto request,
        CancellationToken cancellationToken = default)
    {
        foreach (var line in request.Items.Where(i => i.Quantity > 0))
        {
            try
            {
                await AddItemAsync(userId, new AddToCartItemDto
                {
                    ProductId = line.ProductId,
                    Quantity = line.Quantity
                }, cancellationToken);
            }
            catch (BadRequestException)
            {
                // Skip invalid merge lines (out of stock, etc.)
            }
        }

        return await GetCartAsync(userId, cancellationToken);
    }

    public async Task<int> GetItemCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var carts = await _unitOfWork.Carts.FindAsync(c => c.UserId == userId && !c.IsDeleted, cancellationToken);
        var cart = carts.FirstOrDefault();
        if (cart is null)
        {
            return 0;
        }

        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cart.Id, cancellationToken);

        return items.Sum(i => i.Quantity);
    }

    private async Task<Cart> GetOrCreateCartAsync(Guid userId, CancellationToken cancellationToken)
    {
        var carts = await _unitOfWork.Carts.FindAsync(c => c.UserId == userId && !c.IsDeleted, cancellationToken);
        var cart = carts.FirstOrDefault();
        if (cart is not null)
        {
            return cart;
        }

        cart = new Cart { UserId = userId };
        await _unitOfWork.Carts.AddAsync(cart, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return cart;
    }

    private async Task<CartDto> MapCartAsync(Guid cartId, CancellationToken cancellationToken)
    {
        var items = await _unitOfWork.Repository<CartItem>()
            .FindAsync(i => i.CartId == cartId, cancellationToken);

        var ordered = items.OrderByDescending(i => i.CreatedAt).ToList();
        var summaries = await ProductCatalogHelper.MapProductSummariesAsync(
            _unitOfWork,
            _mapper,
            ordered.Select(i => i.ProductId),
            cancellationToken);

        var summaryLookup = summaries.ToDictionary(p => p.Id);

        var itemDtos = ordered.Select(i => new CartItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            LineTotal = i.UnitPrice * i.Quantity,
            Product = summaryLookup.GetValueOrDefault(i.ProductId)
        }).ToList();

        return new CartDto
        {
            Id = cartId,
            ItemCount = itemDtos.Sum(i => i.Quantity),
            SubTotal = itemDtos.Sum(i => i.LineTotal),
            Items = itemDtos
        };
    }

    private async Task<Product> GetActiveProductAsync(Guid productId, CancellationToken cancellationToken)
    {
        var products = await _unitOfWork.Products.FindAsync(
            p => p.Id == productId && !p.IsDeleted && p.IsActive,
            cancellationToken);

        return products.FirstOrDefault()
            ?? throw new NotFoundException(nameof(Product), productId);
    }
}
