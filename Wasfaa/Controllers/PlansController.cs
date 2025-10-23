using Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Wasfa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly IPlanService _planService;
        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var plans = await _planService.GetAll();
            return Ok(plans);
        }
    }
}
