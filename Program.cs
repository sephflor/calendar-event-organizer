using System;
using System.Collections.Generic;
using System.Linq;

namespace Calendar_event_Organizer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var events = new List<(string name, string date)>();

            Console.WriteLine("Enter 5 event name and dates:");

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Event name {i + 1}:");
                string name = Console.ReadLine();

                Console.Write($"Dates {i + 1}:");
                String date = Console.ReadLine();

                events.Add((name, date));
            }

            Console.WriteLine("Earliest to Latest");

            for (int i = 0; i < events.Count; i++)
            {
                Console.WriteLine(events[i]);
            }
        }
    }
}
