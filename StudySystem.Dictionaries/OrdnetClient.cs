using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using HtmlAgilityPack;
using StudySystem.Controls.Words;
using StudySystem.Primitives;

namespace StudySystem.Dictionaries
{
    public class OrdnetClient : IDanishTypeProvider, IPhoneticsProvider
    {
        private static readonly string URL_TEMPLATE = "https://ordnet.dk/ddo/ordbog?query={0}";
        private static readonly string WORD_TYPE_SELECTOR = "//dl[@id='search-panel']/dd[@class='portletResult']/div[@class='opslagsordBox']/div/div[@class='searchResultBox']/div";
        private static readonly string PHONETIC_SELECTOR = "//div[@id='id-udt']/span[@class='tekstmedium allow-glossing']/span";
        private static readonly string WORD_HEADER_SELECTOR = "//div[@class='artikel']/div[@class='definitionBoxTop']/span[@class='match']";
        private string VARIANT_WORD_SELECTOR = "//div[@id='id-boj']/span[@class='tekstmedium allow-glossing']";
        public string PLURAL_TOKEN = "pluralis";

        private readonly CachingHttpClient httpClient;

        private static readonly string[] excludedTypes = new[] { "symbol", "suffiks", "fork." };

        public OrdnetClient()
        {
            httpClient = new CachingHttpClient();
        }

        // TODO this returns 4 results for "børn"
        public async Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken cancellationToken = default)
        {
            var html = await DownloadHtmlDocumentAsync(keyWord, cancellationToken);

            // This will have the search result list on the right side (e.g. tale1 sb.; tale2 vb.)
            var nodes = html.DocumentNode.SelectNodes(WORD_TYPE_SELECTOR).Select(n => n.OuterHtml);
            if (nodes.Count() == 0)
            {
                throw new InvalidOperationException($"No result for Danish {keyWord}");
            }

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

        // TODO fix it for 'to' and 'hundred'
        public async Task<string> LoadPhoneticsAsync(string keyWord, CancellationToken cancellationToken = default)
        {
            try
            {
                var html = await DownloadHtmlDocumentAsync(keyWord, cancellationToken);

                var mainWord = html.DocumentNode.SelectNodes(WORD_HEADER_SELECTOR).SingleOrDefault()?.InnerText;
                if (IsWordMatching(keyWord, mainWord))
                {
                    return GetMainPhonetics(html);
                }

                var variants = html.DocumentNode.SelectNodes(VARIANT_WORD_SELECTOR).SingleOrDefault()?.InnerText;
                if (variants?.Contains(keyWord) ?? false)
                {
                    return GetVariantPhonetics(html);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error while fetching main phonetics for {keyWord}", ex);
            }

            throw new InvalidOperationException($"Couldn't get phonetics for {keyWord}");
        }

        private string GetMainPhonetics(HtmlDocument html)
        {
            var phonetics = html.DocumentNode.SelectNodes(PHONETIC_SELECTOR).First();

            return phonetics.ChildNodes.ElementAt(1).InnerText;
        }

        private string GetVariantPhonetics(HtmlDocument html)
        {
            var phonetics = html.DocumentNode.SelectNodes(PHONETIC_SELECTOR);
            var index = 0;
            for (;index < phonetics.Count; index++)
            {
                if (phonetics.ElementAt(index).InnerText == PLURAL_TOKEN)
                {
                    break;
                }
            }

            var pluralPhoneticsNode = phonetics.ElementAt(index + 1);
            var pluralPhonetics = pluralPhoneticsNode.ChildNodes.ElementAt(1).InnerText;
            return pluralPhonetics;
        }

        private async Task<HtmlDocument> DownloadHtmlDocumentAsync(string keyWord, CancellationToken cancellationToken)
        {
            var url = string.Format(URL_TEMPLATE, keyWord);
            var html = await httpClient.GetPageAsync(url, cancellationToken);

            var doc = new HtmlDocument();
            doc.LoadHtml(html);
            return doc;
        }

        private static bool IsWordMatching(string keyWord, string? matchWord)
        {
            if (string.IsNullOrEmpty(matchWord))
            {
                return false;
            }

            if (string.Equals(keyWord, matchWord, StringComparison.InvariantCultureIgnoreCase))
            {
                return true;
            }

            if (matchWord.Length < keyWord.Length || !matchWord.StartsWith(keyWord))
            {
                return false;
            }

            var token = matchWord;
            var ellerIndex = matchWord.IndexOf("eller");
            if (ellerIndex > 0) // -1: not found, 0: keyWord is actually eller
            {
                token = matchWord.Substring(0, ellerIndex).Trim();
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
            if (Int32.TryParse(ending, out var _))
            {
                return true;
            }

            return false;
        }
    }
}
