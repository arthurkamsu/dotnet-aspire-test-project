using Microsoft.EntityFrameworkCore;
using Membersfirst.Transactions.System.Api.Entities;
using Membersfirst.Transactions.System.Api.Infrastructure;
using Membersfirst.Transactions.System.Api.Infrastructure.Repositories;

namespace Membersfirst.Transactions.System.Api.Tests
{
    public class TransactionsEndpointsTests
    {
        private static TransactionsContext CreateContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<TransactionsContext>()
                .UseInMemoryDatabase(dbName)
                .Options;

            return new TransactionsContext(options);
        }

        [Fact]
        public async Task GetTransactionById_ReturnsTransaction()
        {
            using var ctx = CreateContext(nameof(GetTransactionById_ReturnsTransaction));

            var tx = new Transaction
            {
                Id = "TX000001",
                AccountNumber = "ACCT0001",
                ActivityDate = DateTimeOffset.UtcNow,
                TracerNumber = "TR0001",
                MicrAccountNumber = "MICR000000001",
                ConfirmationNumber = "CNF000001",
                SubActionCode = "SA1",
                ActionCode = "AC1",
                SourceCode = "SRC1"
            };

            ctx.Transactions.Add(tx);
            await ctx.SaveChangesAsync();

            var repo = new TransactionsRepository(ctx);

            var result = await repo.GetTransactionByIdAsync("TX000001", CancellationToken.None);

            Assert.NotNull(result);
            Assert.Equal("ACCT0001", result!.AccountNumber);
        }

        [Fact]
        public async Task GetTransactionsByAccountNumber_Paging_Works()
        {
            using var ctx = CreateContext(nameof(GetTransactionsByAccountNumber_Paging_Works));

            for (int i = 1; i <= 25; i++)
            {
                ctx.Transactions.Add(new Transaction
                {
                    Id = $"TX{i:D6}",
                    AccountNumber = i <= 15 ? "ACCT_A" : "ACCT_B",
                    ActivityDate = DateTimeOffset.UtcNow.AddDays(-i),
                    TracerNumber = $"TR{i:D6}",
                    MicrAccountNumber = $"MICR{i:D9}",
                    ConfirmationNumber = $"CNF{i:D6}",
                    SubActionCode = "SA",
                    ActionCode = "AC",
                    SourceCode = "SRC"
                });
            }

            await ctx.SaveChangesAsync();

            var repo = new TransactionsRepository(ctx);

            var (itemsPage1, total1) = await repo.GetTransactionsByAccountNumberAsync("ACCT_A", 1, 10, CancellationToken.None);
            var (itemsPage2, total2) = await repo.GetTransactionsByAccountNumberAsync("ACCT_A", 2, 10, CancellationToken.None);

            Assert.Equal(total1, total2);
            Assert.Equal(15, total1);
            Assert.Equal(10, itemsPage1.Count);
            Assert.Equal(5, itemsPage2.Count);
        }

        [Fact]
        public async Task GetTransactionsByDateRange_FiltersCorrectly()
        {
            using var ctx = CreateContext(nameof(GetTransactionsByDateRange_FiltersCorrectly));

            var now = DateTimeOffset.UtcNow;

            for (int i = 0; i < 10; i++)
            {
                ctx.Transactions.Add(new Transaction
                {
                    Id = $"TX{i:D6}",
                    AccountNumber = "ACCT_DATE",
                    ActivityDate = now.AddDays(-i),
                    TransactionAmount = i * 100m,
                    TracerNumber = $"TR{i:D6}",
                    MicrAccountNumber = $"MICR{i:D9}",
                    ConfirmationNumber = $"CNF{i:D6}",
                    SubActionCode = "SA",
                    ActionCode = "AC",
                    SourceCode = "SRC"
                });
            }

            await ctx.SaveChangesAsync();

            var repo = new TransactionsRepository(ctx);

            var start = now.AddDays(-5);
            var end = now;

            var (items, total) = await repo.GetTransactionsByDateRangeAsync(start, end, 1, 20, CancellationToken.None);

            Assert.Equal(6, total); // days 0..5 inclusive
            Assert.Equal(6, items.Count);
        }
    }
}
