using StocksAssignment;
using StocksAssignment.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddHttpClient();
builder.Services.AddScoped<FinnhubServices>();
builder.Services.Configure<DataOptions>(builder.Configuration.GetSection(nameof(DataOptions)));

var app = builder.Build();


app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.Run();
