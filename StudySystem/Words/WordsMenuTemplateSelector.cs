using System.Windows;
using System.Windows.Controls;
using StudySystem.Words.Add;
using StudySystem.Words.List;

namespace StudySystem.Words
{
    internal class WordsMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? AddWordTemplate { get; set; }
        public DataTemplate? WordListTempalte { get; set; }
        //public DataTemplate AudioPractiseTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is NewWordViewModel)
            {
                return AddWordTemplate;
            }
            else if (item is WordListViewModel)
            {
                return WordListTempalte;
            }

            return null;
        }
    }
}
