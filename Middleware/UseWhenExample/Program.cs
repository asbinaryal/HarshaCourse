var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseWhen
    (context=>
context.Request.Query.ContainsKey("username"),
app => {
    app.Use(async (context, next) =>
    {
        await context.Response.WriteAsync("Hello from the UseWhen middleware!\n");
        await next(context);
    });
});
app.Run(async Context =>
{
    await Context.Response.WriteAsync("Hello from the USE ONLY middleware!\n");
});


app.Run();
