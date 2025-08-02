
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Primitives;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.Run(async (HttpContext context)=>
{
//    Query Strings: Passing Parameters in URLs

//A query string is a way to pass parameters to a server within the URL itself. It starts with a question mark(?) and follows the path in the URL. Each parameter is a key - value pair, separated by an equals sign(=), and multiple parameters are separated by ampersands(&).

//Example:

/*example.com/products?category=electronics&brand=apple*/
      //READING REQUEST HEADERS
      //context.Response.Headers["Content-type"] = "text/html";

    //   if( context.Request.Headers.ContainsKey("User-Agent"))
    //    {
    //        string userAgent = context.Request.Headers["User-Agent"];
    //        await context.Response.WriteAsync($"<h1>{userAgent}</h1>");
    //    }

    //READING RESPONSE BODY
    StreamReader reader = new  StreamReader(context.Request.Body);
   string body= await reader.ReadToEndAsync();
   Dictionary<string, StringValues> queryDict= QueryHelpers.ParseQuery(body);
    if(queryDict.ContainsKey("firstName"))
    {
        string firstName = queryDict["firstName"][0];
        await context.Response.WriteAsync(firstName);
    }
    // Handle multiple age values
    if (queryDict.ContainsKey("age"))
    {
        StringValues ageValues = queryDict["age"];
        foreach (var age in ageValues)
        {
            await context.Response.WriteAsync($"Age: {age}\n");
        }
    }

});

app.Run();
