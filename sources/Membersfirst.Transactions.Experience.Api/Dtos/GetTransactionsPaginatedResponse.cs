namespace Membersfirst.Transactions.Experience.Api.Dtos;

public record GetTransactionsPaginatedResponse<T>(
    IReadOnlyCollection<T> Items,
    int TotalCount,
    int PageNumber,
    int PageSize);
