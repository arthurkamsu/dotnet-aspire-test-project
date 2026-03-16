using Microsoft.EntityFrameworkCore;

namespace Membersfirst.Transactions.System.Api.Infrastructure;

internal class TransactionsContext(DbContextOptions<TransactionsContext> options) : DbContext(options)
{
    public DbSet<Entities.Transaction> Transactions => Set<Entities.Transaction>();
}
