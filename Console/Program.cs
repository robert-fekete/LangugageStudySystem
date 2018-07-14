using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using StudySystem;

namespace Console
{
    class Program
    {
        static void Main(string[] args)
        {
            var csvPath = @"E:\Danish\PhoneticLearner\Dansk.txt";
            var words = File.ReadAllLines(csvPath).Select(l => { var parts = l.Split('\t'); return (parts[0], parts[1]); });
            var dClient = new OrdnetClient();
            var eClient = new OxfordClient();

            var blackList = new string[] {"exclamation", "determiner", "phrase", "predeterminer" };
            var few = eClient.GetWordTypesAsync("few").Result;

            var whiteList = new[] { "what", "brothers", "big", "can", "children", "any", "our", "their", "and", "or", "very", "half", "at", "guy", "own", "cheap", "lovely", "as", "later", "fun", "enough" };
            foreach (var word in words.Where(t => whiteList.Contains(t.Item2)))
            {
                (var danish, var english) = word;
                try
                {
                    var types1 = dClient.GetWordTypesAsync(danish).Result;
                    var danishSet = new HashSet<WordType>(types1);
                    var types2 = eClient.GetWordTypesAsync(english).Result;

                    var intersect = danishSet.Intersect(types2).ToList();
                    if (intersect.Count != 1)
                    {
                        System.Console.WriteLine($"{word}: D: {string.Join(',', types1)} E: {string.Join(',', types2)}");
                    }

                }
                catch (Exception)
                {
                    System.Console.WriteLine($"%%%%% {word}");
                }
            }
        }
    }
}
