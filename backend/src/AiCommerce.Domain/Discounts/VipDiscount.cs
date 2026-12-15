using AiCommerce.Domain.Interfaces;

namespace AiCommerce.Domain.Discounts;

public class VipDiscount : IDiscountPolicy
{
    public decimal CalculateDiscount(decimal total)
    {
        decimal percentage =
            total >= 5000m ? 0.15m : 0.05m;

        return Math.Round(
            total * percentage,
            2,
            MidpointRounding.AwayFromZero
        );
    }
}