using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace DevUrlsPlusPlus.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedController(IMemoryCache cache, IHttpClientFactory httpClientFactory) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> Get([FromQuery] string url)
        {
            if (string.IsNullOrWhiteSpace(url) || !Uri.TryCreate(url, UriKind.Absolute, out var feedUri) || (feedUri.Scheme != Uri.UriSchemeHttp && feedUri.Scheme != Uri.UriSchemeHttps))
            {
                return BadRequest("A valid http/https URL is required.");
            }

            if (cache.TryGetValue(url, out string? cached))
            {
                return Content(cached!, "application/xml");
            }

            try
            {
                var client = httpClientFactory.CreateClient("rss");
                var xml = await client.GetStringAsync(feedUri);
                cache.Set(url, xml, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15),
                    Size = 1
                });
                return Content(xml, "application/xml");
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(502, new ProblemDetails
                {
                    Detail = $"Failed to fetch feed: {ex.Message}"
                });
            }
            catch (TaskCanceledException)
            {
                return StatusCode(504, new ProblemDetails
                {
                    Detail = "Feed request timed out."
                });
            }
        }
    }
}