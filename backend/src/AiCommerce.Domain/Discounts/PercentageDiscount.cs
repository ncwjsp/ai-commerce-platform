using AiCommerce.Domain.Interfaces;

namespace AiCommerce.Domain.Discounts;

public class PercentageDiscount : IDiscountPolicy
{
    private readonly decimal _percentage;

    public PercentageDiscount(decimal percentage)
    {
        if (percentage < 0 || percentage > 100)
        {
            throw new ArgumentOutOfRangeException(
                nameof(percentage)
            );
        }

        _percentage = percentage;
    }

    public decimal CalculateDiscount(decimal total)
    {
        return Math.Round(
            total * _percentage / 100m,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}