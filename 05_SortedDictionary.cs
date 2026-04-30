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