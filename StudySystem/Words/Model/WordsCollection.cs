using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace StudySystem.Words.Model
{
    internal class WordsCollection
    {
        internal Task AddWordAsync(string danishWord, string englishWord, string type)
        {
            Words.Add(new Word { Danish = danishWord, English = englishWord });

            return Task.CompletedTask;
        }

        internal ObservableCollection<Word> Words = new ObservableCollection<Word>()
        {
            new Word{Danish = "jeg", English = "I"}
        };
    }

    class Word
    {
        public string Danish { get; set; }
        public string English { get; set; }
    }
}
