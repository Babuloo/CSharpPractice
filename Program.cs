using System;

namespace CSharpPractice
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== C# Practice App ===");

            // 1. Variables and types
            string name = "Alex";
            int age = 25;
            double height = 1.75;

            Console.WriteLine($"Name: {name}, Age: {age}, Height: {height}m");

            // 2. Method call
            int sum = Add(10, 20);
            Console.WriteLine($"10 + 20 = {sum}");

            // 3. Class usage
            var person = new Person("Jordan", 30);
            person.Greet();

            // 4. Simple loop
            Console.WriteLine("\nCounting to 5:");
            for (int i = 1; i <= 5; i++)
            {
                Console.WriteLine(i);
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static int Add(int a, int b)
        {
            return a + b;
        }
    }

    class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }

        public void Greet()
        {
            Console.WriteLine($"Hello, I'm {Name} and I'm {Age} years old.");
        }
    }
}
