using Autofac;
using Autofac.Extensions.DependencyInjection;
using Maxcred.FolhaMax.Infrastructure.Data;
using Maxcred.FolhaMax.Infrastructure.CrossCutting.IOC;
using Microsoft.EntityFrameworkCore;
using Maxcred.FolhaMax.Presentation.StartupExtensions;
using AutoMapper;
using Maxcred.FolhaMax.Infrastructure.CrossCutting.Adapter.Map;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddCustomizedDatabase(builder.Configuration);

builder.Services.AddControllers();

builder.Services.AddAutoMapper(typeof(UserMappingProfile));

builder.Host.ConfigureContainer<ContainerBuilder>(builder => builder.RegisterModule(new ModuleIOC()));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "v1");
    });
}


app.MapControllers();

app.UseHttpsRedirection();

app.Run();