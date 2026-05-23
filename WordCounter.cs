using System;
using System.Collections.Generic;

namespace WordFrequencyApp
{
    public class WordCounter
    {
        private readonly Dictionary<string, int> _wordCounts;

        public WordCounter()
        {
            // Initializes our frequency tracker map
            _wordCounts = new Dictionary<string, int>();
        }

        // Loops through processed words and tracks their occurrences
        public void AddWords(IEnumerable<string> words)
        {
            foreach (string word in words)
            {
                if (_wordCounts.ContainsKey(word))
                {
                    _wordCounts[word]++;
                }
                else
                {
                    _wordCounts[word] = 1;
                }
            }
        }

        // Exposes the collection so we can print the results in Program.cs
        public Dictionary<string, int> GetCounts()
        {
            return _wordCounts;
        }

        public void Clear()
        {
            _wordCounts.Clear();
        }
    }
}