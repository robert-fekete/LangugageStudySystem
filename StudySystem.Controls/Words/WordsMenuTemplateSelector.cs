using System.Windows;
using System.Windows.Controls;
using StudySystem.Controls.Words.Add;
using StudySystem.Controls.Words.Import;
using StudySystem.Controls.Words.List;

namespace StudySystem.Controls.Words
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
