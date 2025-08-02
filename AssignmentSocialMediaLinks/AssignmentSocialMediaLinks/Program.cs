using AssignmentSocialMediaLinks;

var builder = WebApplication.CreateBuilder(args);
//builder.Host.ConfigureAppConfiguration((hostingContext, config) => {
//    config.AddJsonFile("SocialMediaLinksConfig.json", optional: true, reloadOnChange: true);
//});
builder.Services.AddControllersWithViews();

builder.Services.Configure<SocialMediaLinksOptions> 
    (builder.Configuration.GetSection("SocialMediaLinks"));


var app = builder.Build();
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
