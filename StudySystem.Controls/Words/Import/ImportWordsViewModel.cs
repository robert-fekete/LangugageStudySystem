using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Input;
using Common.UserInterface.Log;
using Common.UserInterface.Utils;
using Microsoft.Win32;
using StudySystem.Controls.Model;

namespace StudySystem.Controls.Words.Import
{
    internal class ImportWordsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private static readonly TimeSpan importTimeout = TimeSpan.FromMinutes(2);
        private readonly IWordsCollection wordsCollection;
        private readonly ILogger logger;
        private string? filePath;
        private IWordParser? selectedParser;

        public ImportWordsViewModel(IEnumerable<IWordParser> parsers, IWordsCollection wordsCollection, ILogger logger)
        {
            Parsers = parsers;
            this.wordsCollection = wordsCollection;
            this.logger = logger;
            OpenFileCommand = new CustomCommand(OpenFile, logger);
            ImportWordsCommand = new CustomCommand(ImportWords, CanImportWords, logger);
        }

        public ICommand OpenFileCommand { get; }
        public ICommand ImportWordsCommand { get; }
        public IEnumerable<IWordParser> Parsers { get; }

        public string? FilePath 
        { 
            get => filePath;
            set
            {
                if (filePath != value)
                {
                    filePath = value;
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(FilePath)));
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImportWordsCommand)));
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
                    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImportWordsCommand)));
                }
            }
        }

        private bool CanImportWords(object obj)
        {
            return !(SelectedParser is null
                || FilePath is null);
        }

        private Task OpenFile(object arg)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text files (*.txt;*.csv)|*.txt;*.csv|All files (*.*)|*.*";
            if (openFileDialog.ShowDialog() == true)
            {
                FilePath = openFileDialog.FileName;
            }

            return Task.CompletedTask;
        }

        private async Task ImportWords(object arg)
        {
            if (FilePath is null || SelectedParser is null)
            {
                throw new InvalidOperationException("Button shouldn't be enabled, if any input field is still null");
            }

            using (var cts = new CancellationTokenSource(importTimeout))
            {
                var lines = await File.ReadAllLinesAsync(FilePath, cts.Token);

                var words = SelectedParser.ParseLines(lines);
                await logger.LogInfoAsync($"Imported {words.Count} words.");
                foreach (var word in words)
                {
                    await wordsCollection.AddWordAsync(word.Danish, "", word.English, "", cts.Token);
                }
            }
        }
    }
}
