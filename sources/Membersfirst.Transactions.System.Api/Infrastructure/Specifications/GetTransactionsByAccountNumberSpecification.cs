using Ardalis.Specification;
using Membersfirst.Transactions.System.Api.Entities;

namespace Membersfirst.Transactions.System.Api.Infrastructure.Specifications;

internal sealed class GetTransactionsByAccountNumberSpecification : Specification<Transaction>
{
    public GetTransactionsByAccountNumberSpecification(string accountNumber)
    {
        Query.Where(t => t.AccountNumber == accountNumber);
    }
}
