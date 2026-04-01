using System;

class Program
{
    static void Main()
    {
        //fatorial
        Console.Write("Digite um número: ");
        int n = int.Parse(Console.ReadLine());

        if (n < 0)
        {
            Console.WriteLine("Não existe fatorial de número negativo.");
            return;
        }

        long fatorial = 1;
        Console.Write($"{n}! = ");

        
        for (int i = n; i >= 1; i--)
        {
            fatorial *= i;

            
            if (i > 1)
                Console.Write(i + ".");
            else
                Console.Write(i);
        }

        Console.WriteLine($" = {fatorial}");
    }
}