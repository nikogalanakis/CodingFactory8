using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp1
{
    internal class Program
    {
        static void Main(string[], string[] args)
        {
            string[] cities = { "Athens", "London", "Paris" };
            foreach(string city in cities) {
                Console.WriteLine(city+" ");
        }
    }
}
