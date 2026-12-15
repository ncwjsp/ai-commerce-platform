namespace AiCommerce.Domain.Interfaces;

public interface IDiscountPolicy
{
    decimal CalculateDiscount(decimal total);
}