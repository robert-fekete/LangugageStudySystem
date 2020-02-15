namespace StudySystem.Controls.Words
{
    internal class EntryBuilder
    {
        public string Danish { get; set; }

        public string English { get; set; }

        public string Type { get; set; }

        public bool IsValid => !string.IsNullOrEmpty(Danish) && !string.IsNullOrEmpty(English) && !string.IsNullOrEmpty(Type);
    }
}
