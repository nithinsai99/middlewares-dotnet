


// using middlewares.CustomMiddleware;
using midproject.middlewares;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<CustomMiddleware>();

var app = builder.Build();

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Hey All! - Call-1 \n");
    await next(context);
});

//Normal-Method
//app.UseMiddleware<CustomMiddleware>();

//Extension-Custom-Middleware(by injecting the method to the IApplicationBuilder by using method with the args of (this IApplicationBuilder app), so further it can be called over here)
//This below method injected via extension method.
app.UseCustomMiddleware();

app.Run(async (HttpContext context) =>
{
    await context.Response.WriteAsync("Hey All! - Last-Call \n");
});

app.Run();
