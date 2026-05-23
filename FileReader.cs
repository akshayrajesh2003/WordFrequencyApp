using System;
using System.IO;
using System.Collections.Generic;

namespace WordFrequencyApp
{
    public class FileReader
    {
        // Scans the folder path provided by the user and finds all files ending in .txt
        public IEnumerable<string> GetTextFiles(string directoryPath)
        {
            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException($"The directory '{directoryPath}' does not exist.");
            }

            return Directory.GetFiles(directoryPath, "*.txt");
        }

        // Safely opens a single file and extracts its entire text body as a string
        public string ReadFileContent(string filePath)
        {
            try
            {
                return File.ReadAllText(filePath);
            }
            catch (IOException ex)
            {
                Console.WriteLine($"[Error] Failed to read file {Path.GetFileName(filePath)}: {ex.Message}");
                return string.Empty;
            }
        }
    }
}