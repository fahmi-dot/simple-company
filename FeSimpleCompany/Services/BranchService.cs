using System.Net.Http.Json;
using FeSimpleCompany.Dtos;

namespace FeSimpleCompany.Services
{
    public class BranchService
    {
        private readonly HttpClient _client;

        public BranchService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("api");
        }

        public async Task CreateBranch(BranchRequest request)
        {
            var response = await _client.PostAsJsonAsync("branch", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<BranchResponse>> GetAllBranches()
        {
            return await _client.GetFromJsonAsync<List<BranchResponse>>("branch");
        }

        public async Task<BranchResponse?> GetBranchById(int id)
        {
            return await _client.GetFromJsonAsync<BranchResponse>($"branch/{id}");
        }

        public async Task UpdateBranch(int id, BranchRequest request)
        {
            var response = await _client.PutAsJsonAsync($"branch/{id}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteBranch(int id)
        {
            var response = await _client.DeleteAsync($"branch/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
