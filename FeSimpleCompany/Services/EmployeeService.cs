using System.Net.Http.Json;
using FeSimpleCompany.Dtos;

namespace FeSimpleCompany.Services
{
    public class EmployeeService
    {
        private readonly HttpClient _client;

        public EmployeeService(HttpClient client)
        {
            _client = client;
        }

        public async Task Create(EmployeeRequest request)
        {
            var response = await _client.PostAsJsonAsync("employee", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<EmployeeResponse>> GetAll()
        {
            return await _client.GetFromJsonAsync<List<EmployeeResponse>>("employee");
        }

        public async Task<EmployeeResponse?> GetById(int id)
        {
            return await _client.GetFromJsonAsync<EmployeeResponse>($"employee/{id}");
        }

        public async Task Update(int id, EmployeeRequest request)
        {
            var response = await _client.PutAsJsonAsync($"employee/{id}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task Delete(int id)
        {
            var response = await _client.DeleteAsync($"employee/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
