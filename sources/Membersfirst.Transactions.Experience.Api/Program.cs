
using Membersfirst.Transactions.Experience.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Scalar.AspNetCore;
using System.Security.Claims;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Authority is the URL of the token issuer. In this case, it's the Identity API running locally.
        options.Authority = "MemberFirst.Identity";
        options.Audience = "membersfirst-transactions-experience-api";
        // For local development with self-signed certs or HTTP use, allow non-HTTPS metadata.
        options.RequireHttpsMetadata = false;
        options.TokenValidationParameters = new Microsoft.IdentityModel.Tokens.TokenValidationParameters
        {
            ValidateAudience = false,
            ValidateIssuer = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new Microsoft.IdentityModel.Tokens.SymmetricSecurityKey(System.Text.Encoding.UTF8.GetBytes(builder.Configuration["TokenSigningKey"]!))
        };
     });

builder.Services.AddHttpClient<IBusinessApiClient, BusinessApiClient>(client =>
{
    client.BaseAddress = new Uri("http://membersfirst-transactions-business-api");
}).AddStandardResilienceHandler();

builder.Services.AddAuthorization();

builder.Services.AddOpenApi();

var app = builder.Build();

app.UseAuthentication();

app.UseAuthorization();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.MapScalarApiReference();

    app.UseDeveloperExceptionPage();
}

app.UseWebAppDefaults();

app.MapGet("/v1/web/transactions/account/{account:required:length(7,15)}", async (
    HttpContext httpContext,
    IBusinessApiClient businessApiClient,
    string account,
    CancellationToken cancellationToken,
    int pageNumber = 1,
    int pageSize = 10) =>
{
    var userSub = httpContext.User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;

    var result = await businessApiClient.GetUserTransactionByAccountAsync(userSub, account, pageNumber, pageSize, cancellationToken);

    return result.Items.Count != 0 ? Results.Ok(result) : Results.NoContent();
})
.WithName("GetTheUserTransactionByAccountNumber")
.RequireAuthorization();

app.MapGet("/v1/web/transactions/{id:required:length(7,15)}", async (HttpContext httpContext, IBusinessApiClient businessApiClient, string id, CancellationToken cancellationToken) =>
{
    var userSub = httpContext.User.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;

    var transaction = await businessApiClient.GetUserTransactionByIdAsync(userSub, id, cancellationToken);

    return transaction != null ? Results.Ok(transaction) : Results.NotFound();
})
.WithName("GetTheUserTransactionById")
.RequireAuthorization();

app.Run();
