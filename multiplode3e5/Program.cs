using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Números entre 1 e 100 que são múltiplos de 3 e 5 simultaneamente:");
        //multiplicador de 3 e 5
        
        for (int i = 1; i <= 100; i++)
        {
            
            if (i % 3 == 0 && i % 5 == 0)
            {
                Console.WriteLine(i);
            }
        }
    }
}