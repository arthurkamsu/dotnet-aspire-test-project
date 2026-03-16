namespace Membersfirst.Transactions.System.Api.Dtos;

/// <summary>
/// Represents a paginated response that contains a collection of items and pagination metadata for a specific page of
/// results.
/// </summary>
/// <remarks>Use this record to return paginated data from APIs, enabling clients to retrieve a specific subset of
/// items and understand the overall result set size. This structure is commonly used to support client-side paging,
/// navigation, and display of large datasets.</remarks>
/// <typeparam name="T">The type of the items included in the paginated response.</typeparam>
/// <param name="Items">The collection of items returned for the current page.</param>
/// <param name="TotalCount">The total number of items available across all pages.</param>
/// <param name="PageNumber">The one-based index of the current page in the paginated result set.</param>
/// <param name="PageSize">The maximum number of items included in each page.</param>
public record GetTransactionsPaginatedResponse<T>(
    IReadOnlyCollection<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);
