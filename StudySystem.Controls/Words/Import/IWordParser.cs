using System.Collections.Generic;
using StudySystem.Primitives;

namespace StudySystem.Controls.Words.Import
{
    public interface IWordParser
    {
        string DisplayName { get; }

        IReadOnlyCollection<(string Danish, string English)> ParseLines(IEnumerable<string> lines);
    }
}
