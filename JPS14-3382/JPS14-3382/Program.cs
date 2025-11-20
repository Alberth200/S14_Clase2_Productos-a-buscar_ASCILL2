using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mibiblioteca;
namespace JPS14_3382
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Class1 C = new Class1();

            C.mostrar();
            C.ordenar();
            C.buscar();
            Console.ReadKey();
        }
    }
}
