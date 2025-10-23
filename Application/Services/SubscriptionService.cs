using Application.Dtos.Stripe;
using Application.Dtos.Subscription;
using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using AutoMapper;
using Domain.Entities;


namespace Application.Services
{
    public class SubscriptionService:ISubscriptionService
    {
        private readonly IGenericRepo<Subscrption> _repo;
        private readonly IMapper _mapper;
        public SubscriptionService(IGenericRepo<Subscrption> repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task Add(SubscriptionRequestDto data)
        {
            if (data.PlanId == 0 || data.UserID == 0)
                return;
            var subscription = _mapper.Map<Subscrption>(data);
            await _repo.AddAsync(subscription);
        }
        public async Task DeActive(string StripeSubscribtionId)
        {
            var subscription = (await _repo.GetFilterAsync(s => s.StripeSubscriptionId == StripeSubscribtionId && s.IsActive == true)).FirstOrDefault();
            if (subscription is not null)
            {
                subscription.IsActive = false;
                await _repo.UpdateAsync(subscription);
            }
        }
    }
}
