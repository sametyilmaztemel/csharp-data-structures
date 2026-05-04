using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the SortedSet<T> collection in C#.
    /// A SortedSet maintains elements in sorted order and guarantees uniqueness.
    /// It supports mathematical set operations and provides efficient range queries.
    /// 
    /// Internally implemented as a red-black tree.
    /// Common use cases: leaderboards, priority sets, range queries,
    /// unique sorted collections, set algebra.
    /// </summary>
    public class SortedSetExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("         C# SortedSet<T> Examples              ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Basic Operations ─────────────────────────────────────
            Console.WriteLine("── Basic Add / Remove ─────────────────────────");
            var scores = new SortedSet<int> { 85, 92, 78, 95, 88 };

            Console.WriteLine($"  Initial scores (auto-sorted): {string.Join(", ", scores)}");

            scores.Add(70);       // Add a new element
            scores.Add(92);       // Duplicate — ignored
            Console.WriteLine($"  After Add(70), Add(92): {string.Join(", ", scores)}");

            scores.Remove(78);
            Console.WriteLine($"  After Remove(78):       {string.Join(", ", scores)}");