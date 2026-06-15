using System;
using System.Collections.Generic;

namespace LegacyRenewalApp
{
    public class PremiumSupportFeeCalculator
    {
        private static readonly Dictionary<string, decimal> FeesByPlan = new()
        {
            { "START",      250m },
            { "PRO",        400m },
            { "ENTERPRISE", 700m },
        };

        public decimal Calculate(string normalizedPlanCode, bool includePremiumSupport)
        {
            if (!includePremiumSupport)
                return 0m;

            if (!FeesByPlan.TryGetValue(normalizedPlanCode, out decimal fee))
                throw new ArgumentException($"No support/implementation for provided plan: {normalizedPlanCode}");

            return fee;
        }
    }
}
