using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using HtmlAgilityPack;
using StudySystem.Controls.Words;

namespace StudySystem.Dictionaries
{
    internal class OxfordClient : IEnglishTypeProvider
    {
        private static readonly string URL_TEMPLATE = "https://en.oxforddictionaries.com/definition/{0}";
        private readonly IHttpClient httpClient;

        private static readonly string[] excludedTypes = new[] { "abbreviation", "phrase", "predeterminer" };

        public OxfordClient(IHttpClient httpClient)
        {
            this.httpClient = httpClient;
        }

        public async Task<IReadOnlyCollection<string>> LoadWordTypesAsync(string keyWord, CancellationToken cancellationToken = default)
        {
            var url = string.Format(URL_TEMPLATE, keyWord);
            var html = await httpClient.GetPageAsync(url, cancellationToken);

            var sectionSelector = "//div[@class='entryWrapper']";
            var typeSelector = "./h3[@class='ps pos']/span[@class='pos']";
            var wordSelector = "./header/h2[@class='hwg']/span[@class='hw']";


            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var sectionNode = doc.DocumentNode.SelectNodes(sectionSelector);
            if (sectionNode == null)
            {
                throw new InvalidOperationException($"No English section found for {keyWord}");
            }
            var section = HtmlNode.CreateNode(sectionNode.First().OuterHtml);

            bool addWord = false;
            List<string> types = new List<string>();
            foreach(var child in section.ChildNodes)
            {
                if (child.GetClasses().First() == "entryHead")
                {
                    addWord = false;
                    var wordNode = child.SelectNodes(wordSelector)?.First();
                    if (wordNode != null && IsWordMatching(keyWord, wordNode.InnerText))
                    {
                        addWord = true;
                    }
                }
                if (child.GetClasses().First() == "gramb")
                {
                    if (addWord)
                    {
                        var typeNodes = child.SelectNodes(typeSelector);
                        if (typeNodes != null)
                        {
                            var temp = typeNodes.Select(n => n.InnerText)
                                                .SelectMany(s => s.Split(new[] { ',', '&' }))
                                                .Select(s => s.Trim())
                                                .Where(s => !string.IsNullOrEmpty(s))
                                                .Where(s => !excludedTypes.Contains(s));
                            types.AddRange(temp);
                        }
                    }
                }
            }
            
            var result = new List<string>();
            foreach (var type in types)
            {
                result.Add(WordType.FromOxford(type).DisplayName);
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
            if (ending == "s" || int.TryParse(ending, out int _))
            {
                return true;
            }

            return false;
        }
    }
}
