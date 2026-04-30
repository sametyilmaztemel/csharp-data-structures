using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the SortedDictionary<TKey, TValue> in C#.
    /// Keys are maintained in sorted order (ascending by default), making it ideal
    /// for scenarios where ordered traversal is required without explicit sorting.
    /// 
    /// Internally implemented as a balanced binary search tree (red-black tree).
    /// Common use cases: book indexes, ordered dictionaries, ranking systems,
    /// time-series data with ordered keys.
    /// </summary>
    public class SortedDictionaryExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("     C# SortedDictionary<TKey, TValue> Examples");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Book Index — Letter → List of Topics ────────────────
            Console.WriteLine("── Book Index (Sorted by Letter) ─────────────");
            var bookIndex = new SortedDictionary<char, List<string>>();

            // Add entries — note keys will be auto-sorted alphabetically
            bookIndex.Add('C', new List<string> { "Collections", "Concurrency", "LINQ" });
            bookIndex.Add('A', new List<string> { "Arrays", "Asynchronous Programming" });
            bookIndex.Add('D', new List<string> { "Delegates", "Dictionaries" });
            bookIndex.Add('B', new List<string> { "Binary Search", "Boxing" });
            bookIndex.Add('E', new List<string> { "Exceptions", "Events", "Enumerations" });

            // Iterate — keys are automatically in ascending order
            Console.WriteLine("  Index entries (auto-sorted by key):\n");
            foreach (KeyValuePair<char, List<string>> entry in bookIndex)
            {
                Console.WriteLine($"  [{entry.Key}]");
                foreach (string topic in entry.Value)
                {
                    Console.WriteLine($"      • {topic}");
                }
            }
            Console.WriteLine();

            // ── 2. Adding & Accessing Entries ──────────────────────────
            Console.WriteLine("── Add / Access Operations ───────────────────");

            // Adding a new entry
            bookIndex.Add('F', new List<string> { "Files", "Functions" });
            Console.WriteLine("  Added 'F' entry");

            // Accessing a value by key
            if (bookIndex.TryGetValue('C', out List<string> cTopics))
            {
                Console.WriteLine($"  Topics under 'C': {string.Join(", ", cTopics)}");
            }

            // Adding a topic to an existing entry
            if (bookIndex.ContainsKey('A'))
            {
                bookIndex['A'].Add("Abstract Classes");
                Console.WriteLine($"  'A' topics updated: {string.Join(", ", bookIndex['A'])}");
            }
            Console.WriteLine();
