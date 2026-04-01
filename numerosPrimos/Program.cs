using System;

class Program
{
    static void Main()
    {
        //numeros primos
        Console.Write("Digite um número para verificar se é primo: ");
        if (int.TryParse(Console.ReadLine(), out int numero))
        {
            if (numero <= 1)
            {
                Console.WriteLine($"{numero} não é primo (números primos são maiores que 1).");
            }
            else
            {
                bool ehPrimo = true;

                for (int i = 2; i < numero; i++)
                {
                    if (numero % i == 0)
                    {
                        ehPrimo = false;
                        break; 
                    }
                }

                if (ehPrimo)
                    Console.WriteLine($"{numero} é um número primo!");
                else
                    Console.WriteLine($"{numero} não é um número primo.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }
}