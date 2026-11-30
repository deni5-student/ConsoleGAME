using System;
using System.Collections.Generic;

PlayRockPaperScissors();

void PlayRockPaperScissors()
{
    string[] choices = { "rock", "paper", "scissors" };
    Random random = new Random();

    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== Rock, Paper, Scissors ===");
        Console.WriteLine("Choose rock, paper, or scissors (or type 'exit' to quit):");
        string userChoice = Console.ReadLine()?.ToLower() ?? "";
        if (userChoice == "exit")
        {
            break;
        }
        if (!Array.Exists(choices, choice => choice == userChoice))
        {
            Console.WriteLine("Invalid choice! Please try again.");
            Console.ReadKey();
            continue;
        }
        string computerChoice = choices[random.Next(choices.Length)];
        Console.WriteLine($"Computer chose: {computerChoice}");
        if (userChoice == computerChoice)
        {
            Console.WriteLine("It's a tie!");
        }
        else if ((userChoice == "rock" && computerChoice == "scissors") ||
                 (userChoice == "paper" && computerChoice == "rock") ||
                 (userChoice == "scissors" && computerChoice == "paper"))
        {
            Console.WriteLine("You win!");
        }
        else
        {
            Console.WriteLine("You lose!");
        }
        Console.WriteLine("\nPress any key to play again...");
        Console.ReadKey();
    }
}

void PlayHangman()
{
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

}

