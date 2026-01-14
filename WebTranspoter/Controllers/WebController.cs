using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Threading.Tasks;

namespace WebTranspoter.Controllers
{
    public class WebController : ControllerBase
    {
        [HttpGet("/status")]
        public IActionResult GetStatus()
        {
            return Ok(new { status = "WebTranspoter is running." });
        }

        [HttpGet("/callapi")]
        public async Task<IActionResult> CallApi([FromQuery] int port, [FromQuery] string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return BadRequest("path パラメータが必要です。");
            }

            var url = $"http://localhost:{port}/{path.TrimStart('/')}";
            using var httpClient = new HttpClient();
            try
            {
                var response = await httpClient.GetAsync(url);
                var content = await response.Content.ReadAsStringAsync();
                return Content(content, response.Content.Headers.ContentType?.ToString() ?? "text/plain");
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, $"API呼び出し失敗: {ex.Message}");
            }
        }
    }
}
