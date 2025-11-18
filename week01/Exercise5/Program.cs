using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter a word: ");
        string word = Console.ReadLine();

        Console.Write("Enter a number: ");
        string input = Console.ReadLine();
        int number = int.Parse(input);

        for (int i = 0; i < number; i++)
        {
            Console.WriteLine(word);
        }
    }
}
