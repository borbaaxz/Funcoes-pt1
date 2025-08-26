using System;

namespace MyApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Pede o nome
            Console.WriteLine("Digite seu nome:");
            string nome = Console.ReadLine();

            // Pede o tamanho (raio) do círculo
            Console.WriteLine("Digite o raio do círculo:");
            double raio = Convert.ToDouble(Console.ReadLine());

            // Calcula a área
            double area = Math.PI * Math.Pow(raio, 2);

            // Exibe o resultado
            Console.WriteLine($"{nome}, a área do círculo é: {area:F2}");
        }
    }
}
