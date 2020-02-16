using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace StudySystem.Controls.Words.Controls
{
    /// <summary>
    /// Interaction logic for TypeSelector.xaml
    /// </summary>
    internal partial class TypeSelector : UserControl, INotifyPropertyChanged
    {
        private string? mainSelectorItem;
        private string? backupSelectorItem;

        public TypeSelector()
        {
            InitializeComponent();

            ContentRoot.DataContext = this;
        }

        #region Dependency Properties

        public IReadOnlyCollection<string> MainSelectorItems
        {
            get { return (IReadOnlyCollection<string>)GetValue(MainSelectorItemsProperty); }
            set { SetValue(MainSelectorItemsProperty, value); }
        }

        public static DependencyProperty MainSelectorItemsProperty =
            DependencyProperty.Register(nameof(MainSelectorItems), typeof(IReadOnlyCollection<string>),
                typeof(TypeSelector), new PropertyMetadata(null, new PropertyChangedCallback(MainSelectorItemsChanged)));

        public IReadOnlyCollection<string> BackupSelectorItems
        {
            get { return (IReadOnlyCollection<string>)GetValue(BackupSelectorItemsProperty); }
            set { SetValue(BackupSelectorItemsProperty, value); }
        }

        public static DependencyProperty BackupSelectorItemsProperty =
            DependencyProperty.Register(nameof(BackupSelectorItems), typeof(IReadOnlyCollection<string>),
              typeof(TypeSelector), new PropertyMetadata(null, new PropertyChangedCallback(BackupSelectorItemsChanged)));

        public string? SelectedItem
        {
            get { return (string?)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        public static readonly DependencyProperty SelectedItemProperty =
            DependencyProperty.Register(nameof(SelectedItem), typeof(string),
              typeof(TypeSelector), new PropertyMetadata(null));

        #endregion

        public string? MainSelectorSelectedItem
        {
            get => mainSelectorItem;
            set
            {
                mainSelectorItem = value;
                if (MainVisible)
                {
                    SelectedItem = value;
                }
                OnPropertyChanged();
            }
        }

        public string? BackupSelectorSelectedItem
        {
            get => backupSelectorItem;
            set
            {
                if (value == null)
                {
                    Debug.WriteLine("Selected item is set to null :( ");
                }
                backupSelectorItem = value;
                if (!MainVisible)
                {
                    SelectedItem = value;
                }
                OnPropertyChanged();
            }
        }

        private static void MainSelectorItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Debug.WriteLine("Main selector beeped");
            var obj = (TypeSelector)d;
            if (obj == null)
            {
                return;
            }

            SelectFirstDropDownElement(obj);

            obj.OnPropertyChanged(nameof(MainSelectorItems));
            obj.OnPropertyChanged(nameof(MainVisible));
            obj.OnPropertyChanged(nameof(IsEditable));
        }

        private static void BackupSelectorItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            Debug.WriteLine("Backup selector beeped");
            var obj = (TypeSelector)d;
            if (obj == null)
            {
                return;
            }

            SelectFirstDropDownElement(obj);

            obj.OnPropertyChanged(nameof(BackupSelectorItems));
            obj.OnPropertyChanged(nameof(MainVisible));
            obj.OnPropertyChanged(nameof(IsEditable));
        }

        private static void SelectFirstDropDownElement(TypeSelector obj)
        {
            obj.MainSelector.SelectedIndex = 0;
            obj.BackupSelector.SelectedIndex = 0;
            obj.UpdateSelectedItem();
        }

        public bool MainVisible => MainSelectorItems?.Count > 0 || (BackupSelectorItems?.Count ?? 0) == 0;
        public bool IsEditable => Items?.Count > 1;

        private IReadOnlyCollection<string> Items => MainVisible ? MainSelectorItems : BackupSelectorItems;

        private void UpdateSelectedItem()
        {
            SelectedItem = MainVisible ? MainSelectorSelectedItem : BackupSelectorSelectedItem;
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
