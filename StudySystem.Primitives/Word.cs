namespace StudySystem.Primitives
{
    public sealed class Word
    {
        public Word(string danish, string english, string phonetic)
        {
            Danish = danish;
            English = english;
            Phonetic = phonetic;
        }

        public string Danish { get; }
        public string English { get; }
        public string Phonetic { get; }
    }
}
