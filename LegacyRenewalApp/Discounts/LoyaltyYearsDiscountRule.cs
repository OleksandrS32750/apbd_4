using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Discounts
{
    public class LoyaltyYearsDiscountRule : IDiscountRule
    {
        public DiscountResult Apply(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount)
        {
            if (customer.YearsWithCompany >= 5)
                return new DiscountResult(baseAmount * 0.07m,"premium loyalty discount");

            if (customer.YearsWithCompany >= 2)
                return new DiscountResult(baseAmount * 0.03m,"basic loyalty discount");

            return new DiscountResult(0m, string.Empty);
        }
    }
}
