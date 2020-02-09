using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace StudySystem.WordEditing
{
    internal class SubMenuTemplateSelector : DataTemplateSelector
    {
        public DataTemplate? AddWordTemplate { get; set; }
        //public DataTemplate WordPractiseTempalte { get; set; }
        //public DataTemplate AudioPractiseTemplate { get; set; }

        public override DataTemplate? SelectTemplate(object item, DependencyObject container)
        {
            if (item is NewWordViewModel)
            {
                return AddWordTemplate;
            }

            return null;
        }
    }
}
