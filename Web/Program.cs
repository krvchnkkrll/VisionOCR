using Application;
using Assistant;
using Web;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder
    .AddApplication()
    .AddAssistant()
    .AddWeb();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapHealthChecks("/health");
app.MapControllers();
app.UseHttpsRedirection();

app.Run();
