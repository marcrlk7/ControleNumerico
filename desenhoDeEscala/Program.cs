using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a altura da escada (número de linhas): ");
        if (int.TryParse(Console.ReadLine(), out int x))
        {
            //desenho de escala
            for (int i = 1; i <= x; i++)
            {
                
                for (int j = 1; j <= i; j++)
                {
                    Console.Write("*");
                }

               
                Console.WriteLine();
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }
}