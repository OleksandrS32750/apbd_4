using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp.Fees
{
    public class BankTransferPaymentFeeCalculator : IPaymentFeeCalculator
    {
        public bool Supports(string normalizedPaymentMethod) => normalizedPaymentMethod == "BANK_TRANSFER";

        public PaymentFeeResult Calculate(decimal amountBeforeFee) =>
            new(amountBeforeFee * 0.01m, "bank transfer fee");
    }
}
