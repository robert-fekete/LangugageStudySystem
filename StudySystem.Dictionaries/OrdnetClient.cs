using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using StudySystem.Controls.Words;

namespace StudySystem.Dictionaries
{
    public class OrdnetClient : IDanishTypeProvider, IPhoneticsProvider
    {
        private static readonly string URL_TEMPLATE = "https://ordnet.dk/ddo/ordbog?{0}";
        private static readonly string QUERY_TEMPLATE = "query={0}";
        private static readonly string WORD_TYPE_SELECTOR = "//dl[@id='search-panel']/dd[@class='portletResult']/div[@class='opslagsordBox']/div/div[@class='searchResultBox']/div";
        
        private readonly CachingHttpClient httpClient;

        private static readonly string[] excludedTypes = new[] { "symbol", "suffiks", "fork." };

        public OrdnetClient()
        {
            httpClient = new CachingHttpClient();
        }

        public async Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken cancellationToken = default)
        {
            // This will have the search result list on the right side (e.g. tale1 sb.; tale2 vb.)
            var nodes = await QueryNodes(keyWord, WORD_TYPE_SELECTOR, cancellationToken);

            var result = new List<string>();
            foreach (var innerHtml in nodes)
            {
                var node = HtmlNode.CreateNode(innerHtml);
                var word = node.ChildNodes[3].InnerText.Trim(); // e.g. word = "tale1"
                var type = node.ChildNodes[4].InnerText.Trim(); // e.g. type = "sb."

                if (IsWordMatching(keyWord, word))
                {
                    if (!excludedTypes.Contains(type))
                    {
                        var wordType = WordType.FromOrdnet(type);
                        result.Add(wordType.DisplayName);
                    }
                }
            }

            return result;
        }

        public Task<string> LoadPhoneticsAsync(string keyWord, CancellationToken token = default)
        {
            return Task.FromResult($"[{keyWord}]");
        }

        private async Task<IEnumerable<string>> QueryNodes(string keyWord, string selector, CancellationToken cancellationToken)
        {
            var queryToken = string.Format(QUERY_TEMPLATE, keyWord);
            var url = string.Format(URL_TEMPLATE, queryToken);
            var html = await httpClient.GetPageAsync(url, cancellationToken);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            var nodes = doc.DocumentNode.SelectNodes(selector).Select(n => n.OuterHtml);
            if (nodes.Count() == 0)
            {
                throw new InvalidOperationException($"No result for Danish {keyWord}");
            }

            return nodes;
        }

        private static bool IsWordMatching(string keyWord, string word)
        {
            if(string.Equals(keyWord, word, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            if (word.Length < keyWord.Length || !word.StartsWith(keyWord))
            {
                return false;
            }

            var token = word;
            var ellerIndex = word.IndexOf("eller");
            if (ellerIndex > 0) // -1: not found, 0: keyWord is actually eller
            {
                token = word.Substring(0, ellerIndex).Trim();
                if (string.Equals(keyWord, token, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }

            var nbspIndex = token.IndexOf(Convert.ToChar(160)); // Non-breaking space
            if (nbspIndex > -1)
            {
                token = token.Substring(0, nbspIndex).Trim();
                if (string.Equals(keyWord, token, StringComparison.InvariantCultureIgnoreCase))
                {
                    return true;
                }
            }

            var ending = token.Substring(keyWord.Length);
            if(Int32.TryParse(ending, out var _))
            {
                return true;
            }

            return false;
        }
    }
}
