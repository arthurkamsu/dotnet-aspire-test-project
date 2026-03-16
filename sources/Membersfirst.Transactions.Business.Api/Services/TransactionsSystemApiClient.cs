using Membersfirst.Transactions.Business.Api.Dtos;

namespace Membersfirst.Transactions.Business.Api.Services
{
    interface ITransactionsSystemApiClient
    {
        Task<TransactionsResponse?> GetTransactionsByIdAsync(
            string transactionId,
            CancellationToken cancellationToken);

        Task<GetTransactionsPaginatedResponse<TransactionsResponse>> GetTransactionsByAccountNumberAsync(
            string accountNumber,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);

        Task<GetTransactionsPaginatedResponse<TransactionsResponse>?> GetTransactionsByFieldsAsync(
            string transactionId,
            CancellationToken cancellationToken);
    }

    class TransactionsSystemApiClient(HttpClient httpClient) : ITransactionsSystemApiClient
    {
        public Task<GetTransactionsPaginatedResponse<TransactionsResponse>?> GetTransactionsByFieldsAsync(string transactionId, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task<TransactionsResponse?> GetTransactionsByIdAsync(
            string transactionId,
            CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"v1/transactions/{transactionId}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var transactions = await response.Content.ReadFromJsonAsync<TransactionsResponse>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return transactions;
        }

        public async Task<GetTransactionsPaginatedResponse<TransactionsResponse>> GetTransactionsByAccountNumberAsync(string accountNumber, int pageNumber, int pageSize, CancellationToken cancellationToken)
        {
            var defaultResponse = new GetTransactionsPaginatedResponse<TransactionsResponse>([], 0, 0, 0);

            var response = await httpClient.GetAsync($"v1/transactions/account/{accountNumber}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return defaultResponse;
            }

            var transactions = await response.Content.ReadFromJsonAsync<GetTransactionsPaginatedResponse<TransactionsResponse>>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return transactions ?? defaultResponse;
        }
    }
}
