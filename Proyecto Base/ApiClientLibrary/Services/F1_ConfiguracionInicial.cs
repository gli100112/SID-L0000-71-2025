using ApiClientLibrary.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace ApiClientLibrary.Services
{
    public class F1_ConfiguracionInicial
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        private readonly string _basePath = "F1_ConfiguracionInicial/";
        public F1_ConfiguracionInicial()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

            _configuration = builder.Build();

            _httpClient = new HttpClient
            {
                BaseAddress = new Uri($"{_configuration["ApiSettings:BaseUrl"]}{_basePath}")
            };

            var token = _configuration["ApiSettings:Token"];
            if (!string.IsNullOrEmpty(token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        /// <summary>
        /// Permite cambiar manualmente el token de autorización (ej. para pruebas).
        /// </summary>
        public void SetToken(string token)
        {
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", token);
        }

        public async Task<HttpResponseMessage> RegistrarEstadoSID(EstadoSIDDTO estado)
        {
            var json = JsonSerializer.Serialize(estado);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("EstadoSID", content);
            return response;
        }
        public async Task<HttpResponseMessage> RegistrarNormaSID(NormaDTO norma)
        {
            var json = JsonSerializer.Serialize(norma);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Norma", content);
            return response;
        }
        public async Task<HttpResponseMessage> RegistrarInstrumentoDTO(InstrumentoDTO instrumento)
        {
            var json = JsonSerializer.Serialize(instrumento);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Instrumento", content);
            return response;
        }

        public async Task<HttpResponseMessage> RegistrarPrototipoDTO(PrototipoDTO prototipo)
        {
            var json = JsonSerializer.Serialize(prototipo);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Prototipo", content);
            return response;
        }
        public async Task<HttpResponseMessage> RegistrarValorReferenciaDTO(ValorReferenciaDTO valorReferencia)
        {
            var json = JsonSerializer.Serialize(valorReferencia);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("ValorReferencia", content);
            return response;
        }
        public async Task<HttpResponseMessage> RegistrarProductoDTO(ProductoDTO producto)
        {
            var json = JsonSerializer.Serialize(producto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Producto", content);
            return response;
        }
        public async Task<HttpResponseMessage> RegistrarPruebaDTO(PruebaDTO prueba)
        {
            var json = JsonSerializer.Serialize(prueba);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("Prueba", content);
            return response;
        }
    }
}
