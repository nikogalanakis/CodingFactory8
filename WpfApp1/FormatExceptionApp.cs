using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormaExceptionApp
{
    //<Summary>


    internal class Program
    {
        static void Main(string[] args) 
        {
            int num;
            while (true)
            {
                try
                {
                    Console.WriteLine("Παρακαλώ εισάγετε ένα ακέραιο (0 για έξοδο)"); Psrse
                    num = int.Parse(Console.ReadLine()!);
                    Console.WriteLine($"Εισαγατε τον ακέραιο: {num}");
                    if (num == 0) break;
                }
                catch (FormatException e)
                {
                    Console.WriteLine(e.Message)
                }
            }
        
    }
}
