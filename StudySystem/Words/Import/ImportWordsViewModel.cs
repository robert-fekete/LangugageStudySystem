using System;
using System.Collections.Generic;
using System.Text;

namespace StudySystem.Words.Import
{
    internal class ImportWordsViewModel
    {
        private IEnumerable<IWordParser> parsers;

        public ImportWordsViewModel(IEnumerable<IWordParser> parsers)
        {
            this.parsers = parsers;
        }
    }
}
