using System;
using System.Collections.Generic;
using System.Linq;

namespace StudySystem.Dictionaries
{
    public class WordType : IEquatable<WordType>
    {
        private readonly string type;

        private WordType(string type)
        {
            this.type = type;
        }

        public string DisplayName => type;

        public bool Equals(WordType? other)
        {
            if (other == null)
            {
                return false;
            }

            return string.Equals(type, other.type, StringComparison.InvariantCultureIgnoreCase);
        }

        public override bool Equals(object? obj)
        {
            var other = obj as WordType;

            return Equals(other);
        }

        public override int GetHashCode() => 34944597 + EqualityComparer<string>.Default.GetHashCode(type);

        public override string ToString() => type;

        public static WordType FromOrdnet(string type)
        {
            return new WordType(WordTypeTranslator.FromOrdnet(type));
        }

        internal static WordType FromOxford(string type)
        {
            return new WordType(WordTypeTranslator.FromOxford(type));
        }

        private static class WordTypeTranslator
        {
            private static readonly IDictionary<string, string> fromOrdnet = new Dictionary<string, string>()
            {
                {"adj.", "adjective" },
                {"adj. pl.", "adjective" },
                {"adv.", "adverb" },
                {"artikel", "determiner" },
                {"formelt subjekt", "pronoun" },
                {"konj.", "conjunction" },
                {"præp.", "preposition" },
                {"pron.", "pronoun" },
                {"sb.", "noun" },
                {"sb. pl.", "noun" },
                {"talord (mængdetal)", "number" },
                {"talord (ordenstal)", "number" },
                {"udråbsord", "exclamation" },
                {"vb.", "verb" },
            };

            private static readonly IDictionary<string, string> fromOxford = new Dictionary<string, string>()
            {
                {"adjective", "adjective" },
                {"adverb", "adverb" },
                {"auxiliary verb", "verb" },
                {"cardinal number", "number" },
                {"conjunction", "conjunction" },
                {"determiner", "determiner" },
                {"exclamation", "exclamation" },
                {"interrogative adverb", "adverb" },
                {"modal verb", "verb" },
                {"noun", "noun" },
                {"phrasal verb", "verb" },
                {"plural noun", "noun" },
                {"possessive determiner", "pronoun" }, // Technically wrong, but ordnet categorizes these as pronouns
                {"possessive pronoun", "pronoun" },
                {"preposition", "preposition" },
                {"pronoun", "pronoun" },
                {"proper noun", "noun" },
                {"relative adverb", "adverb" },
                {"verb", "verb" },
            };

            internal static string FromOrdnet(string type)
            {
                if (!fromOrdnet.ContainsKey(type))
                {
                    throw new InvalidOperationException($"Ordnet word type definition doesn't contain {type}.");
                }
                return fromOrdnet[type];
            }

            internal static string FromOxford(string type)
            {
                if (!fromOxford.ContainsKey(type))
                {
                    throw new InvalidOperationException($"Oxford word type definition doesn't contain {type}.");
                }
                return fromOxford[type];
            }

            internal static bool VerifyConfig()
            {
                var ordnetValues = fromOrdnet.Values.Distinct();
                var oxfordValues = fromOxford.Values.Distinct();

                return ordnetValues.Except(oxfordValues).Count() == 0 && oxfordValues.Except(ordnetValues).Count() == 0;
            }
        }
    }
}
