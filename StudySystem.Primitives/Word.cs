namespace StudySystem.Primitives
{
    public sealed class Word
    {
        // TODO null for non-existing phonetics instead of empty string?
        public Word(int id, string danish, string english, string phonetics, string type)
        {
            Id = id;
            Danish = danish;
            English = english;
            Phonetics = phonetics;
            Type = type;
        }

        public int Id { get; }
        public string Danish { get; }
        public string English { get; }
        public string Phonetics { get; }
        public string Type { get; }
    }
}
