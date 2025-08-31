using FeSimpleCompany.Dtos;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace FeSimpleCompany.Services
{
    public class DocService
    {
        private readonly HttpClient _client;

        public DocService(IHttpClientFactory clientFactory)
        {
            _client = clientFactory.CreateClient("api");
        }

        public async Task<bool> ImportDoc(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return false;

            using var content = new MultipartFormDataContent();
            using var stream = file.OpenReadStream();

            var fileContent = new StreamContent(stream);
            fileContent.Headers.ContentType = new MediaTypeHeaderValue(file.ContentType);

            content.Add(fileContent, "file", file.FileName);

            var response = await _client.PostAsync("doc/import", content);

            return response.IsSuccessStatusCode;
        }

        public async Task<List<DocResponse>> GetAllDocs()
        {
            return await _client.GetFromJsonAsync<List<DocResponse>>("doc");
        }

        public async Task<DocResponse?> GetDocById(int id)
        {
            return await _client.GetFromJsonAsync<DocResponse>($"doc/{id}");
        }
    }
}
