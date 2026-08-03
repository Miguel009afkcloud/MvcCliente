using Microsoft.AspNetCore.Mvc;
using MvcCliente.Models;
using MvcCliente.Services;


namespace MvcCliente.Controllers
{
    public class ProdutosController : Controller
    {
        private readonly ApiService _apiService;
        public ProdutosController(ApiService apiService)
        {
            _apiService = apiService;
        }
        // GET: Produtos
        public async Task<IActionResult> Index()
        {
            var produtos = await _apiService.GetProdutosAsync();
            return View(produtos);
        }
        // GET: Produtos/Details/{Id}
        public async Task<IActionResult> Details(int id)
        {
            var produto = await _apiService.GetProdutoByIdAsync(id);
            if (produto == null)
            {
                return NotFound();
            }
            return View(produto);
        }
    }
}
