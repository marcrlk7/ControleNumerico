using System;

class Program
{
    static void Main()
    {
        //Serie de Fibonacci
        int n = 15; 
        long a = 0; 
        long b = 1; 

        Console.WriteLine($"Os primeiros {n} números da sequência de Fibonacci:");

        for (int i = 1; i <= n; i++)
        {
            Console.Write(a + " ");

            
            long proximo = a + b;

            
            a = b;
            b = proximo;
        }

        Console.WriteLine();
    }
}