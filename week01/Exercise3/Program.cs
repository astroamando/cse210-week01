using System;

class Program
{
    static void Main(string[] args)
    {
        // Número mágico fixo (pode ser alterado)
        int magicNumber = 42;

        int guess = -1;

        Console.WriteLine("Guess the magic number!");

        // Continua até acertar
        while (guess != magicNumber)
        {
            Console.Write("What is your guess? ");
            string input = Console.ReadLine();
            guess = int.Parse(input);

            if (guess < magicNumber)
            {
                Console.WriteLine("Higher");
            }
            else if (guess > magicNumber)
            {
                Console.WriteLine("Lower");
            }
            else
            {
                Console.WriteLine("You guessed it!");
            }
        }
    }
}
