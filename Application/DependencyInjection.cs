using Application.Interfaces.Services;
using Application.Mapping;
using Application.Services;
using Application.Validators.Account;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddValidatorsFromAssembly(typeof(RegistrationDtoValidator).Assembly);
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
            services.AddScoped<IRecipeService, RecipeService>();
            services.AddScoped<IIngredientService, IngredientService>();
            services.AddScoped<ICommentService, CommentService>();
            services.AddScoped<ISubscriptionService, SubscriptionService>();
            services.AddScoped<IPlanService, PlanService>();

            return services;
        }
    }
}
