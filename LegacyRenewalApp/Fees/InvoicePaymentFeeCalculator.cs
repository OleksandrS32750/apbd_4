using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Fees
{
    public class InvoicePaymentFeeCalculator : IPaymentFeeCalculator
    {
        public bool Supports(string normalizedPaymentMethod) => normalizedPaymentMethod == "INVOICE";

        public PaymentFeeResult Calculate(decimal amountBeforeFee) =>
            new(0m, "invoice payment");
    }
}
