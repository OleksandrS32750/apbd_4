using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Fees
{
    public class PayPalPaymentFeeCalculator : IPaymentFeeCalculator
    {
        public bool Supports(string normalizedPaymentMethod) => normalizedPaymentMethod == "PAYPAL";

        public PaymentFeeResult Calculate(decimal amountBeforeFee) =>
            new(amountBeforeFee * 0.035m, "paypal fee");
    }
}
