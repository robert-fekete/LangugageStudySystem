namespace StudySystem.Primitives
{
    public sealed class Word
    {
        // TODO null for non-existing phonetics instead of empty string?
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
