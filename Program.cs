using System;
using System.Runtime.CompilerServices;

string[] listofwords = { "apple", "banana", "cherry", "date", "elderberry" };

Random random = new Random();

string randomWord = listofwords[random.Next(listofwords.Length)];

HashSet<string> guessedWords = new HashSet<string>();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Welcome to the the Guessing Game! === ");

    Console.Write("Guess a word: ");

    foreach (char letter in randomWord)
    {
        if (guessedWords.Contains(letter.ToString()))
        {
            Console.Write(letter + " ");
        }
        else
        {
            Console.Write("_ ");
        }
    }

    Console.WriteLine("\n\n Guessed words: " + string.Join(", ", guessedWords));

    Console.Write("Guess a letter: ");
    string input = Console.ReadLine().ToLower();

    if (!string.IsNullOrEmpty(input) && input.Length == 1)
    {
        guessedWords.Add(input);
        if (!randomWord.Contains(input))
        {
            Console.WriteLine("Incorrect guess!");
        }
    }
    else
    {
        Console.WriteLine("Please enter a single letter.");
    }
}