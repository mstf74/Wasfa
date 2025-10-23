using Application.Dtos.Subscription;

namespace Application.Interfaces.Services
{
    public interface ISubscriptionService
    {
        public Task Add(SubscriptionRequestDto data);
        public Task DeActive( string StripeSubscribtionId);
    }
}
