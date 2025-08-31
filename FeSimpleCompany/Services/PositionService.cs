using System.Net.Http.Json;
using FeSimpleCompany.Dtos;

namespace FeSimpleCompany.Services
{
    public class PositionService
    {
        private readonly HttpClient _client;

        public PositionService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("api");
        }

        public async Task CreatePosition(PositionRequest request)
        {
            var response = await _client.PostAsJsonAsync("position", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<PositionResponse>> GetAllPositions()
        {
            return await _client.GetFromJsonAsync<List<PositionResponse>>("position");
        }

        public async Task<PositionResponse?> GetPositionById(int id)
        {
            return await _client.GetFromJsonAsync<PositionResponse>($"position/{id}");
        }

        public async Task UpdatePosition(int id, PositionRequest request)
        {
            var response = await _client.PutAsJsonAsync($"position/{id}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeletePosition(int id)
        {
            var response = await _client.DeleteAsync($"position/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
