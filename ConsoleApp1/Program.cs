using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            int n1, n2, n3, r;
            Console.WriteLine("Ingrese los 3 números");
            n1 = int.Parse(Console.ReadLine());
            n2 = int.Parse(Console.ReadLine());
            n3 = int.Parse(Console.ReadLine());

            r = (n1 + n2 + n3) / 3;
            Console.WriteLine("El promedio de los numeros es:" + r);

        }
    }
}
