using System;
using System.Collections.Generic;
using System.Linq;

namespace WordFrequencyApp
{
    public class TextProcessor
    {
        // Define punctuation characters to strip out
        private static readonly char[] PunctuationChars = 
            ['.', ',', ';', ':', '!', '?', '"', '(', ')', '[', ']', '{', '}', '-', '_', '*', '/', '\\'];

        public IEnumerable<string> ExtractWords(string text, int n = 0, int m = 0)
        {
            if (string.IsNullOrWhiteSpace(text))
                return Enumerable.Empty<string>();

            // Split by whitespace characters (spaces, newlines, tabs)
            string[] rawTokens = text.Split(new char[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            List<string> processedWords = new List<string>();

            foreach (string token in rawTokens)
            {
                // Convert to lowercase and strip punctuation from the edges of the word
                string cleanWord = token.ToLower().Trim(PunctuationChars);

                if (string.IsNullOrEmpty(cleanWord))
                    continue;

                // Version 2 Extension: If the word length is greater than N, chop off the last M characters
                if (n > 0 && m > 0 && cleanWord.Length > n)
                {
                    int targetLength = Math.Max(0, cleanWord.Length - m);
                    cleanWord = cleanWord.Substring(0, targetLength);
                }

                if (!string.IsNullOrEmpty(cleanWord))
                {
                    processedWords.Add(cleanWord);
                }
            }

            return processedWords;
        }
    }
}