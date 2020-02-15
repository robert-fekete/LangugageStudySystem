using System.Windows;
using System.Windows.Controls;
using StudySystem.Words.Add;
using StudySystem.Words.Import;
using StudySystem.Words.List;

namespace StudySystem.Words
{
    internal class WordsMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? AddWordTemplate { get; set; }
        public DataTemplate? ImportTemplate { get; set; }
        public DataTemplate? WordListTemplate { get; set; }
        //public DataTemplate AudioPractiseTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is AddWordViewModel)
            {
                return AddWordTemplate;
            }
            else if (item is ImportWordsViewModel)
            {
                return ImportTemplate;
            }
            else if (item is WordListViewModel)
            {
                return WordListTemplate;
            }

            return null;
        }
    }
}
