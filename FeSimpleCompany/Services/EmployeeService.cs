using System.Net.Http.Json;
using FeSimpleCompany.Dtos;

namespace FeSimpleCompany.Services
{
    public class EmployeeService
    {
        private readonly HttpClient _client;

        public EmployeeService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("api");
        }

        public async Task CreateEmployee(EmployeeRequest request)
        {
            var response = await _client.PostAsJsonAsync("employee", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task<List<EmployeeResponse>> GetAllEmployees()
        {
            return await _client.GetFromJsonAsync<List<EmployeeResponse>>("employee");
        }

        public async Task<EmployeeResponse?> GetEmployeeById(int id)
        {
            return await _client.GetFromJsonAsync<EmployeeResponse>($"employee/{id}");
        }

        public async Task UpdateEmployee(int id, EmployeeRequest request)
        {
            var response = await _client.PutAsJsonAsync($"employee/{id}", request);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteEmployee(int id)
        {
            var response = await _client.DeleteAsync($"employee/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}
