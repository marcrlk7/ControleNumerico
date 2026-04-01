using System;

class Program
{
    static void Main()
    {
        //contagem
        Console.Write("Digite um número: ");

        
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            Console.WriteLine("\nContagem regresiva: ");

            
            for (int i = numero; i >= 0; i--)
            {
                Console.WriteLine(i);
            }

            
        }
        else
        {
            Console.WriteLine("Por favor, digite um número inteiro válido.");
        }
    }
}