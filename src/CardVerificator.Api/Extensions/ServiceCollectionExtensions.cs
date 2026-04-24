using CardVerificator.Api.Authentication;
using CardVerificator.Api.Connectors;
using CardVerificator.Api.Options;
using CardVerificator.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi;
using System.Reflection;
using System.Threading.RateLimiting;

namespace CardVerificator.Api.Extensions;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = "CardVerificator API", Version = "v1" });
            c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory,
                $"{Assembly.GetExecutingAssembly().GetName().Name}.xml"));
            c.AddSecurityDefinition("Basic", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Basic",
                In = ParameterLocation.Header,
                Description = "Basic Authorization header. Example: \"Basic {base64(username:password)}\""
            });
            c.AddSecurityRequirement(doc => new OpenApiSecurityRequirement
            {
                { new OpenApiSecuritySchemeReference("Basic", doc), [] }
            });
        });
        return services;
    }

    public static IServiceCollection AddSecurity(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AuthOptions>()
            .BindConfiguration("Auth")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        var tokenLimit = configuration.GetValue<int>("RateLimit:TokenLimit", 10);
        var replenishmentPeriodSeconds = configuration.GetValue<int>("RateLimit:ReplenishmentPeriodSeconds", 1);
        var tokensPerPeriod = configuration.GetValue<int>("RateLimit:TokensPerPeriod", 2);

        services.AddRateLimiter(options =>
        {
            options.AddPolicy("tokenBucket", context =>
            {
                var userName = context.User.Identity?.Name ?? "anonymous";
                return RateLimitPartition.GetTokenBucketLimiter(userName, _ => new TokenBucketRateLimiterOptions
                {
                    TokenLimit = tokenLimit,
                    ReplenishmentPeriod = TimeSpan.FromSeconds(replenishmentPeriodSeconds),
                    TokensPerPeriod = tokensPerPeriod,
                    AutoReplenishment = true
                });
            });
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        });

        services.AddAuthentication("Basic")
            .AddScheme<AuthenticationSchemeOptions, BasicAuthenticationHandler>("Basic", null);
        services.AddAuthorization();

        return services;
    }

    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddOptions<CardProviderOptions>()
            .BindConfiguration("CardProvider")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<CacheOptions>()
            .BindConfiguration("Cache")
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHttpClient<CardProviderConnector>((sp, client) =>
        {
            client.BaseAddress = new Uri(sp.GetRequiredService<IOptions<CardProviderOptions>>().Value.BaseUrl);
        }).AddStandardResilienceHandler();
        services.AddTransient<ICardProviderConnector>(sp => sp.GetRequiredService<CardProviderConnector>());
        services.AddTransient<CardService>();

        return services;
    }
}
