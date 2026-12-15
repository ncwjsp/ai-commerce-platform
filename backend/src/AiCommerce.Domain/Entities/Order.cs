using AiCommerce.Domain.Interfaces;

namespace AiCommerce.Domain.Entities;

public class Order
{
    private readonly List<OrderItem> _items = new();

    public Guid Id { get; }
    public DateTime CreatedAt { get; }

    public IReadOnlyList<OrderItem> Items =>
        _items.AsReadOnly();

    public decimal Total =>
        _items.Sum(item => item.Subtotal);

    public Order()
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
    }

    public void AddProduct(Product product, int quantity)
    {
        ArgumentNullException.ThrowIfNull(product);

        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        var existingQuantity = _items
            .Where(item => item.ProductId == product.Id)
            .Sum(item => item.Quantity);

        if (quantity > product.Stock - existingQuantity)
        {
            throw new InvalidOperationException(
                "Insufficient stock."
            );
        }

        var orderItem = new OrderItem(product, quantity);

        _items.Add(orderItem);
    }

    public decimal CalculateTotal(IDiscountPolicy discountPolicy)
    {
        ArgumentNullException.ThrowIfNull(discountPolicy);

        decimal total = Total;

        decimal discount =
            discountPolicy.CalculateDiscount(total);

        if (discount < 0 || discount > total)
        {
            throw new InvalidOperationException(
                "Invalid discount amount."
            );
        }

        return total - discount;
    }

    public int GetTotalQuantity()
    {
        return _items.Sum(item => item.Quantity);
    }
}