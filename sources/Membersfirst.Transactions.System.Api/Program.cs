using Membersfirst.Transactions.System.Api.Contants;
using Membersfirst.Transactions.System.Api.Endpoints;
using Membersfirst.Transactions.System.Api.Infrastructure;
using Membersfirst.Transactions.System.Api.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

builder.Services.AddPooledDbContextFactory<TransactionsContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString(DatabaseConstants.TransactionsConnectionStringName)));

builder.Services.AddSingleton<ActivitySource>(sp => new ActivitySource("Membersfirst.Transactions.System", "1.0.0"));

builder.Services.AddScoped<ITransactionsRepository, TransactionsRepository>();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapTransactionsEndpoints();

app.Run();
