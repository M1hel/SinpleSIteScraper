using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public sealed class ScrapeResult
    {
        public Uri Url { get; }
        public DateTimeOffset FetchedAt { get; }
        public Dictionary<string, object?> Data { get; }

        public ScrapeResult(Uri url, IDictionary<string, object?> data)
        {
            Url = url;
            FetchedAt = DateTimeOffset.UtcNow;
            Data = new Dictionary<string, object?>(data, StringComparer.OrdinalIgnoreCase);
        }
    }
}
