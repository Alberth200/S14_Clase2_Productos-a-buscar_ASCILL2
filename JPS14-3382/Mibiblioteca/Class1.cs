using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Mibiblioteca
{
    public class Class1
    {
       static  string[] Vproductos = {"Zapatos", "inca cola 600ml", "oreo 120g", "inca chips 90g" };
       static float[] Vprecios = {124f,2.2f,1f,5f };

        public void mostrar() { 
        
            for (int i = 0; i < Vproductos.Length; i++) { 
              Console.WriteLine("{0} S/. {1}", Vproductos[i], Vprecios[i]);
            
            }        
        }
        public void ordenar()
        {
            Console.WriteLine("PRODUCTOS ORDENADOS: ");

            for (int i = 0; i < Vproductos.Length; i++)
            {

                for (int j = 0; j < Vproductos.Length - 1; j++)
                {
                    string producto1= Vproductos[j];
                    string producto2= Vproductos[j+1];
                    if (producto1[0] > producto2[0])
                    {
                        string aux = Vproductos[j];
                        Vproductos[j] = Vproductos[j + 1];
                        Vproductos[j + 1] = aux;

                    }

                }

            }
            mostrar();

        }
        public void buscar() {
            Console.WriteLine("ingrese el nombre del producto a buscar: ");
            string buscando = Console.ReadLine();
            //alt 201 202 205 203 187 186 200 206 188
            Console.WriteLine("╔════════════════════╦══════════╗"); 
            Console.WriteLine("║      PRODUCTOS     ║  PRECIOS ║");
            Console.WriteLine("╠════════════════════╬══════════╣");
                        //204                                        //185
            for (int i = 0;i < Vproductos.Length;i++) 
            {
                if (Vproductos[i].Contains(buscando))
                {
                  Console.WriteLine("║{0,-20}║S/. {1,-6}║", Vproductos[i], Vprecios[i]);
                }                      //encontrado
                
            }
            Console.WriteLine("╚════════════════════╩══════════╝");
                                                   //202
        }
    }
}
