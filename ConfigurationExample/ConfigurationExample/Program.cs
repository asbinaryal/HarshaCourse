using ConfigurationExample;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews
    ();
//Supply as object of WeatherApiOptions (with 'weatherapi' section) as a service
builder.Services.Configure<WeatherApiOptions>
    (builder.Configuration.GetSection("weatherapi"));

//Load MyOwnConfig.json
builder.Host.ConfigureAppConfiguration((hostingContext, config) =>
{
    config.AddJsonFile("MyOwnConfig.json", optional: true, reloadOnChange: true);
}); 
var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();
//app.UseEndpoints(endpoints=>
//{
//endpoints.Map("/context", async context =>
//    {
//        await context.Response.WriteAsync(app.Configuration["MyKey"] + "\n");
//        await context.Response.WriteAsync(app.Configuration.GetValue<string>("MyKey"));

//    });
//});



app.MapControllers();


app.Run();
