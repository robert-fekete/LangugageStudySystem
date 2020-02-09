using System.Windows;
using System.Windows.Media;

namespace StudySystem
{
    internal class MenuDependencyProperties
    {
        #region MenuBackground
        public static readonly DependencyProperty MenuBackgroundProperty =
                    DependencyProperty.RegisterAttached("MenuBackground", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetMenuBackground(DependencyObject obj)
        {
            return (Brush)obj.GetValue(MenuBackgroundProperty);
        }

        public static void SetMenuBackground(DependencyObject obj, Brush value)
        {
            obj.SetValue(MenuBackgroundProperty, value);
        }
        #endregion

        #region MenuSelection
        public static readonly DependencyProperty MenuSelectionProperty =
                    DependencyProperty.RegisterAttached("MenuSelection", typeof(Brush),
                    typeof(MenuDependencyProperties), new PropertyMetadata(null));

        public static Brush GetMenuSelection(DependencyObject obj)
        {
            return (Brush)obj.GetValue(MenuSelectionProperty);
        }

        public static void SetMenuSelection(DependencyObject obj, Brush value)
        {
            obj.SetValue(MenuSelectionProperty, value);
        }
        #endregion
    }
}
