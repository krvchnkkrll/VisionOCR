namespace Web;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddWeb(this IHostApplicationBuilder builder)
    {
        builder.Services.AddHttpContextAccessor();
        builder.Services.AddCorsConfiguration(builder.Configuration);
        builder.Services.AddControllers();
        builder.Services.AddHttpClient();
        builder.Services.AddHealthChecks();

        return builder;
    }
    
    private static IServiceCollection AddCorsConfiguration(this IServiceCollection services,
        IConfiguration configuration)
    {
        var corsAllowOrigins = configuration.GetSection("CorsAllowedOrigins").Get<string[]>();

        services.AddCors(options =>
        {
            options.AddPolicy("default", policyBuilder =>
            {
                if (corsAllowOrigins != null)
                    policyBuilder
                        .WithOrigins(corsAllowOrigins)
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();
            });
        });

        return services;
    }
}