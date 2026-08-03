using System.Text.Json;
using MvcCliente.Models;

namespace MvcCliente.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        public ApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;

        }
        // GET: Buscar todos os produtos
        public async Task<List<Produto>
    }
}
