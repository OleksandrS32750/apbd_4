using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Fees
{
    public class CardPaymentFeeCalculator : IPaymentFeeCalculator
    {
        public bool Supports(string normalizedPaymentMethod) => normalizedPaymentMethod == "CARD";

        public PaymentFeeResult Calculate(decimal amountBeforeFee) =>
            new(amountBeforeFee * 0.02m, "card payment fee");
    }
}
