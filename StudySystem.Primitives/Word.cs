namespace StudySystem.Primitives
{
    public sealed class Word
    {
        public Word(string danish, string english, string phonetics)
        {
            Danish = danish;
            English = english;
            Phonetics = phonetics;
        }

        public string Danish { get; }
        public string English { get; }
        public string Phonetics { get; }
    }
}
