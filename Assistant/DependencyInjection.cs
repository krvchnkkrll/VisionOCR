using Assistant.Contracts.Services;
using Assistant.Options;
using Assistant.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Assistant;

public static class DependencyInjection
{
    public static IHostApplicationBuilder AddAssistant(this IHostApplicationBuilder builder)
    {
        builder.Services.AddOptions<AssistantOptions>().BindConfiguration("Assistant");

        builder.Services.AddTransient<IAssistantService, AssistantService>();

        return builder;
    }
}