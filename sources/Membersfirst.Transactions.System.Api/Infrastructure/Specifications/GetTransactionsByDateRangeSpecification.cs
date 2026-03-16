using Ardalis.Specification;

namespace Membersfirst.Transactions.System.Api.Infrastructure.Specifications;

internal sealed class GetTransactionsByDateRangeSpecification : Specification<Entities.Transaction>
{
    public GetTransactionsByDateRangeSpecification(DateTimeOffset start, DateTimeOffset end)
    {
        Query.Where(t => t.ActivityDate >= start && t.ActivityDate <= end);
    }
}
