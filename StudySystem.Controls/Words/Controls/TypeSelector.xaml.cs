using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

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

        public string[] MainSelectorItems
        {
            get { return (string[])GetValue(MainSelectorItemsProperty); }
            set { SetValue(MainSelectorItemsProperty, value); }
        }

        public static DependencyProperty MainSelectorItemsProperty =
            DependencyProperty.Register(nameof(MainSelectorItems), typeof(string[]),
                typeof(TypeSelector), new PropertyMetadata(null, new PropertyChangedCallback(MainSelectorItemsChanged)));

        public string[] BackupSelectorItems
        {
            get { return (string[])GetValue(BackupSelectorItemsProperty); }
            set { SetValue(BackupSelectorItemsProperty, value); }
        }

        public static DependencyProperty BackupSelectorItemsProperty =
            DependencyProperty.Register(nameof(BackupSelectorItems), typeof(string[]),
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

        public bool MainVisible => MainSelectorItems?.Length > 0 || BackupSelectorItems == null || BackupSelectorItems.Length == 0;
        public bool IsEditable => Items?.Length > 1;

        private string[] Items => MainVisible ? MainSelectorItems : BackupSelectorItems;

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
