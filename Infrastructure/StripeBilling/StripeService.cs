using Application.Dtos.Stripe;
using Application.Interfaces.Services;
using Application.Settings;
using Infrastructure.Identity;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.BillingPortal;
using Stripe.Checkout;
using Stripe.FinancialConnections;

namespace Infrastructure.StripeBilling
{
    public class StripeService : IStripeService
    {
        private readonly StripeSettings _stripeSettings;
        private readonly Stripe.Checkout.SessionService _sessionService;
        private readonly Stripe.BillingPortal.SessionService _billingPortalService;
        private readonly CustomerService _customerService;
        private readonly IUserService _userService;

        public StripeService(
            IOptions<StripeSettings> stripeSettings,
            Stripe.Checkout.SessionService sessionService,
            Stripe.BillingPortal.SessionService billingPortalService,
            CustomerService customerService,
            IUserService userService
        )
        {
            _stripeSettings = stripeSettings.Value;
            _sessionService = sessionService;
            _billingPortalService = billingPortalService;
            _customerService = customerService;
            _userService = userService;
            StripeConfiguration.ApiKey = _stripeSettings.SecretKey;
        }

        public async Task<string> Subscribe(StripeSubsriptionRequestDto data)
        {
            string? customerId = data.StripecustomerId;
            if (customerId is null)
            {
                var customerOptions = new CustomerCreateOptions
                {
                    Name = data.UserName,
                    Email = data.UserEmail,
                };
                var customer = await _customerService.CreateAsync(customerOptions);
                customerId = customer.Id;
                await _userService.AddStripeUserId(customerId, data.UserId);
            }
            var options = new Stripe.Checkout.SessionCreateOptions
            {
                Mode = "subscription",
                Customer = customerId,
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions { Price = data.StripePriceId, Quantity = 1 },
                },
                SuccessUrl = $"{_stripeSettings.ApiBase}/Stripe/Sucess",
                CancelUrl = $"{_stripeSettings.ApiBase}/Stripe/Cancel",
            };
            var session = await _sessionService.CreateAsync(options);
            return session.Url;
        }

        public async Task<string> GetBillingPortal(string customerId)
        {
            var options = new Stripe.BillingPortal.SessionCreateOptions
            {
                Customer = customerId,
                ReturnUrl = $"{_stripeSettings.ApiBase}/Stripe/Return",
            };
            var session = await _billingPortalService.CreateAsync(options);
            return session.Url;
        }
    }
}
