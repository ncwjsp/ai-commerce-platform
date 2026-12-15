namespace AiCommerce.Domain.Entities;

using AiCommerce.Domain.Interfaces;


public class Product
{
    public Guid Id { get; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public Guid CategoryId { get; }

    public Product(
        string name,
        decimal price,
        int stock,
        Guid categoryId)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name is required.",
                nameof(name)
            );
        }

        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(price),
                "Price must be greater than zero."
            );
        }

        if (stock < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(stock),
                "Stock cannot be negative."
            );
        }

        if (categoryId == Guid.Empty)
        {
            throw new ArgumentException(
                "Category ID is required.",
                nameof(categoryId)
            );
        }

        Id = Guid.NewGuid();
        Name = name.Trim();
        Price = price;
        Stock = stock;
        CategoryId = categoryId;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException(
                "Product name is required.",
                nameof(name)
            );
        }

        Name = name.Trim();
    }

    public void ChangePrice(decimal newPrice)
    {
        if (newPrice <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(newPrice),
                "Price must be greater than zero."
            );
        }

        Price = newPrice;
    }

    public void IncreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        Stock = checked(Stock + quantity);
    }

    public void DecreaseStock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(quantity),
                "Quantity must be greater than zero."
            );
        }

        if (quantity > Stock)
        {
            throw new InvalidOperationException(
                "Insufficient stock."
            );
        }

        Stock -= quantity;
    }

    public bool IsInStock()
    {
        return Stock > 0;
    }

    public void ApplyDiscount(decimal percentage)
    {
        if (percentage <= 0 || percentage >= 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage)
            );
        }

        decimal newPrice = Math.Round(
        Price * (1 - percentage / 100m),
        2,
        MidpointRounding.AwayFromZero
        );

        ChangePrice(newPrice);

    }
}