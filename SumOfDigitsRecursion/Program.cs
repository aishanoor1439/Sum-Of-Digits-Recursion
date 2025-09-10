using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SumOfDigitsRecursion
{
    internal class Program
    {
        static int SumOfDigits(int n)
        {
            if (n == 0)  
                return 0;

            return (n % 10) + SumOfDigits(n / 10);  
        }
        static void Main(string[] args)
        {
            Console.Write("Enter an integer: ");
            int number = int.Parse(Console.ReadLine());

            int result = SumOfDigits(number);
            Console.WriteLine("Sum of digits = " + result);
        }
    }
}
