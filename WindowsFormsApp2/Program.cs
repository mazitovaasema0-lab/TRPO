using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите значние X = ");
            string s = Console.ReadLine();
            double x = double.Parse(s);
            Console.WriteLine("Привет, Мир!");
            Console.ReadKey();
        }
    }
}
