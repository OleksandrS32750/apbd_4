using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Discounts
{
    public class LoyaltyPointsDiscountRule : IDiscountRule
    {
        private const int MaxPointsToUse = 200;
        private readonly bool _useLoyaltyPoints;

        public LoyaltyPointsDiscountRule(bool useLoyaltyPoints)
        {
            _useLoyaltyPoints = useLoyaltyPoints;
        }

        public DiscountResult Apply(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount)
        {
            if (!_useLoyaltyPoints || customer.LoyaltyPoints <= 0)
                return new DiscountResult(0m, string.Empty);

            int pointsToUse = customer.LoyaltyPoints > MaxPointsToUse ? MaxPointsToUse : customer.LoyaltyPoints;
            return new DiscountResult(pointsToUse, $"loyalty_points used:{pointsToUse}");
        }
    }
}
