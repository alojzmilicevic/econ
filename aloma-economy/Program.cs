using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using aloma_economy.api.Core;
using aloma_economy.Features.Auth;
using aloma_economy.Features.Expense;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;

var builder = WebApplication.CreateBuilder(args);

// AWS + DynamoDB services
builder.Services.AddAWSService<IAmazonDynamoDB>();
builder.Services.AddScoped<IDynamoDBContext, DynamoDBContext>();

// Feature registrations
builder.Services.AddAuthFeature();
builder.Services.AddExpenseFeature();

// Swagger / API Explorer
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Controllers
builder.Services.AddControllers();

// Register authenticator + custom auth handler
builder.Services.AddScoped<IApiAuthenticator, ApiAuthenticator>();

builder.Services
    .AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = "CustomCookieAuth";
        options.DefaultChallengeScheme = "CustomCookieAuth";
    })
    .AddScheme<AuthenticationSchemeOptions, PerRequestAuthHandler>("CustomCookieAuth", _ => { });

// Authorization (optional fallback policy)
builder.Services.AddAuthorization(options =>
{
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Weather API V1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseRouting();

// Important: Authentication first, then Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();