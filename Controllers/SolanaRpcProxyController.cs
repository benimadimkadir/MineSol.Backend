using Microsoft.AspNetCore.Mvc;
using System.Text;

namespace MineSol.Backend.Controllers
{
    [ApiController]
    [Route("api")]
    public class SolanaRpcProxyController : ControllerBase
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public SolanaRpcProxyController(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        [HttpPost("solana-rpc")]
        public async Task<IActionResult> Proxy()
        {
            using var reader = new StreamReader(Request.Body);
            var body = await reader.ReadToEndAsync();

            var heliusUrl = _config["Solana:RpcUrl"];

            var response = await _httpClient.PostAsync(
                heliusUrl,
                new StringContent(body, Encoding.UTF8, "application/json")
            );

            var responseBody = await response.Content.ReadAsStringAsync();
            return Content(responseBody, "application/json");
        }
    }
}
