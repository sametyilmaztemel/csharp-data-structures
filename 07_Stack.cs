using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the Stack<T> collection in C# (LIFO — Last In, First Out).
    /// Elements are pushed onto the top and popped from the top.
    /// 
    /// Common use cases: undo/redo operations, expression evaluation,
    /// depth-first search (DFS), browser history, bracket matching,
    /// digit decomposition, call stacks.
    /// </summary>
    public class StackExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("           C# Stack<T> Examples                ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Basic Push / Pop / Peek ──────────────────────────────
            Console.WriteLine("── Basic Push / Pop / Peek ────────────────────");
            var stack = new Stack<string>();

            // Push — add elements to the top
            stack.Push("First");
            stack.Push("Second");
            stack.Push("Third");
            stack.Push("Fourth");

            Console.WriteLine($"  Stack (top→bottom): {string.Join(", ", stack)}");
            Console.WriteLine($"  Count: {stack.Count}");
            Console.WriteLine();

            // Peek — view the top element without removing it
            Console.WriteLine($"  Peek() → \"{stack.Peek()}\" (stack unchanged)");
            Console.WriteLine($"  Count after Peek: {stack.Count}");
            Console.WriteLine();

            // Pop — remove and return the top element (LIFO)
            Console.WriteLine("  Popping all elements:");
            while (stack.Count > 0)
            {