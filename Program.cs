using MyApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();

var app = builder.Build();

// Use custom logging middleware
app.UseMiddleware<RequestLoggingMiddleware>();

// Enable routing
app.UseRouting();

// Map controllers
app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});

app.Run();
