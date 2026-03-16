using Ardalis.Specification;
using Ardalis.Specification.EntityFrameworkCore;
using Membersfirst.Transactions.System.Api.Entities;
using Membersfirst.Transactions.System.Api.Infrastructure.Specifications;
using Membersfirst.Transactions.System.Api.Utilities;
using Microsoft.EntityFrameworkCore;

namespace Membersfirst.Transactions.System.Api.Infrastructure.Repositories
{
    internal interface ITransactionsRepository
    {
        /// <summary>
        /// Asynchronously retrieves a transaction by its unique identifier.
        /// </summary>
        /// <remarks>An exception may be thrown if the provided identifier is invalid or if an error
        /// occurs during retrieval.</remarks>
        /// <param name="id">The unique identifier of the transaction to retrieve. This value cannot be null or empty.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the transaction if found;
        /// otherwise, null.</returns>
        Task<Transaction?> GetTransactionByIdAsync(string id, CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously retrieves a paginated collection of transactions that match the specified filter criteria.
        /// </summary>
        /// <param name="queryCollection">A dictionary containing key-value pairs that specify the fields and corresponding values to filter the
        /// transactions. Each key represents a transaction field name, and each value specifies the filter to apply for
        /// that field.</param>
        /// <param name="pageNumber">The zero-based index of the page to retrieve. Must be greater than or equal to zero.</param>
        /// <param name="pageSize">The number of transactions to include in each page. Must be greater than zero.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a tuple with a read-only
        /// collection of transactions matching the filter criteria and the total count of matching transactions. The
        /// collection may be empty if no transactions match the criteria.</returns>
        Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByFieldsAsync(
            Dictionary<string, string> queryCollection,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously retrieves a paged collection of transactions for the specified account number.
        /// </summary>
        /// <remarks>If the specified account number does not exist, the method returns an empty
        /// collection. Pagination is supported through the pageNumber and pageSize parameters.</remarks>
        /// <param name="accountNumber">The account number for which to retrieve transactions. This parameter cannot be null or empty.</param>
        /// <param name="pageNumber">The page number to retrieve. Must be greater than 0.</param>
        /// <param name="pageSize">The number of transactions to include in each page. Must be greater than 0.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a tuple with a read-only
        /// collection of transactions for the specified page and the total count of transactions available for the
        /// account.</returns>
        Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByAccountNumberAsync(
            string accountNumber,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        /// <summary>
        /// Asynchronously retrieves a paginated collection of transactions that occurred within the specified date and
        /// time range.
        /// </summary>
        /// <param name="start">The start date and time of the range for which to retrieve transactions. This value must not be in the
        /// future.</param>
        /// <param name="end">The end date and time of the range for which to retrieve transactions. This value must be greater than
        /// <paramref name="start"/>.</param>
        /// <param name="pageNumber">The page number to retrieve. Must be greater than or equal to 1.</param>
        /// <param name="pageSize">The number of transactions to include in each page. Must be greater than 0.</param>
        /// <param name="cancellationToken">A cancellation token that can be used to cancel the asynchronous operation.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a tuple with a read-only
        /// collection of transactions matching the specified date range and the total count of matching transactions.</returns>
        Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByDateRangeAsync(
            DateTimeOffset start,
            DateTimeOffset end,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
    }

    /// <summary>
    /// Provides methods for accessing and managing transaction data within the application.
    /// </summary>
    /// <remarks>This repository is designed to facilitate retrieval of transactions based on various
    /// criteria, including account number and date range. It supports pagination for efficient data handling.</remarks>
    /// <param name="transactionsContextFactory">The context used to interact with the underlying database for transaction operations.</param>
    internal class TransactionsRepository(IDbContextFactory<TransactionsContext> transactionsContextFactory) : ITransactionsRepository
    {
        private static readonly Func<TransactionsContext, string, CancellationToken, Task<Transaction?>> _getTransactionByIdAsync =
            EF.CompileAsyncQuery((TransactionsContext context, string id, CancellationToken ct) =>
                context.Transactions.FirstOrDefault<Transaction>(x => x.Id == id));

        public Task<Transaction?> GetTransactionByIdAsync(string id, CancellationToken cancellationToken)
        {
            using var transactionsContext = transactionsContextFactory.CreateDbContext();

            return _getTransactionByIdAsync(transactionsContext, id, cancellationToken);
        }

        public async Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByAccountNumberAsync(
            string accountNumber,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var getTransactionsByAccountNumberSpecification = new GetTransactionsByAccountNumberSpecification(accountNumber);

            return await GetTransactionsByQueryAsync(
                transactionsContextFactory, 
                getTransactionsByAccountNumberSpecification, 
                pageNumber, 
                pageSize, 
                cancellationToken).ConfigureAwait(false);
        }

        public async Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByDateRangeAsync(
            DateTimeOffset start,
            DateTimeOffset end,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var getTransactionsByDateRangeSpecification = new GetTransactionsByDateRangeSpecification(start, end);

            return await GetTransactionsByQueryAsync(
                transactionsContextFactory, 
                getTransactionsByDateRangeSpecification, 
                pageNumber, 
                pageSize, 
                cancellationToken).ConfigureAwait(false);
        }

        public Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByFieldsAsync(
            Dictionary<string, string> queryCollection,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            //var transactionsContext = transactionsContextFactory.CreateDbContext();

            //IQueryable<Transaction> query = transactionsContext.Transactions.AsNoTracking();

            //IQueryBuilder queryBuilder = new QueryBuilder(query);

            //queryBuilder = queryBuilder.ApplyFilters(queryCollection);

            //return GetTransactionsByQueryAsync(queryBuilder.Build(), pageNumber, pageSize, cancellationToken);

            throw new NotImplementedException();
        }

        private static async Task<(IReadOnlyCollection<Transaction> Transactions, int ToTalCount)> GetTransactionsByQueryAsync(
            IDbContextFactory<TransactionsContext> contextFactory,
            ISpecification<Transaction> specification,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var taskTotalCount = GetTotalCountAsync();

            var taskItems = GetItemsAsync();

            await Task.WhenAll(taskTotalCount, taskItems).ConfigureAwait(false);

            return (taskItems.Result, taskTotalCount.Result);

            async Task<int> GetTotalCountAsync()
            {
                await using var countContext = contextFactory.CreateDbContext();

                return await countContext.Transactions
                    .AsNoTracking()
                    .WithSpecification(specification)
                    .CountAsync(cancellationToken)
                    .ConfigureAwait(false);
            }

            async Task<IReadOnlyCollection<Transaction>> GetItemsAsync()
            {
                await using var itemsContext = contextFactory.CreateDbContext();

                return await itemsContext.Transactions
                    .AsNoTracking()
                    .WithSpecification(specification)
                    .OrderBy(t => t.ActivityDate)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken)
                    .ConfigureAwait(false);
            }
        }
    }
}
