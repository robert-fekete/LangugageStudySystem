using System.Windows;
using System.Windows.Controls;
using Common.UserInterface.Log;
using StudySystem.Controls.Words;

namespace StudySystem.Controls
{
    internal class MainMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? WordRepositoryTemplate { get; set; }
        public DataTemplate? LogMessageTemplate { get; set; }
        //public DataTemplate WordPractiseTempalte { get; set; }
        //public DataTemplate AudioPractiseTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is WordsMenuViewModel)
            {
                return WordRepositoryTemplate;
            }
            else if (item is Logger)
            {
                return LogMessageTemplate;
            }

            return null;
        }
    }
}
