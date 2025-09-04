using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public interface IDataProcessor
    {
        Task<IReadOnlyList<ScrapeResult>> ProcessAsync(
            IReadOnlyList<ScrapeResult> input,
            CancellationToken ct = default);
    }
}
