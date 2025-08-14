namespace midproject.middlewares
{
    public class CustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("This is from -- custom-middleware - starts\n");
            await next(context);
            await context.Response.WriteAsync("This is from -- custom-middleware - ends\n");
        }
    }

    //created a class to make-sure, extension class is created.
    public static class CustomMiddlewareExtension
    {
        //Here what I need to do ? IApplicationBuilder - need to be a return type for sure.
        //Mistakes - 1. need to be static member, it means as it will belong only to class but not to the objects. 
        //static class cannot initiate the objects
        public static IApplicationBuilder UseCustomMiddleware(this IApplicationBuilder app)
        {
            return app.UseMiddleware<CustomMiddleware>();
        }
    }
}
