using System;
using System.Collections.Generic;

namespace DataStructures
{
    /// <summary>
    /// Demonstrates the LinkedList<T> doubly-linked list in C#.
    /// Each node holds a value and references to both the next and previous nodes,
    /// enabling O(1) insertions/removals at known positions.
    /// 
    /// Common use cases: route planners, playlist navigation, undo/redo buffers,
    /// insertion-heavy workloads where List<T> shifts would be expensive.
    /// </summary>
    public class LinkedListExamples
    {
        // ─── Entry Point ───────────────────────────────────────────────
        public static void Main()
        {
            Console.WriteLine("═══════════════════════════════════════════════");
            Console.WriteLine("        C# LinkedList<T> Examples              ");
            Console.WriteLine("═══════════════════════════════════════════════\n");

            // ── 1. Building a Travel Route ──────────────────────────────
            Console.WriteLine("── Building a Travel Route ────────────────────");
            var route = new LinkedList<string>();

            // Add cities to the route
            route.AddLast("London");
            route.AddLast("Paris");
            route.AddLast("Rome");
            Console.WriteLine("  Route: " + string.Join(" → ", route));

            // Add a city at the beginning (starting point)
            route.AddFirst("Edinburgh");
            Console.WriteLine("  After AddFirst(\"Edinburgh\"): " + string.Join(" → ", route));

            // Add a city after a specific node
            LinkedListNode<string> parisNode = route.Find("Paris");
            if (parisNode != null)
            {
                route.AddAfter(parisNode, "Barcelona");
                Console.WriteLine("  After AddAfter(Paris, Barcelona): " + string.Join(" → ", route));
            }