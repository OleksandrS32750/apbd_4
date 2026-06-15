using System.Collections.Generic;
using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Discounts
{
    public class SegmentDiscountRule : IDiscountRule
    {
        private static readonly Dictionary<string, (decimal Rate, string Note)> SegmentDiscounts = new()
        {
            { "SILVER",    (0.05m, "silver discount") },
            { "GOLD",      (0.10m, "gold discount") },
            { "PLATINUM",  (0.15m, "platinum discount") },
        };

        public DiscountResult Apply(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount)
        {
            string key = customer.Segment.ToUpperInvariant();

            if (key == "EDUCATION" && plan.IsEducationEligible)
                return new DiscountResult(baseAmount * 0.20m, "education discount");

            if (SegmentDiscounts.TryGetValue(key, out var entry))
                return new DiscountResult(baseAmount * entry.Rate, entry.Note);

            return new DiscountResult(0m, string.Empty);
        }
    }
}
