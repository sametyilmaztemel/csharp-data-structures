using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the Dictionary<TKey, TValue> collection in C#.
    /// A dictionary stores key-value pairs and provides O(1) average-time lookups by key.
    /// 
    /// Common use cases: phone books, configuration settings, caching, data lookups.
    /// </summary>
    public class DictionaryExamples
    {
        /// <summary>
        /// Simple Employee (Personel) class used to demonstrate value-type storage in dictionaries.
        /// </summary>
        public class Employee
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Department { get; set; }

            public Employee(int id, string fullName, string department)
            {
                Id = id;
                FullName = fullName;
                Department = department;
            }

            public override string ToString()
            {
                return $"[{Id}] {FullName} — {Department}";
            }
        }

        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("       C# Dictionary<TKey, TValue> Examples    ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. City Area-Code Lookup (int key → string value) ───────
            // Maps international city names to their telephone area codes.