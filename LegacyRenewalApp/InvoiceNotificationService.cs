using LegacyRenewalApp.Abstractions;

namespace LegacyRenewalApp
{
    public class InvoiceNotificationService
    {
        private readonly IBillingGateway _billingGateway;

        public InvoiceNotificationService(IBillingGateway billingGateway)
        {
            _billingGateway = billingGateway;
        }

        public void Notify(Customer customer, RenewalInvoice invoice)
        {
            if (string.IsNullOrWhiteSpace(customer.Email))
                return;

            string subject = "Subscreption renewal";
            string body =
                $"{customer.FullName}, renewal plan {invoice.PlanCode} " +
                $"is ready,Final amount: {invoice.FinalAmount:F2}.";

            _billingGateway.SendEmail(customer.Email, subject, body);
        }
    }
}
