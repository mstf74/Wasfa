using Application.Helpers;
using Domain.Entities;

namespace Application.Interfaces.Services
{
    public interface IPlanService
    {
        public Task<List<Plan>> GetAll();
        public Task<OperationResult<Plan>> GetById(int id);
        public Task<int> GetIdByPriceId(string priceId);
    }
}
