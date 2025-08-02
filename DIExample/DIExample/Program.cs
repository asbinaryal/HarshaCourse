using Autofac;
using Autofac.Extensions.DependencyInjection;
using ServiceContracts;
using Services;

var builder = WebApplication.CreateBuilder(args);
builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder.Services.AddControllersWithViews();
//builder.Services.Add(new ServiceDescriptor(
//    typeof(ICitiesService),
//    typeof(CitiesService),
//    ServiceLifetime.Transient
//    ));

builder.Services.AddTransient<ICitiesService, CitiesService>();

//builder.Host.ConfigureContainer<ContainerBuilder>(ContainerBuilder =>
//{
//    ContainerBuilder.RegisterType<CitiesService>()
//        .As<ICitiesService>()
//        .InstancePerLifetimeScope();
//});//equivalent to add scoped service

var app = builder.Build();
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();

app.Run();
