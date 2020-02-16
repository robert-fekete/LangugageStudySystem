using System.Collections.Generic;
using StudySystem.Controls.Words.Import;
using StudySystem.Primitives;

namespace StudySystem.WordParsers
{
    public class AnkiWordParser : IWordParser
    {
        public string DisplayName => "Anki import";

        public IReadOnlyCollection<Word> ParseLines(IEnumerable<string> lines)
        {
            var results = new List<Word>();
            foreach(var line in lines)
            {
                var parts = line.Split('\t');
                results.Add(new Word(parts[0], parts[1], "", ""));
            }

            return results;
        }
    }
}
