using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace StudySystem
{
    public class OxfordClient
    {
        private static readonly string URL_TEMPLATE = "https://en.oxforddictionaries.com/definition/{0}";
        private readonly CachingHttpClient httpClient;

        private static readonly string[] excludedTypes = new[] { "abbreviation", "phrase", "predeterminer" };

        public OxfordClient()
        {
            httpClient = new CachingHttpClient();
        }

        public async Task<IEnumerable<WordType>> GetWordTypesAsync(string keyWord)
        {
            var url = string.Format(URL_TEMPLATE, keyWord);
            var html = await httpClient.GetPageAsync(url);

            var selector = "//div[@class='entryWrapper']/section[@class='gramb']/h3[@class='ps pos']/span[@class='pos']";

            var result = new List<WordType>();

            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            var nodes = doc.DocumentNode.SelectNodes(selector);

            if (nodes.Count == 0)
            {
                throw new InvalidOperationException($"No result for English {keyWord}");
            }

            var types = nodes.Select(n => n.InnerText)
                            .SelectMany(s => s.Split(new[] { ',', '&' }))
                            .Select(s => s.Trim())
                            .Where(s => !string.IsNullOrEmpty(s))
                            .Where(s => !excludedTypes.Contains(s));

            foreach (var type in types)
            {
                result.Add(WordType.FromOxford(type));
            }

            return result;
        }
    }
}
