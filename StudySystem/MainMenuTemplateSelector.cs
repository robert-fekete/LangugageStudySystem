using System.Windows;
using System.Windows.Controls;
using StudySystem.WordEditing;

namespace StudySystem
{
    internal class MainMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate WordRepositoryTemplate { get; set; }
        //public DataTemplate WordPractiseTempalte { get; set; }
        //public DataTemplate AudioPractiseTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is MenuViewModel)
            {
                return WordRepositoryTemplate;
            }

            return null;
        }
    }
}
