namespace StudySystem.Primitives
{
    public sealed class Word
    {
        public Word(string danish, string english, string phonetics, string type)
        {
            Danish = danish;
            English = english;
            Phonetics = phonetics;
            Type = type;
        }

        public string Danish { get; }
        public string English { get; }
        public string Phonetics { get; }
        public string Type { get; }
    }
}
