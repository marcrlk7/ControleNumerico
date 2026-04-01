using System;

class Program
{
    static void Main()
    {
        //Soma de Intervalo
        Console.Write("Digite o número inicial: ");
        int inicio = int.Parse(Console.ReadLine());

        Console.Write("Digite o número final: ");
        int fim = int.Parse(Console.ReadLine());

        int soma = 0;

        
        int menor = Math.Min(inicio, fim);
        int maior = Math.Max(inicio, fim);

        
        for (int i = menor; i <= maior; i++)
        {
            soma += i;
        }

        Console.WriteLine($"\nA soma de todos os números entre {menor} e {maior} é: {soma}");
    }
}