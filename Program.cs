using MvcCliente.Services;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços MVC
builder.Services.AddControllersWithViews();


// Configura o HttpClient com a url base da webapi.
builder.Services.AddHttpClient<ApiService>(client =>
{
    client.BaseAddress = new Uri("https://localhost:5054/");
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));

});
builder.Services.AddApplicationInsightsTelemetry();

var app = builder.Build();
// ... (configurações padrão da pipeline)