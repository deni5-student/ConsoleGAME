using System;
using System.Runtime.CompilerServices;

string[] listofwords = { "apple", "banana", "cherry", "date", "elderberry" };

Random random = new Random();

string randomWord = listofwords[random.Next(listofwords.Length)];

HashSet<string> guessedLetters = new HashSet<string>();

int lives = 5;

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Welcome to the the Guessing Game! === ");
    Console.WriteLine($"Lives left: {lives}");

    Console.Write("Guess a word: ");

    bool isWordGuessed = true;

    foreach (char letter in randomWord)
    {
        if (guessedLetters.Contains(letter.ToString()))
        {
            Console.Write(letter + " ");
        }
        else
        {
            Console.Write("_ ");
            isWordGuessed = false;
        }
    }

    if (isWordGuessed)
    {
        Console.WriteLine("\nCongratulations! You've guessed the word: " + randomWord);
        break;
    }

    if (lives <= 0)
    {
        Console.WriteLine("\nGame Over! The word was: " + randomWord);
        break;
    }

    Console.WriteLine("\n\n Guessed letters: " + string.Join(", ", guessedLetters));

    Console.Write("Guess a letter: ");
    string input = Console.ReadLine().ToLower();

    if (!string.IsNullOrEmpty(input) && input.Length == 1)
    {
        guessedLetters.Add(input);
        if (!randomWord.Contains(input))
        {
            Console.WriteLine("Incorrect guess!");
            lives--;
        }
    }
    else
    {
        Console.WriteLine("Please enter a single letter.");
    }
}