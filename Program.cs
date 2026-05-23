using System;
using System.Collections.Generic;
using System.IO;

namespace WordFrequencyApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("========================================");
            Console.WriteLine("   Text File Word Frequency Counter     ");
            Console.WriteLine("========================================\n");

            // 1. Get Directory Path from User
            Console.Write("Enter path to target directory: ");
            string dirPath = Console.ReadLine() ?? string.Empty;

            // 2. Select Version Mode (Version 1 vs Version 2)
            Console.Write("\nDo you want to use Version 2 (Truncate word endings)? (y/n): ");
            bool isVersion2 = (Console.ReadLine()?.ToLower() == "y");

            int n = 0, m = 0;
            if (isVersion2)
            {
                Console.Write("Enter length threshold (N): ");
                int.TryParse(Console.ReadLine(), out n);
                Console.Write("Enter characters to strip (M): ");
                int.TryParse(Console.ReadLine(), out m);
            }

            // Initialize our OOP Infrastructure
            FileReader fileReader = new FileReader();
            TextProcessor textProcessor = new TextProcessor();
            WordCounter wordCounter = new WordCounter();

            try
            {
                var files = fileReader.GetTextFiles(dirPath);
                int fileCount = 0;

                Console.WriteLine("\n[Processing Files...]");
                foreach (var file in files)
                {
                    Console.WriteLine($" -> Reading: {Path.GetFileName(file)}");
                    string content = fileReader.ReadFileContent(file);
                    
                    // Extracts and cleans the words (handles Version 2 truncation parameters if set)
                    var words = textProcessor.ExtractWords(content, n, m);
                    wordCounter.AddWords(words);
                    fileCount++;
                }

                if (fileCount == 0)
                {
                    Console.WriteLine("No .txt files found in the specified directory.");
                    return;
                }

                // 3. Displaying Results using a KeyValuePair loop
                Console.WriteLine("\n========================================");
                Console.WriteLine($" RESULTS (Total Files Processed: {fileCount})");
                Console.WriteLine("========================================");
                Console.WriteLine($"{"Word",-25} | {"Frequency",-10}");
                Console.WriteLine(new string('-', 40));

                foreach (KeyValuePair<string, int> entry in wordCounter.GetCounts())
                {
                    Console.WriteLine($"{entry.Key,-25} | {entry.Value,-10}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n[Fatal Error]: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}