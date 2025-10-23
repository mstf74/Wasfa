using Application.Dtos.Stripe;

namespace Application.Interfaces.Services
{
    public interface IStripeService
    {
        public Task<string> Subscribe(StripeSubsriptionRequestDto data);
        public Task<string> GetBillingPortal(string customerId);
    }
}
