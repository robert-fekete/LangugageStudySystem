using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HtmlAgilityPack;

namespace StudySystem
{
    public class OxfordClient : IDictionaryClient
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

            var typeSelector = "//div[@class='entryWrapper']/section[@class='gramb']/h3[@class='ps pos']/span[@class='pos']";
            var wordSelector = "//div[@class='entryWrapper']/div[@class='entryHead  primary_homograph']/header/h2[@class='hwg']/span[@class='hw']";

            var result = new List<WordType>();

            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var wordNodes = doc.DocumentNode.SelectNodes(wordSelector);
            if (wordNodes == null)
            {
                throw new InvalidOperationException($"No word found on English result for {keyWord}");
            }
            var word = wordNodes.Select(n => n.InnerText).First();
            if (!IsWordMatching(keyWord, word))
            {
                throw new InvalidOperationException($"No result for English {keyWord}");
            }

            var nodes = doc.DocumentNode.SelectNodes(typeSelector);

            if (nodes == null)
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

        private static bool IsWordMatching(string keyWord, string word)
        {
            if (string.Equals(keyWord, word, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            if (word.Length < keyWord.Length || !word.StartsWith(keyWord))
            {
                return false;
            }

            var ending = word.Substring(keyWord.Length);
            if (ending == "s")
            {
                return true;
            }

            return false;
        }
    }
}
