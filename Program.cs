using System;
using System.Collections.Generic;

string[] listofwords = { "apple", "banana", "cherry", "date", "elderberry" };
Random random = new Random();
string randomWord = listofwords[random.Next(listofwords.Length)];

HashSet<string> guessedLetters = new HashSet<string>();
int lives = 6;
string message = "";

while (true)
{
    Console.Clear();
    Console.WriteLine("=== Welcome to Hangman! ===");
    Console.WriteLine($"Lives left: {lives}");

    if (!string.IsNullOrEmpty(message))
    {
        Console.WriteLine($"\n> {message}");
        message = "";
    }

    Console.Write("\nGuess a word: ");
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
        Console.WriteLine("\n\nCongratulations! You've guessed the word: " + randomWord);
        break;
    }

    if (lives <= 0)
    {
        Console.WriteLine("\n\nGame Over! The word was: " + randomWord);
        break;
    }

    Console.WriteLine("\n\nGuessed letters: " + string.Join(", ", guessedLetters));

    Console.Write("Guess a letter: ");
    string input = Console.ReadLine()?.ToLower() ?? "";

    if (string.IsNullOrEmpty(input) || input.Length != 1 || !char.IsLetter(input[0]))
    {
        message = "Invalid input! Please enter a single letter (a-z).";
    }
    else if (guessedLetters.Contains(input))
    {
        message = $"You already guessed '{input}'! Try another letter.";
    }
    else
    {
        guessedLetters.Add(input);
        if (!randomWord.Contains(input))
        {
            message = $"Incorrect guess! '{input}' is not in the word.";
            lives--;
        }
    }
}

Console.ReadKey();