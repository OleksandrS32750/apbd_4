using System;
using System.Collections.Generic;
using System.Text;
using LegacyRenewalApp.Abstractions;
using LegacyRenewalApp.Discounts;
using LegacyRenewalApp.Fees;
using LegacyRenewalApp.Tax;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private const decimal MinimumDiscountedSubtotal = 300m;
        private const decimal MinimumFinalAmount = 500m;

        private readonly ICustomerRepository _customerRepository;
        private readonly ISubscriptionPlanRepository _planRepository;
        private readonly IBillingGateway _billingGateway;
        private readonly ITaxRateProvider _taxRateProvider;
        private readonly IEnumerable<IPaymentFeeCalculator> _paymentFeeCalculators;
        private readonly PremiumSupportFeeCalculator _supportFeeCalculator;
        private readonly RenewalInputValidator _validator;
        private readonly InvoiceNotificationService _notificationService;

        // Default constructor to not change code in LegacyRenewalAppConsumer (used there without any arguments)
        public SubscriptionRenewalService()
            : this(
                new CustomerRepository(),
                new SubscriptionPlanRepository(),
                new BillingGatewayAdapter(),
                new CountryTaxRateProvider(),
                new IPaymentFeeCalculator[]
                {
                    new CardPaymentFeeCalculator(),
                    new BankTransferPaymentFeeCalculator(),
                    new PayPalPaymentFeeCalculator(),
                    new InvoicePaymentFeeCalculator(),
                })
        {
        }

        public SubscriptionRenewalService(
            ICustomerRepository customerRepository,
            ISubscriptionPlanRepository planRepository,
            IBillingGateway billingGateway,
            ITaxRateProvider taxRateProvider,
            IEnumerable<IPaymentFeeCalculator> paymentFeeCalculators)
        {
            _customerRepository = customerRepository;
            _planRepository = planRepository;
            _billingGateway = billingGateway;
            _taxRateProvider = taxRateProvider;
            _paymentFeeCalculators = paymentFeeCalculators;
            _supportFeeCalculator = new PremiumSupportFeeCalculator();
            _validator = new RenewalInputValidator();
            _notificationService = new InvoiceNotificationService(billingGateway);
        }

        public RenewalInvoice CreateRenewalInvoice(
            int customerId,
            string planCode,
            int seatCount,
            string paymentMethod,
            bool includePremiumSupport,
            bool useLoyaltyPoints)
        {
            _validator.Validate(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();

            var customer = _customerRepository.GetById(customerId);
            var plan = _planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            var (discountAmount, discountNotes) = ApplyDiscounts(customer, plan, seatCount, baseAmount, useLoyaltyPoints);

            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            string minimumNote = string.Empty;
            if (subtotalAfterDiscount < MinimumDiscountedSubtotal)
            {
                subtotalAfterDiscount = MinimumDiscountedSubtotal;
                minimumNote = "minimum discounted subtotal applied";
            }

            decimal supportFee = _supportFeeCalculator.Calculate(normalizedPlanCode, includePremiumSupport);
            string supportNote = includePremiumSupport ? "premium support included" : string.Empty;

            decimal prePaymentAmount = subtotalAfterDiscount + supportFee;
            var (paymentFee, paymentNote) = ResolvePaymentFee(normalizedPaymentMethod, prePaymentAmount);

            decimal taxBase = prePaymentAmount + paymentFee;
            decimal taxRate = _taxRateProvider.GetRate(customer.Country);
            decimal taxAmount = taxBase * taxRate;
            decimal finalAmount = taxBase + taxAmount;

            string finalMinimumNote = string.Empty;
            if (finalAmount < MinimumFinalAmount)
            {
                finalAmount = MinimumFinalAmount;
                finalMinimumNote = "minimum invoice amount applied";
            }

            string notes = BuildNotes(discountNotes, minimumNote, supportNote, paymentNote, finalMinimumNote);

            var invoice = new RenewalInvoice
            {
                InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{normalizedPlanCode}",
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2, MidpointRounding.AwayFromZero),
                DiscountAmount = Math.Round(discountAmount, 2, MidpointRounding.AwayFromZero),
                SupportFee = Math.Round(supportFee, 2, MidpointRounding.AwayFromZero),
                PaymentFee = Math.Round(paymentFee, 2, MidpointRounding.AwayFromZero),
                TaxAmount = Math.Round(taxAmount, 2, MidpointRounding.AwayFromZero),
                FinalAmount = Math.Round(finalAmount, 2, MidpointRounding.AwayFromZero),
                Notes = notes,
                GeneratedAt = DateTime.UtcNow
            };

            _billingGateway.SaveInvoice(invoice);
            _notificationService.Notify(customer, invoice);

            return invoice;
        }

        private (decimal total, IEnumerable<string> notes) ApplyDiscounts(
            Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints)
        {
            var rules = new List<IDiscountRule>
            {
                new SegmentDiscountRule(),
                new LoyaltyYearsDiscountRule(),
                new TeamSizeDiscountRule(),
                new LoyaltyPointsDiscountRule(useLoyaltyPoints),
            };

            decimal total = 0m;
            var notes = new List<string>();

            foreach (var rule in rules)
            {
                var result = rule.Apply(customer, plan, seatCount, baseAmount);
                total += result.Amount;
                if (!string.IsNullOrEmpty(result.Note))
                    notes.Add(result.Note);
            }

            return (total, notes);
        }

        private (decimal fee, string note) ResolvePaymentFee(string normalizedPaymentMethod, decimal amount)
        {
            foreach (var calculator in _paymentFeeCalculators)
            {
                if (calculator.Supports(normalizedPaymentMethod))
                {
                    var result = calculator.Calculate(amount);
                    return (result.Fee, result.Note);
                }
            }

            throw new ArgumentException("Unsupported payment method");
        }

        private static string BuildNotes(
            IEnumerable<string> discountNotes,
            string minimumNote,
            string supportNote,
            string paymentNote,
            string finalMinimumNote)
        {
            var sb = new StringBuilder();

            foreach (var note in discountNotes)
                AppendNote(sb, note);

            AppendNote(sb, minimumNote);
            AppendNote(sb, supportNote);
            AppendNote(sb, paymentNote);
            AppendNote(sb, finalMinimumNote);

            return sb.ToString().TrimEnd();
        }

        private static void AppendNote(StringBuilder sb, string note)
        {
            if (!string.IsNullOrEmpty(note))
                sb.Append(note).Append("; ");
        }
    }
}
