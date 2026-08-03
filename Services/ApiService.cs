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
        public async Task<List<Produto>> GetProdutosAsync()
        {
            var response = await _httpClient.GetAsync("api/Produtos");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Produto>>(json);
        }
        // GET: Buscar um produto pelo ID
        public async Task<Produto> GetProdutoByIdAsync(int id)
        { 
            var response = await _httpClient.GetAsync($"api/Produtos/{id}");
            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Produto>(json);
        }
        // POST: Adicionar um novo produto
        public async Task<Produto> AddProdutoAsync(Produto novoProduto)
        {
            var json = JsonSerializer.Serialize(novoProduto);
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");


            var response = await _httpClient.PostAsync("api/Produtos", content);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<Produto>(responseJson); 
        }
    }
}
