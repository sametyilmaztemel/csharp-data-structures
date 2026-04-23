using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the HashSet<T> collection in C#.
    /// A HashSet stores unique elements and provides O(1) average-time
    /// add, remove, and lookup operations. It supports mathematical set
    /// operations such as union, intersection, and difference.
    /// 
    /// Common use cases: removing duplicates, membership testing,
    /// set algebra (union, intersection, difference).
    /// </summary>
    public class HashSetExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("           C# HashSet<T> Examples              ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Basic Operations with Vowels ─────────────────────────
            Console.WriteLine("── English Vowels ─────────────────────────────");
            var vowels = new HashSet<char> { 'a', 'e', 'i', 'o', 'u' };

            Console.WriteLine($"  Initial vowels: {string.Join(", ", vowels)}");
            Console.WriteLine($"  Count         : {vowels.Count}");
            Console.WriteLine();

            // ── 2. Add & Remove ─────────────────────────────────────────
            Console.WriteLine("── Add / Remove Operations ───────────────────");
