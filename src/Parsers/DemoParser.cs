using Core;
using AngleSharp;
using AngleSharp.Dom;

namespace Parsers
{
    public class DemoParser : IParser
    {
        private readonly IBrowsingContext _ctx;
        public DemoParser()
        {
            var config = Configuration.Default.WithDefaultLoader(new AngleSharp.Io.LoaderOptions { IsResourceLoadingEnabled = false});
            _ctx = new BrowsingContext(config);
        }
        public async Task<IReadOnlyList<ScrapeResult>> ParseAsync(string html, Uri url, CancellationToken ct = default)
        {
            var doc = await _ctx.OpenAsync(page => page.Content(html).Address(url), ct);
            string? title = doc.Title?.Trim();
            string? h1 = doc.QuerySelector("h1")?.TextContent.Trim();
            string? price = doc.QuerySelector("span.totalPrice")?.TextContent.Trim();
            
            var data = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase)
            {
                ["title"] = title,
                ["h1"] = h1,
                ["price"] = price
            };
            return new List<ScrapeResult> { new ScrapeResult(url, data) };
        }
    }
}
