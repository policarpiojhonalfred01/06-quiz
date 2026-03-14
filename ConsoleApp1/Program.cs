using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            String[] classmatenames = { "Alfred", "Ash", "Glenn", "Ahyian", "LJ", "Rafael" };
            Console.WriteLine("Classmates:");
            foreach (string name in classmatenames)
            {
                Console.WriteLine(name);
            } 
        char[,] letters = {
            { 'A', 'B', 'C' },
            { 'D', 'E', 'F' }
        };

        Console.WriteLine("\nAlphabet Array:");
        for (int i = 0; i< 2; i++)
        {
            for (int j = 0; j< 3; j++)
            {
                Console.Write(letters[i, j] + " ");
            }
    Console.WriteLine();
        }

string message = "hello everyone";

if (message.Contains("hello"))
{
    Console.WriteLine("\nThe message contains 'hello'");
}
else
{
    Console.WriteLine("\nThe message does not contain 'hello'");
}
    }
}
        }
   

