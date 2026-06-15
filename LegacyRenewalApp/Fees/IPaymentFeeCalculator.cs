namespace LegacyRenewalApp.Abstractions
{
    public interface IPaymentFeeCalculator
    {
        bool Supports(string normalizedPaymentMethod);
        PaymentFeeResult Calculate(decimal amountBeforeFee);
    }

    public record PaymentFeeResult(decimal Fee, string Note);
}
