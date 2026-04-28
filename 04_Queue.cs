using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the Queue<T> collection in C# (FIFO — First In, First Out).
    /// Elements are enqueued at the back and dequeued from the front.
    /// 
    /// Common use cases: task scheduling, breadth-first search (BFS),
    /// print job queues, message processing pipelines.
    /// </summary>
    public class QueueExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("            C# Queue<T> Examples               ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Basic Queue Operations ───────────────────────────────
            Console.WriteLine("── Basic Queue Operations ─────────────────────");
            var tasks = new Queue<string>();

            // Enqueue — add elements to the back of the queue
            tasks.Enqueue("Download files");
            tasks.Enqueue("Parse data");
            tasks.Enqueue("Generate report");
            tasks.Enqueue("Send email notification");

            Console.WriteLine($"  Queue contents: {string.Join(" → ", tasks)}");
            Console.WriteLine($"  Count: {tasks.Count}");
            Console.WriteLine();

            // Peek — view the front element without removing it
            Console.WriteLine("── Peek & Dequeue ─────────────────────────────");
            Console.WriteLine($"  Peek()  → {tasks.Peek()}  (queue unchanged)");
            Console.WriteLine($"  Count   → {tasks.Count}");
            Console.WriteLine();