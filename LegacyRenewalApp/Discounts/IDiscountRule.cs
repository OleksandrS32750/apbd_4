namespace LegacyRenewalApp.Abstractions
{
    public interface IDiscountRule
    {
        DiscountResult Apply(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount);
    }

    public record DiscountResult(decimal Amount, string Note);
}
