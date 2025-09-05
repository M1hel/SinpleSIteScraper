using AngleSharp.Browser;
using Core;
using Loaders;
using Parsers;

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
            var parser = new DemoParser();
            var results = await parser.ParseAsync(html, job.Url);
            foreach ( var result in results )
            {
                foreach (var item in result.Data)
                {
                    Console.WriteLine($"  {item.Key}: {item.Value}");
                }
            }
        }
    }

}
