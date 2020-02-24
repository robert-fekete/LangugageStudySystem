using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using StudySystem.Controls.Model;
using StudySystem.Primitives;

namespace StudySystem.Model
{
    public class WordsCollection : IWordsCollection
    {
        private int nextID = 0;

        public WordsCollection()
        {
            AddWord("jeg", "I", "JAJ", "noun");
            AddWord("tale", "talk", "TALE", "verb");
            AddWord("hvid", "white", "HVID", "color");
            AddWord("du", "you", "DU", "noun");
        }

        // TODO Move the Observable part to the View?
        public ObservableCollection<Word> Words { get; } = new ObservableCollection<Word>();

        public Task AddWordAsync(string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default)
        {
            AddWord(danishWord, englishWord, phonetics, type);

            return Task.CompletedTask;
        }

        public Task UpdateWordAsync(int id, string danishWord, string phonetics, string englishWord, string type, CancellationToken cancellationToken = default)
        {
            var word = Words.FirstOrDefault(w => w.Id == id);
            if (word != null)
            {
                Words.Remove(word);
                Words.Add(new Word(id, danishWord, englishWord, phonetics, type));
            }

            return Task.CompletedTask;
        }

        private void AddWord(string danishWord, string englishWord, string phonetics, string type)
        {
            Words.Add(new Word(nextID++, danishWord, englishWord, phonetics, type));
        }
    }
}
