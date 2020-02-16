using Common.UserInterface.Log;

namespace StudySystem.Controls.Words.Common
{
    internal class DictionaryEntryViewModelFactory
    {
        private readonly IDanishTypeProvider danishProvider;
        private readonly IEnglishTypeProvider englishProvider;
        private readonly IPhoneticsProvider phoneticsProvider;
        private readonly ILogger logger;

        public DictionaryEntryViewModelFactory(IDanishTypeProvider danishProvider,
                                               IEnglishTypeProvider englishProvider,
                                               IPhoneticsProvider phoneticsProvider,
                                               ILogger logger)
        {
            this.danishProvider = danishProvider;
            this.englishProvider = englishProvider;
            this.phoneticsProvider = phoneticsProvider;
            this.logger = logger;
        }

        public DictionaryEntryViewModel Create(string danish, string english)
        {
            var dictionaryEntry = new DictionaryEntryViewModel(danishProvider, englishProvider, phoneticsProvider, logger);
            dictionaryEntry.DanishWord.Expression = danish;
            dictionaryEntry.EnglishWord.Expression = english;

            return dictionaryEntry;
        }

        internal DictionaryEntryViewModel Create()
        {
            return new DictionaryEntryViewModel(danishProvider, englishProvider, phoneticsProvider, logger);
        }
    }
}
