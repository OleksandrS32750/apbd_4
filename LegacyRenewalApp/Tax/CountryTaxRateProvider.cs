using System.Collections.Generic;
using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Tax
{
    public class CountryTaxRateProvider : ITaxRateProvider
    {
        private const decimal DefaultRate = 0.20m;

        private static readonly Dictionary<string, decimal> Rates = new()
        {
            { "Poland",         0.23m },
            { "Germany",        0.19m },
            { "Czech Republic", 0.21m },
            { "Norway",         0.25m },
        };

        public decimal GetRate(string country) =>
            Rates.TryGetValue(country, out decimal rate) ? rate : DefaultRate;
    }
}
