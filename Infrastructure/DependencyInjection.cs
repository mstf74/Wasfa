using System.Net;
using System.Net.Mail;
using System.Text;
using Application.Interfaces.Repositries;
using Application.Interfaces.Services;
using Application.Settings;
using Domain.Entities;
using Infrastructure.Emails;
using Infrastructure.EntityFrameWork;
using Infrastructure.EntityFrameWork.Repositries;
using Infrastructure.Identity;
using Infrastructure.StripeBilling;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfraStructure(
            this IServiceCollection services,
            IConfiguration configuration
        )
        {
            var solutionRoot = Directory
                .GetParent(Directory.GetCurrentDirectory())!
                .FullName;
            // identity and Jwt
            var jwtsettings = configuration.GetSection("Jwt").Get<JwtSettings>();
            var emailSettings = configuration.GetSection("Email").Get<EmailSettings>();
            var templateRoot = Path.Combine(
                solutionRoot,
                "Infrastructure",
                "Emails",
                "Templates"
            );
            services.AddDbContext<AppDbContext>(options =>
            {
                options.UseNpgsql(configuration.GetConnectionString("Development"));
            });
            services
                .AddIdentity<ApplicationUser, IdentityRole<int>>(options =>
                {
                    options.User.RequireUniqueEmail = true;
                    options.User.AllowedUserNameCharacters =
                        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-_.";
                })
                .AddEntityFrameworkStores<AppDbContext>()
                .AddDefaultTokenProviders();
            var secretKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtsettings.Key));
            var tokenValidationParameter = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateIssuerSigningKey = true,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,
                IssuerSigningKey = secretKey,
                ValidIssuer = jwtsettings.Issuer,
                ValidAudience = jwtsettings.Audience,
            };
            services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = tokenValidationParameter;
                });
            services.AddAuthorization();

            // fleunt email 
            services
                .AddFluentEmail(emailSettings.SenderEmail, emailSettings.SenderName)
                .AddRazorRenderer(templateRoot)
                .AddSmtpSender(
                    new SmtpClient(emailSettings.SmtpHost)
                    {
                        Port = emailSettings.SmtpPort,
                        Credentials = new NetworkCredential(
                            emailSettings.SmtpUser,
                            emailSettings.SmtpPassword
                        ),
                        EnableSsl = true,
                    }
                );

            //Configurations
            services.Configure<JwtSettings>(configuration.GetSection("Jwt"));
            services.Configure<AppUrls>(configuration.GetSection("AppUrls"));
            services.Configure<StripeSettings>(configuration.GetSection("Stripe"));

            // Repositries and Services
            services.AddScoped(typeof(IGenericRepo<>), typeof(GenericRepo<>));
            services.AddScoped<IRecipeRepo, RecipeRepo>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<IStripeService, StripeService>();
            // Stripe Services
            services.AddScoped<Stripe.Checkout.SessionService>();
            services.AddScoped<Stripe.BillingPortal.SessionService>();
            services.AddScoped<Stripe.CustomerService>();

            return services;
        }
    }
}
