using Routing.CustomConstraints;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRouting(options =>
{
    options.ConstraintMap.Add("months", typeof(MonthsCustomConstraint));
});
var app = builder.Build();
app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.Map("files/{filename}.{extension}", async context =>
    {
        await context.Response.WriteAsync("File requested");
    });
    endpoints.Map("employee/profile/{Name:length(3,8)=no name}"
        , async context =>
    {
        var name = context.Request.RouteValues["Name"];
        await context.Response.WriteAsync($"Employee Name={name}\n");

    });
    endpoints.Map("products/details/{id:int?}", async context =>
    {
        if (context.Request.RouteValues.ContainsKey("id"))
        {
            int id = Convert.ToInt32(context.Request.RouteValues["id"]);
            await context.Response.WriteAsync($"Product ID={id} \n");
        }
        else {

            await context.Response.WriteAsync("Product ID not provided\n");
        }
    });
    endpoints.Map("daily-report/{reportdate:datetime}", async context =>
    {
        DateTime datedd = Convert.ToDateTime(context.Request.RouteValues["reportdate"]);
        context.Response.WriteAsync($"Daily report for {datedd.ToShortDateString()}");
    });
    endpoints.Map("cities/{cityId:guid}", async context =>
    {
        Guid cityId = Guid.Parse(context.Request.RouteValues["cityId"].ToString());
        await context.Response.WriteAsync($"City ID={cityId}\n");
    });
    endpoints.Map("sales-report/{year:int:min(1900)}/{month:months}", async context =>
    {
        int year = Convert.ToInt32(context.Request.RouteValues["year"]);
        string? month=Convert.ToString(context.Request.RouteValues["month"]);
        await context.Response.WriteAsync($"Sales report for {month} {year}\n");


    });
});
    app.Run(async context =>
    {
        await context.Response.WriteAsync($"Request received at{context.Request.Path}\n");
    });
app.Run();