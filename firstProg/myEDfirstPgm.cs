using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace myEDfirstPgm
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int loopLimit = 3;

            Console.WriteLine("Starting For-Loop");
            for (int i = 1; i <= loopLimit; i++)
            {
                Console.WriteLine($"Loop iteration: {i}");
            }
            Console.WriteLine("\nStarting While-Loop");
            int count = 0;
            while (count < 12)
            {
                Console.WriteLine("Still looping...");
                count++;
            }
            float itemPrice = 5.00f;
            float totalTax = CalculateTax(itemPrice);
            if (totalTax > 1.0f)
            {
                Console.WriteLine($"\nTax is high: {totalTax}");
            }
            else
            {
                Console.WriteLine($"\nTax is low: {totalTax}");
            }
            Console.WriteLine("\nPress any key to exit.");
            Console.ReadKey();
        }

        static float CalculateTax(float price)
        {
            float rate = 0.07f;
            return price * rate;
        }
    }
}
