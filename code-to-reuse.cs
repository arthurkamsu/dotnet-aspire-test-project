
var databasePath = "../../../data/transactions.db";

var transactionsDbConnectionString = $"Data Source={databasePath}";

if (File.Exists(databasePath))
{
    using var conn = new SqliteConnection(transactionsDbConnectionString);

    try
    {
        conn.Open();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error opening database connection: {ex.Message}");

        throw;
    }
    finally
    {
        conn.Close();
    }
}
else
{
    using var conn = new SqliteConnection(transactionsDbConnectionString);

    try
    {
        conn.Open();

        var scriptPath = "../../../sql-scripts/create-transactions-table-and-seed.sql";

        if (File.Exists(scriptPath))
        {
            var script = File.ReadAllText(scriptPath);

            using var cmd = conn.CreateCommand();

            cmd.CommandText = script;

            cmd.ExecuteNonQuery();
        }
        else
        {
            throw new FileNotFoundException($"Database initialization script not found at the following path: {scriptPath}");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error initializing database: {ex.Message}");

        throw;
    }
    finally
    {
        conn.Close();
    }
}

var sqliteDb = builder.AddParameter("sqlite-db-conn", transactionsDbConnectionString);