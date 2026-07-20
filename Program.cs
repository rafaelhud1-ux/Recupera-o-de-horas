using System;

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        Console.WriteLine("=== Pedra, Papel e Tesoura ===");
        Console.WriteLine("1 - Pedra");
        Console.WriteLine("2 - Papel");
        Console.WriteLine("3 - Tesoura");
        Console.Write("Escolhe uma opção: ");

        int jogador = Convert.ToInt32(Console.ReadLine());

        int computador = rnd.Next(1, 4);

        Console.WriteLine();

        if (computador == 1)
            Console.WriteLine("Computador: Pedra");
        else if (computador == 2)
            Console.WriteLine("Computador: Papel");
        else
            Console.WriteLine("Computador: Tesoura");

        if (jogador == computador)
        {
            Console.WriteLine("Empate!");
        }
        else if ((jogador == 1 && computador == 3) ||
                 (jogador == 2 && computador == 1) ||
                 (jogador == 3 && computador == 2))
        {
            Console.WriteLine("Ganho");
        }
        else
        {
            Console.WriteLine("Perdeu!");
        }

        Console.ReadKey();
    }
}