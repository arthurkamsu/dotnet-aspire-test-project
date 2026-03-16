using Membersfirst.Transactions.System.Api.Dtos;
using Membersfirst.Transactions.System.Api.Entities;
using Membersfirst.Transactions.System.Api.Infrastructure.Repositories;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Membersfirst.Transactions.System.Api.Endpoints;

internal static class TransactionsEndpoints
{
    public static RouteGroupBuilder MapTransactionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("v1/transactions")
            .WithTags("Transactions");

        group.MapGet("{id}", GetTransactionsById)
            .WithName(nameof(GetTransactionsById))
            .WithDescription("Retrieve transactions by Id.");

        group.MapGet("search", async (HttpContext context, ITransactionsRepository transactionsRepository, CancellationToken cancellation)
                => await GetTransactionsByFields(context.Request.Query, transactionsRepository, cancellation))
            .WithName(nameof(GetTransactionsByFields))
            .WithDescription("Search and retrieve transactions by any field (support multiple query params).");

        group.MapGet("account/{accountNumber}", GetTransactionsByAccountNumber)
            .WithName(nameof(GetTransactionsByAccountNumber))
            .WithDescription("Retrieve transactions by account number.");

        group.MapGet("daterange", GetTransactionsByDateRange)
            .WithName(nameof(GetTransactionsByDateRange))
            .WithDescription("Retrieve transactions date range.");

        return group;
    }

    static async Task<Results<Ok<Transaction>, NotFound>> GetTransactionsById(
        string id,
        ITransactionsRepository transactionsRepository,
        CancellationToken cancellationToken,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var transaction = await transactionsRepository.GetTransactionByIdAsync(id, cancellationToken)
            .ConfigureAwait(false);

        return transaction is not null ? TypedResults.Ok(transaction) : TypedResults.NotFound();
    }

    static async Task<Results<Ok<GetTransactionsPaginatedResponse<Transaction>>, NoContent>> GetTransactionsByFields(
        IQueryCollection queryCollection,
        ITransactionsRepository transactionsRepository,
        CancellationToken cancellationToken)
    {
        const string pageNumberKey = "pageNumber";

        const string pageSizeKey = "pageSize";

        var pageNumberValue = 1;

        var pageSizeValue = 10;

        if(queryCollection.TryGetValue(pageNumberKey, out var pageNumberString))
        {
            _ = int.TryParse(pageNumberString, out pageNumberValue);
        }

        if (queryCollection.TryGetValue(pageSizeKey, out var pageSizeString))
        {
            _ = int.TryParse(pageSizeString, out pageSizeValue);
        }

        var queryDictionary = queryCollection.Where(
            kvp => !string.Equals(kvp.Key.Trim(), pageNumberKey, StringComparison.InvariantCultureIgnoreCase) && !string.Equals(kvp.Key.Trim(), pageSizeKey, StringComparison.InvariantCultureIgnoreCase))
            .ToDictionary(kvp => kvp.Key.Trim(), kvp => kvp.Value.ToString().Trim());

        var (transactions, count) = await transactionsRepository.GetTransactionsByFieldsAsync(queryDictionary, pageNumberValue, pageSizeValue, cancellationToken)
            .ConfigureAwait(false);

        return transactions.Count != 0 ? TypedResults.Ok(new GetTransactionsPaginatedResponse<Transaction>
        (
            Items: transactions,
            TotalCount: count,
            PageNumber: pageNumberValue,
            PageSize: pageSizeValue
        )) : TypedResults.NoContent();
    }

    static async Task<Results<Ok<GetTransactionsPaginatedResponse<Transaction>>, NoContent>> GetTransactionsByAccountNumber(
        string accountNumber,
        ITransactionsRepository transactionsRepository,
        CancellationToken cancellationToken,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var (transactions, count) = await transactionsRepository.GetTransactionsByAccountNumberAsync(accountNumber, pageNumber, pageSize, cancellationToken)
            .ConfigureAwait(false);

        return transactions.Count != 0 ? TypedResults.Ok(new GetTransactionsPaginatedResponse<Transaction>
        (
            Items: transactions,
            TotalCount: count,
            PageNumber: pageNumber,
            PageSize: pageSize
        )) : TypedResults.NoContent();
    }

    static async Task<Results<Ok<GetTransactionsPaginatedResponse<Transaction>>, NoContent>> GetTransactionsByDateRange(
        [FromQuery] DateTimeOffset start,
        [FromQuery] DateTimeOffset end,
        ITransactionsRepository transactionsRepository,
        CancellationToken cancellationToken,
        ActivitySource activitySource,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var (transactions, count) = await transactionsRepository
            .GetTransactionsByDateRangeAsync(start, end, pageNumber, pageSize, cancellationToken)
            .ConfigureAwait(false);

        return transactions.Count != 0 ? TypedResults.Ok(new GetTransactionsPaginatedResponse<Transaction>
        (
            Items: transactions,
            TotalCount: count,
            PageNumber: pageNumber,
            PageSize: pageSize
        )) : TypedResults.NoContent();
    }
}
