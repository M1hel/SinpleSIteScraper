using Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Loaders
{
    public class HttpSimpleLoader: ILoader 
    {
       
    private readonly HttpClient _http;

        public HttpSimpleLoader(HttpClient? http = null)
        {
            _http = http ?? new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(15)
            };

            // Базовый заголовок — чтобы меньше банили
            if (_http.DefaultRequestHeaders.UserAgent.Count == 0)
            {
                _http.DefaultRequestHeaders.Add(
    "User-Agent",
    "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/139.0.0.0 Safari/537.36"
);
            }
            _http.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("text/html"));
        }

        public async Task<string> LoadAsync(ScrapeJob job, CancellationToken ct = default)
        {
            using var req = new HttpRequestMessage(HttpMethod.Get, job.Url);
            using var resp = await _http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
            resp.EnsureSuccessStatusCode();

            // тут можно будет добавить детекцию кодировки/сжатия и т.п.
            return await resp.Content.ReadAsStringAsync(ct);
        }
    }
}
