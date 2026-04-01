using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tabuada
{
    //tabuada
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Digite o numero");
            if (int.TryParse(Console.ReadLine(), out int numero)) 
            {
                Console.WriteLine($"\nTabuada do {numero}: ");
                

                for (int i = 1; i <= 10; i++)
                {
                    int resultado = numero * i;
                     Console.WriteLine($"{numero} x {i} = {resultado}");
                }
                

            }
            else
            {
                Console.WriteLine("digite numero inteiro valido");
            }
        }
    }

}