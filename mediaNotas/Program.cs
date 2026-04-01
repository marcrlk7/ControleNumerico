using System;

class Program
{
    static void Main()
    {
        //media notaas
        Console.Write("Quantas notas você deseja digitar? ");
        int quantidade = int.Parse(Console.ReadLine());

        double soma = 0;

        
        for (int i = 1; i <= quantidade; i++)
        {
            Console.Write($"Digite a {i}ª nota: ");
            double nota = double.Parse(Console.ReadLine());

            
            soma += nota;
        }

        
        double media = soma / quantidade;

        
        Console.WriteLine($"\nA soma total é: {soma}");
        Console.WriteLine($"A média aritmética das {quantidade} notas é: {media:F2}");
    }
}