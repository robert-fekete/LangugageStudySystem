using System.Collections.Generic;
using StudySystem.Controls.Words.Import;

namespace StudySystem.WordParsers
{
    public class AnkiWordParser : IWordParser
    {
        public string DisplayName => "Anki import";

        public IReadOnlyCollection<(string Danish, string English)> ParseLines(IEnumerable<string> lines)
        {
            var results = new List<(string, string)>();
            foreach(var line in lines)
            {
                var parts = line.Split('\t');
                results.Add((parts[0], parts[1]));
            }

            return results;
        }
    }
}
