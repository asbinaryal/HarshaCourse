using System.Collections.Immutable;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var countries = new Dictionary<int, string>
{
   {1, "United States"},
    {2, "Canada"},
    {3, "United Kingdom"},
    {4, "India"},
    {5, "Japan"}
};

app.UseRouting();
app.UseEndpoints(async endpoints =>
{
    endpoints.Map("/countries", async context=>
    {
         context.Response.WriteAsync("Countries:\n");
        foreach(var country in countries)
        {
            await context.Response.WriteAsync($"{country.Key}: {country.Value}\n");

        }
    });
    endpoints.Map("/countries/{id:int:range(1,100)}", async context =>
    {
       
        int id = Convert.ToInt32(context.Request.RouteValues["id"]);
        if(id>0 && id <6)
        { 
            string country = countries[id];
            await context.Response.WriteAsync($"Country {id}: {country}");
        }
        else 
        { 

            await context.Response.WriteAsync("Country not found..... error");
        }
    
        endpoints.MapGet("/countries/{countryID:min(101)}", async context =>
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("The CountryID should be between 1 and 100 - min");
        });

    });
});

app.UseStaticFiles();

app.MapGet("/", () => "Hello World!");

app.Run();
