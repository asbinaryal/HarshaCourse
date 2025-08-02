
using System.Runtime.Intrinsics.X86;

namespace Middleware.CustomMiddleWare
{
    public class MyCustomMiddleware : IMiddleware
    {
        public async Task InvokeAsync(HttpContext context, RequestDelegate next)
        {
            await context.Response.WriteAsync("Hello from MyCustomMiddleware! second\n");
            await next(context);
            await context.Response.WriteAsync("Goodbye from MyCustomMiddleware! last\n");
        }
    }
    //an extension method is a method that is getting injected into an object dynamically.
    //for example we have created a static method here.for example do something this particular method is going to be
    //injected into that particular 'app' object at runtime. but how is that possible.where we mentioned that that method
    //should be added to this object only.see what is the data type of this 'app'.it is of WebApplication type, right.
    //so this 'app' object has been created by calling this 'build' method right.so right click on build.
    //go to definition.
    public static class MyCusstomMiddlewareExtensions
    {
        public static IApplicationBuilder MyCustomMiddlewareExtensions(this IApplicationBuilder app)
        {
           return app.UseMiddleware<MyCustomMiddleware>();
        }
    }
}
