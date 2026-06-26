using System;
using System.Threading.Tasks.Dataflow;

namespace micka
{
    class Program
    {
        static string Name(string name)
        {
            string[] parts = name.Split(' ');

            string lastName = parts[parts.Length - 1];
            string remainingString = string.Join(" ", parts, 0, parts.Length - 1);

            return lastName + ", " + remainingString;
        }

        static string Capitalize(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            string[] words = text.Split(' ');
            for (int i = 0; i < words.Length; i++)
            {
                if (!string.IsNullOrEmpty(words[i]))
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }
            return string.Join(" ", words);
        }

        static void Main(string[] args)
        {
            int nameCount = 0;

            while (true)
            {
                Console.WriteLine("Enter your name (or type 'exit' to quit): ");
                string name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name) || name.Trim().ToLower() == "exit")
                {
                    Console.WriteLine($"Goodbye! You formatted {nameCount} name(s).");
                    break;
                }

                string myName = Name(name);
                string fullName = Capitalize(myName);

                Console.WriteLine(fullName);
                Console.WriteLine();

                nameCount++;
            }
        }
    }
}