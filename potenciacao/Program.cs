using System;

class Program
{
    static void Main()
    {
        //potenciacao
        Console.Write("Digite a base: ");
        int baseNum = int.Parse(Console.ReadLine());

        Console.Write("Digite o expoente: ");
        int expoente = int.Parse(Console.ReadLine());

        
        long resultado = 1;

        
        for (int i = 1; i <= expoente; i++)
        {
            resultado *= baseNum;
        }

        
        Console.WriteLine($"\nO resultado de {baseNum} elevado a {expoente} é: {resultado}");
    }
}