using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface IParser
    {
        Task<IReadOnlyList<ScrapeResult>> ParseAsync(string html, Uri url, CancellationToken ct = default);
    }
}
