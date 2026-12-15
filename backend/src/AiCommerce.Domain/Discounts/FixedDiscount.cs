using AiCommerce.Domain.Interfaces;

namespace AiCommerce.Domain.Discounts;

public class FixedDiscount : IDiscountPolicy
{
    private readonly decimal _amount;

    public FixedDiscount(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount)
            );
        }

        _amount = amount;
    }

    public decimal CalculateDiscount(decimal total)
    {
        return Math.Min(total, _amount);
    }
}