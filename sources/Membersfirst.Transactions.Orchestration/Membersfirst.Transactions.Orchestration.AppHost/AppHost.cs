using Microsoft.Data.SqlClient;
using Microsoft.Extensions.DependencyInjection;

var builder = DistributedApplication.CreateBuilder(args);

var saPassword = builder.Configuration["Services:Sapassword"] ?? throw new Exception("SA pawword missing.");

var defaultUserSub = builder.Configuration["Services:DefaultUserSub"] ?? throw new Exception("Default user SUB missing.");

var defaultUserName = builder.Configuration["Services:DefaultUserName"] ?? throw new Exception("Default user name missing.");

var defaultUserPassword = builder.Configuration["Services:DefaultUserPassword"] ?? throw new Exception("Default user password missing.");

var defaultTokenSigningKey = builder.Configuration["Services:DefaultTokenSigningKey"] ?? throw new Exception("Default token signing key missing.");

var passwordParameter = builder.AddParameter("password", secret: true, value: saPassword);

var sqlServer = builder.AddSqlServer("sqlServer", port: 1433, password: passwordParameter)
    //.WithImageTag("2019-latest")
    //.WithLifetime(ContainerLifetime.Persistent)
    .WithContainerName("memberfirst-project-sql-server")
    .WithHostPort(1433)
    .WithEnvironment("ACCEPT_EULA", "Y").WithDataVolume();

var transactionDatabase = sqlServer.AddDatabase("transactions")
    .WithConnectionProperty("TrustServerCertificate", "True")
    .WithConnectionProperty("Encrypt", "False")
    .WithConnectionProperty("MultipleActiveResultSets", "True")
    .WithConnectionProperty("Connection Timeout", "90")
    .OnResourceReady(async (res, connEvent, cancellationToken) =>
{
    var transactionDbSeedingScript = await File.ReadAllTextAsync("../../../sql-scripts/create-transactions-table-and-seed-sql-ver.sql", cancellationToken);

    var transactionDbConnectionString = await res.ConnectionStringExpression.GetValueAsync(CancellationToken.None);

    using var connection = new SqlConnection(transactionDbConnectionString);

    await connection.OpenAsync(cancellationToken);

    using var command = new SqlCommand(transactionDbSeedingScript, connection);

    await command.ExecuteNonQueryAsync(cancellationToken);
});

var userSubParameterForUsersSystemAndIdentityApi = builder.AddParameter("subParameter", defaultUserSub);

var userNameParameterForIdentityApi = builder.AddParameter("userNameParameterForIdentityApi", defaultUserName);

var passwordParameterForIdentityApi = builder.AddParameter("passwordParameterForIdentityApi", defaultUserPassword);

var tokenSigningKeyParameterForIdentityApi = builder.AddParameter("tokenSigningKeyParameterForIdentityApi", defaultTokenSigningKey);

var identityApi = builder.AddProject<Projects.Membersfirst_Identity>("membersfirst-identity")
    .WithEnvironment("InMemoryUserNameForIdentityApi", userNameParameterForIdentityApi)
    .WithEnvironment("InMemoryPasswordForIdentityApi", passwordParameterForIdentityApi)
    .WithEnvironment("TokenSigningKey", tokenSigningKeyParameterForIdentityApi)
    .WithEnvironment("UserSub", userSubParameterForUsersSystemAndIdentityApi);

var userAccountsSystemApi = builder.AddProject<Projects.Membersfirst_Users_System_Api>("membersfirst-users-system-api")
    .WithEnvironment("UserSub", userSubParameterForUsersSystemAndIdentityApi);

var transactionsSystemApi = builder.AddProject<Projects.Membersfirst_Transactions_System_Api>("membersfirst-transactions-system-api")
    .WithReference(transactionDatabase)
    .WaitFor(transactionDatabase);

var businessApi = builder.AddProject<Projects.Membersfirst_Transactions_Business_Api>("membersfirst-transactions-business-api")
    .WithReference(transactionsSystemApi)
    .WithReference(userAccountsSystemApi)
    .WaitFor(transactionsSystemApi)
    .WaitFor(userAccountsSystemApi);

builder.AddProject<Projects.Membersfirst_Transactions_Experience_Api>("membersfirst-transactions-experience-api")
    .WithReference(businessApi)
    .WaitFor(identityApi)
    .WaitFor(businessApi)
    .WithEnvironment("TokenSigningKey", tokenSigningKeyParameterForIdentityApi);

var app = builder.Build();

app.Run();