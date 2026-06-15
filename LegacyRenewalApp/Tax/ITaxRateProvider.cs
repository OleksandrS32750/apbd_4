namespace LegacyRenewalApp.Abstractions
{
    public interface ITaxRateProvider
    {
        decimal GetRate(string country);
    }
}
