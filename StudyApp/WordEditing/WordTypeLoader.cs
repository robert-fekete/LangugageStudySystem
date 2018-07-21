using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using StudySystem;

namespace StudyApp.WordEditing
{
    internal class WordTypeLoader : INotifyPropertyChanged
    {
        private readonly IDictionaryClient client;
        private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

        private IEnumerable<WordType> types;


        public WordTypeLoader(IDictionaryClient client)
        {
            this.client = client;
        }
        
        public IEnumerable<WordType> Types
        {
            get => types;
            set
            {
                types = value;
                OnPropertyChanged();
            }
        }

        public int? Count => types?.Count();

        public async Task Load(string word)
        {
            StopPreviousRequest();

            if (string.IsNullOrEmpty(word))
            {
                return;
            }

            var cancellationToken = cancellationTokenSource.Token;
            try
            {
                var newTypes = await client.GetWordTypesAsync(word, cancellationToken);

                if (cancellationToken.IsCancellationRequested)
                {
                    // If new word was requested during the loading then this result is invalid now
                    return;
                }
                types = newTypes;
            }
            catch (TaskCanceledException)
            {
                types = new WordType[0];
                Debug.WriteLine("Type fetching task was cancelled");
            }
            catch (InvalidOperationException ex)
            {
                types = new WordType[0];
                Debug.WriteLine($"Error while loading {word}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Unexpected error: {ex.Message}.");
                throw;
            }

            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(Types));
        }

        private void StopPreviousRequest()
        {
            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
            cancellationTokenSource = new CancellationTokenSource();

            types = null;
            OnPropertyChanged(nameof(Count));
            OnPropertyChanged(nameof(Types));
        }

        private void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
