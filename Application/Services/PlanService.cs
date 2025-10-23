using Application.Helpers;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using Domain.Entities;

namespace Application.Services
{
    public class PlanService:IPlanService
    {
        private readonly IGenericRepo<Plan> _repo;

        public PlanService(IGenericRepo<Plan> repo)
        {
            _repo = repo;
        }

        public async Task<OperationResult<Plan>> GetById(int id)
        {
            var plan = await _repo.GetByIdAsync(id);
            if (plan is null)
                return OperationResult<Plan>.FailureResult(new[] { "no plan found" });
            return OperationResult<Plan>.SuccessResult(plan);
        }

        public async Task<List<Plan>> GetAll()
        {
            var plans = await _repo.GetFilterAsync(filter: p => p.IsActive == true);
            return plans.ToList();
        }

        public async Task<int> GetIdByPriceId(string priceId)
        {
            var plan = await _repo.GetFilterAsync(filter: p => p.StripePriceId == priceId);
            var planId = plan.FirstOrDefault()?.Id ?? 0;
            return planId;
        }
    }
}
