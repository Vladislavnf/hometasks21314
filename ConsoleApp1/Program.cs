using System;
using System.Threading.Tasks;

class Program
{
    static string result = ""; // спільний ресурс
    static object locker = new object(); // для блокування

    static void Main()
    {
        Console.Write("Enter num: ");
        int n = int.Parse(Console.ReadLine());

        Task[] tasks = new Task[n];

        for (int i = 0; i < n; i++)
        {
            int index = i; // важливо для замикання

            tasks[i] = Task.Run(() =>
            {
                char letter = (char)('a' + index);

                // імітація різного часу виконання
                Random rnd = new Random();
                Task.Delay(rnd.Next(100, 1000)).Wait();

                lock (locker) // щоб не було каші в рядку
                {
                    result += letter;
                    Console.WriteLine($"Processing letter {index + 1} ({letter}): {result}");
                }
            });
        }

        Task.WaitAll(tasks);

        Console.WriteLine($"Result: {result}");
    }
}