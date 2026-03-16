using Membersfirst.Transactions.Experience.Api.Dtos;

namespace Membersfirst.Transactions.Experience.Api.Services
{
    internal interface IBusinessApiClient
    {
        Task<UserTransaction?> GetUserTransactionByIdAsync(string userSub, string transactionId, CancellationToken cancellationToken);

        Task<GetTransactionsPaginatedResponse<UserTransaction>> GetUserTransactionByAccountAsync(
            string userSub,
            string accountNumber,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken);
    }

    internal class BusinessApiClient(HttpClient httpClient) : IBusinessApiClient
    {
        public async Task<GetTransactionsPaginatedResponse<UserTransaction>> GetUserTransactionByAccountAsync(
            string userSub,
            string accountNumber,
            int pageNumber,
            int pageSize,
            CancellationToken cancellationToken)
        {
            var defaultResponse = new GetTransactionsPaginatedResponse<UserTransaction>([], 0, 0, 0);

            var response = await httpClient.GetAsync($"/v1/transactions/user/{userSub}/account/{accountNumber}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return defaultResponse;
            }

            var transactions = await response.Content.ReadFromJsonAsync<GetTransactionsPaginatedResponse<UserTransaction>>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return transactions ?? defaultResponse;
        }

        public async Task<UserTransaction?> GetUserTransactionByIdAsync(string userSub, string transactionId, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"/v1/transactions/{transactionId}/user/{userSub}", cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            var transaction = await response.Content.ReadFromJsonAsync<UserTransaction>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return transaction ?? null;
        }
    }
}
