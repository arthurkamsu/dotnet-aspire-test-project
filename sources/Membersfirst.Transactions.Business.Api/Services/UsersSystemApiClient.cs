using Membersfirst.Transactions.Business.Api.Models;

namespace Membersfirst.Transactions.Business.Api.Services
{
    interface IUsersSystemApiClient
    {
        Task<IReadOnlyCollection<Account>> GetUserAccountsBySubAsync(string sub, CancellationToken cancellationToken);
    }

    class UsersSystemApiClient(HttpClient httpClient) : IUsersSystemApiClient
    {
        public async Task<IReadOnlyCollection<Account>> GetUserAccountsBySubAsync(string sub, CancellationToken cancellationToken)
        {
            var response = await httpClient.GetAsync($"/v1/accounts/{sub}", cancellationToken)
                .ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            { 
                return [];
            }

            var accounts = await response.Content.ReadFromJsonAsync<IReadOnlyCollection<Account>>(cancellationToken: cancellationToken)
                .ConfigureAwait(false);

            return accounts ?? [];
        }
    }
}
