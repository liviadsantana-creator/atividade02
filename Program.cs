using System;

class Program
{
    static void Main()
    {
        Console.Write("Digite a primeira nota: ");
        double n1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a segunda nota: ");
        double n2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Digite a terceira nota: ");
        double n3 = Convert.ToDouble(Console.ReadLine());

        double soma = n1 + n2 + n3;
        double media = soma / 3;

        Console.WriteLine($"\nSoma = {soma}");
        Console.WriteLine($"Média = {media:F2}");
    }
}


