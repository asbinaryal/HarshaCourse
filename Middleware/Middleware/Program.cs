using Middleware.CustomMiddleWare;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddTransient<MyCustomMiddleware>();
var app = builder.Build();

app.MapGet("/", () => "Hello World!");
//app.Run(async (HttpContext context) =>
//{
//   await context.Response.WriteAsync("Hello from the middleware!");
//});

//app.Run(async(HttpContext context)=>
//    {
//   await context.Response.WriteAsync("Hello from the second middleware!");

//});

app.Use(async (HttpContext context, RequestDelegate next) =>
{
    await context.Response.WriteAsync("Hello from the first middleware!\n");
    await next(context);
});
//second middleware
//app.MyCustomMiddlewareExtensions();
app.UseMiddleware();
app.Run(async (HttpContext asdf) =>
{
   await asdf.Response.WriteAsync("Hello from the third middleware!\n");

});



app.Run();
