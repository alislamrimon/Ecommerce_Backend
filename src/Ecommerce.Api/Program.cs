using Ecommerce.Api.Extensions;
using Ecommerce.Infrastructure.Context;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Trust forwarded headers from reverse proxies / load balancers (typical on cloud deployments) when the immediate client is not localhost.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

builder.Services.RegisterServices(builder.Configuration);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();

// Add services to the container.
var app = builder.Build();

//Auto Migration Apply On Runtime
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<EcommerceDbContext>();
    dbContext.Database.Migrate();
    dbContext.SeedData();
}


// Configure the HTTP request pipeline.
// Must run first so Request.Scheme/Host match the public HTTPS URL Twilio used (e.g. your cloud domain behind a reverse proxy or load balancer).
app.UseForwardedHeaders();

app.ConfigureSwagger();

app.UseHttpsRedirection();
app.UseAuthentication();

app.UseAuthorization();
app.UseCors
    (x =>
    x.AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader()
    );

app.MapControllers();


app.Run();
