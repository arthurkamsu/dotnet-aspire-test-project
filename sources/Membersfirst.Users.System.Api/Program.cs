using Membersfirst.Users.System.Api;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var summaries = new[]
{
    "john", "paul", "doe", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/v1/accounts/{sub}", (string sub) =>
{
    // Simulate user accounts selection based on the sub claim in the token. In a real application, we would query the database or another data source to retrieve the accounts associated with the user identified by the sub claim.
    if (!string.Equals(builder.Configuration["UserSub"], sub))
    {
        return [];
    }

    var accounts =  Enumerable.Range(1, 5).Select(index =>
        new Account
        {
            Id = index,
            Number = $"ACCT00000{index}",
            NickName = summaries[Random.Shared.Next(summaries.Length)],
            Balance = 10 * index,
            UserSub = builder.Configuration["UserSub"]!
        })
        .ToArray();

    return accounts;
})
.WithName("GetUserAccounts");

app.Run();
