using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab.Act._17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter an integer between 1 and 10:");

                string input = Console.ReadLine();
                int number;

                if (int.TryParse(input, out number) && number >= 1 && number <= 10)
                {
                    Console.WriteLine($"Multiplication table for {number}:");

                    for (int i = 1; i <= 10; i++)
                    {
                        int product = number * i;
                        Console.WriteLine($"{number} x {i} = {product}");
                    }
                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter an integer between 1 and 10.");
                }

            
        }
    }

}

