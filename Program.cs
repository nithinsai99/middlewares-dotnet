


// using middlewares.CustomMiddleware;
using midproject.middlewares;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<CustomMiddleware>();

var app = builder.Build();

app.UseMiddleware<CustomMiddleware>();

app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Hey All!");
});

app.Run();
