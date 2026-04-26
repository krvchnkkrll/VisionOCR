using Application.Contracts.Services;
using Application.Options;
using Application.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Application;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddApplication(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<RecognitionOptions>().BindConfiguration("RecognitionOptions");
        
        builder.Services.AddScoped<IRecognitionService, RecognitionService>();
        
        return builder;
    }
}