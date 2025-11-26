using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Number_system_converter
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[] { 1, 4, 6, 7, 9 };

            int fahrenheit = 94;

            decimal celsius = (( (decimal)fahrenheit - 32) * 5) / 9;
            Console.WriteLine($"The temperature is {celsius} Celsius");
            Console.ReadLine();
        }
    }
}