using Application.Dtos.Stripe;
using Application.Dtos.Subscription;
using Application.Interfaces.Services;
using Application.Settings;
using Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Stripe;
using Stripe.Checkout;
using Wasfa.Helpers;

namespace Wasfa.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class subscriptionController : ControllerBase
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IUserService _userService;
        private readonly IStripeService _stripeService;
        private readonly IPlanService _planService;
        private readonly StripeSettings _stripeSettings;

        public subscriptionController(
            ISubscriptionService subscriptionService,
            IUserService userService,
            IPlanService planService,
            IStripeService stripeService,
            IOptions<StripeSettings> stripeSettings
        )
        {
            _subscriptionService = subscriptionService;
            _userService = userService;
            _stripeService = stripeService;
            _planService = planService;
            _stripeSettings = stripeSettings.Value;
        }

        [HttpPost]
        public async Task<IActionResult> Subscribe(string PriceId)
        {
            var subsribtion = new StripeSubsriptionRequestDto();
            subsribtion.StripePriceId = PriceId;
            subsribtion.StripecustomerId = UserClaims.GetStripecustomerId(User);
            subsribtion.UserId = UserClaims.GetUserId(User);
            if (string.IsNullOrEmpty(subsribtion.StripecustomerId))
            {
                subsribtion.UserEmail = UserClaims.GetUserEmail(User);
                subsribtion.UserName = UserClaims.GetUserName(User);
                subsribtion.StripecustomerId = null;
            }
            var url = await _stripeService.Subscribe(subsribtion);
            return Ok(url);
        }

        [HttpGet("BillingPortal")]
        public async Task<IActionResult> BillingPortal()
        {
            var customerId = UserClaims.GetStripecustomerId(User);
            if (string.IsNullOrEmpty(customerId))
            {
                return BadRequest("Customer not found");
            }
            var url = await _stripeService.GetBillingPortal(customerId);
            return Ok(url);
        }

        [HttpPost("WebHook")]
        [AllowAnonymous]
        public async Task<IActionResult> WebHook()
        {
            try
            {
                var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
                var stripeEvent = EventUtility.ConstructEvent(
                    json,
                    Request.Headers["Stripe-Signature"],
                    _stripeSettings.WebhoockSecret,
                    throwOnApiVersionMismatch: false
                );
                switch (stripeEvent.Type)
                {
                    case EventTypes.CustomerSubscriptionCreated:
                        var subscription = stripeEvent.Data.Object as Subscription;
                        await AddSubscription(subscription);
                        break;
                    case EventTypes.CustomerSubscriptionDeleted:
                        var deletedSubscription = stripeEvent.Data.Object as Subscription;
                        await _subscriptionService.DeActive(deletedSubscription.Id);
                        break;
                }
                return Ok();
            }
            catch (Exception e)
            {
                Console.WriteLine($"error: {e.Message}");
                return BadRequest();
            }
        }

        private async Task AddSubscription(Subscription subscription)
        {
            var userId = await _userService.GetIdByStripeCustomerID(subscription.CustomerId);
            var planId = await _planService.GetIdByPriceId(subscription.Items.Data[0].Price.Id);
            await _subscriptionService.Add(
                new SubscriptionRequestDto()
                {
                    PlanId = planId,
                    UserID = userId,
                    StripeSubscriptionId = subscription.Id,
                    StartDate = subscription.StartDate,
                    EndDate = subscription.StartDate.AddDays(30),
                }
            );
        }
    }
}
