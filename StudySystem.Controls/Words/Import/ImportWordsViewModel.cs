using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using Microsoft.Win32;
using StudySystem.Controls.Model;
using StudySystem.Controls.Words.Common;

namespace StudySystem.Controls.Words.Import
{
    // TODO Allow import if something failed but only import what's ok
    // TODO Filter out the worlds that are already in the system when importing
    internal class ImportWordsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private static readonly TimeSpan importTimeout = TimeSpan.FromMinutes(10);
        private readonly IWordsCollection wordsCollection;
        private readonly DictionaryEntryViewModelFactory factory;
        private readonly ILogger logger;
        private Task importTask = Task.CompletedTask;

        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource(importTimeout);
        private string? filePath;
        private IWordParser? selectedParser;

        public ImportWordsViewModel(IEnumerable<IWordParser> parsers, IWordsCollection wordsCollection, DictionaryEntryViewModelFactory factory, ILogger logger)
        {
            Parsers = parsers;
            this.wordsCollection = wordsCollection;
            this.factory = factory;
            this.logger = logger;
            OpenFileCommand = new CustomCommand(OpenFile, logger);
            ImportWordsCommand = new CustomCommand(ImportWords, CanImportWords, logger);

            PropertyChanged += LoadWords;
        }

        public ICommand OpenFileCommand { get; }
        public ICommand ImportWordsCommand { get; }
        public IEnumerable<IWordParser> Parsers { get; }
        public ObservableCollection<DictionaryEntryViewModel> ImportedWords { get; } = new ObservableCollection<DictionaryEntryViewModel>();

        public string? FilePath 
        { 
            get => filePath;
            set
            {
                if (filePath != value)
                {
                    filePath = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilePath)));
                }
            }
        }

        public IWordParser? SelectedParser
        {
            get => selectedParser;
            set
            {
                if (selectedParser != value)
                {
                    selectedParser = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedParser)));
                }
            }
        }

        private async Task OpenFile(object arg)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt;*.csv)|*.txt;*.csv|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                FilePath = openFileDialog.FileName;
            }

            await RestartLoadingAsync();
        }

        private async void LoadWords(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SelectedParser))
            {
                try
                {
                    await RestartLoadingAsync();
                }
                catch(Exception ex)
                {
                    await logger.LogErrorAsync("Something went wrong while loading words", ex);
                }
            }
        }

        private async Task RestartLoadingAsync()
        {
            if (FilePath is null || SelectedParser is null)
            {
                await logger.LogWarningAsync("Trying to load words, while some input fields are still null");
                return;
            }

            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = new CancellationTokenSource(importTimeout);

            importTask = LoadWordsAsync(cancellationTokenSource.Token);
            await importTask;
        }

        private async Task LoadWordsAsync(CancellationToken cancellationToken)
        {
            var lines = await File.ReadAllLinesAsync(FilePath, cancellationToken);

            ImportedWords.Clear();
            var words = SelectedParser!.ParseLines(lines);
            var tasks = new List<Task>();
            foreach (var word in words)
            {
                var dictionaryEntry = factory.Create();
                ImportedWords.Add(dictionaryEntry);
                dictionaryEntry.DanishWord.Expression = word.Danish;
                dictionaryEntry.EnglishWord.Expression = word.English;
                tasks.Add(Task.Run(async () => await dictionaryEntry.LoadInfoAsync(cancellationToken)));
            }

            await Task.WhenAll(tasks);
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImportWordsCommand)));
        }

        private bool CanImportWords(object obj)
        {
            return importTask.IsCompleted && ImportedWords.Count > 0 && ImportedWords.All(de => de.IsReady);
        }

        private async Task ImportWords(object arg)
        {
            using (var cts = new CancellationTokenSource(importTimeout))
            {
                await logger.LogInfoAsync($"Imported {ImportedWords.Count} words.");
                foreach (var dictionaryEntry in ImportedWords)
                {
                    var word = dictionaryEntry.CreateWord();
                    await wordsCollection.AddWordAsync(word, cts.Token);
                }
            }

            FilePath = string.Empty;
            ImportedWords.Clear();
        }
    }
}
