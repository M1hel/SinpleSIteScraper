using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface IExporter
    {
        Task ExportAsync(IReadOnlyList<ScrapeResult> results, CancellationToken ct = default);
    }
}
