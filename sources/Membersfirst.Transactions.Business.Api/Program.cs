using Membersfirst.Transactions.Business.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

builder.Services.AddHttpClient<IUsersSystemApiClient, UsersSystemApiClient>(options =>
{
    options.BaseAddress = new Uri("http://membersfirst-users-system-api");
}).AddStandardResilienceHandler();

builder.Services.AddHttpClient<ITransactionsSystemApiClient, TransactionsSystemApiClient>(options =>
{
    options.BaseAddress = new Uri("http://membersfirst-transactions-system-api");
}).AddStandardResilienceHandler();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/v1/transactions/user/{sub}/account/{accountNumber}", async (
    string sub,
    string accountNumber,
    IUsersSystemApiClient usersSystemApiClient,
    ITransactionsSystemApiClient transactionsSystemApiClient,
    CancellationToken cancellationToken,
    int pageNumber = 1,
    int pageSize = 10) =>
{
    var userAccounts = await usersSystemApiClient.GetUserAccountsBySubAsync(sub, cancellationToken);

    if (userAccounts.Count == 0)
    {
        return Results.NotFound("No accounts found for the user.");
    }

    if (!userAccounts.Any(account => string.Equals(account.Number, accountNumber, StringComparison.InvariantCultureIgnoreCase)))
    {
        return Results.Unauthorized();
    }
    
    var transaction = await transactionsSystemApiClient.GetTransactionsByAccountNumberAsync(accountNumber, pageNumber, pageSize, cancellationToken);
    
    if (transaction is null)
    {
        return Results.NotFound("No transaction found for the provided account.");
    }
    
    return Results.Ok(transaction);
})
.WithName("GetUserTransactionsByAccountNumber");

app.Run();
