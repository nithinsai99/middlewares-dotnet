namespace midproject.middlewares
{
    public class CustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("This is from -- custom-middleware - starts");
            await next(context);
            await context.Response.WriteAsync("This is from -- custom-middleware - ends");
        }
    }
}
