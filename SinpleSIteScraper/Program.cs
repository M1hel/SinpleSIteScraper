using Core;
using Loaders;

namespace SinpleSIteScraper
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("loader smoke-test...");

            var loader = new HttpSimpleLoader();
            var job = new ScrapeJob(new Uri("https://webasyst.synoparser.ru/index.php?productID=863"));

            var html = await loader.LoadAsync(job);
            Console.WriteLine($"OK, bytes: {html.Length}");
        }
    }

}
