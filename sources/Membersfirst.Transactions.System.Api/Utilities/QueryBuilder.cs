namespace Membersfirst.Transactions.System.Api.Utilities
{
    internal interface IQueryBuilder
    {
        /// <summary>
        /// Applies the specified filters to the query.
        /// </summary>
        /// <param name="filters">A dictionary of filter key-value pairs to apply to the query.</param>
        /// <returns>The current instance of <see cref="IQueryBuilder"/> with the applied filters.</returns>
        IQueryBuilder ApplyFilters(Dictionary<string, string> filters);
        /// <summary>
        /// Builds and returns the resulting query after applying all filters.
        /// </summary>
        /// <returns>An <see cref="IQueryable{Transaction}"/> representing the filtered query.</returns>
        IQueryable<Entities.Transaction> Build();
    }

    internal class QueryBuilder(IQueryable<Entities.Transaction> query) : IQueryBuilder
    {
        public IQueryBuilder ApplyFilters(Dictionary<string, string> filters)
        {
            // Support a small set of common filters. Unknown keys are ignored.
            DateTimeOffset? activityStart = null;

            DateTimeOffset? activityEnd = null;

            decimal? minTransactionAmount = null;

            decimal? maxTransactionAmount = null;

            foreach (var kvp in filters)
            {
                var key = kvp.Key?.Trim();

                var value = kvp.Value?.Trim();

                if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(value))
                    continue;

                switch (key.ToLowerInvariant())
                {
                    case "id":
                        query = query.Where(t => t.Id == value);
                        break;
                    case "accountnumber":
                        query = query.Where(t => t.AccountNumber == value);
                        break;
                    case "tracernumber":
                        query = query.Where(t => t.TracerNumber == value);
                        break;
                    case "micraccountnumber":
                        query = query.Where(t => t.MicrAccountNumber == value);
                        break;
                    case "actioncode":
                        query = query.Where(t => t.ActionCode == value);
                        break;
                    case "sourcecode":
                        query = query.Where(t => t.SourceCode == value);
                        break;
                    case "subactioncode":
                        query = query.Where(t => t.SubActionCode == value);
                        break;
                    case "confirmationnumber":
                        query = query.Where(t => t.ConfirmationNumber == value);
                        break;
                    case "activitystart":
                        if (DateTimeOffset.TryParse(value, out var s))
                            activityStart = s;
                        break;
                    case "activityend":
                        if (DateTimeOffset.TryParse(value, out var e))
                            activityEnd = e;
                        break;
                    case "mintransactionamount":
                        if (decimal.TryParse(value, out var min))
                            minTransactionAmount = min;
                        break;
                    case "maxtransactionamount":
                        if (decimal.TryParse(value, out var max))
                            maxTransactionAmount = max;
                        break;
                    default:
                        // unknown filter - ignore
                        break;
                }
            }

            if (activityStart.HasValue)
            {
                query = query.Where(t => t.ActivityDate >= activityStart.Value);
            }

            if (activityEnd.HasValue)
            {
                query = query.Where(t => t.ActivityDate <= activityEnd.Value);
            }

            if (minTransactionAmount.HasValue)
            {
                query = query.Where(t => t.TransactionAmount >= minTransactionAmount.Value);
            }

            if (maxTransactionAmount.HasValue)
            {
                query = query.Where(t => t.TransactionAmount <= maxTransactionAmount.Value);
            }

            return this;
        }

        public IQueryable<Entities.Transaction> Build()
        {
            return query;
        }
    }
}
