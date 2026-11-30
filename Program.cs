using System;
using System.Collections.Generic;

while (true)
{
    Console.Clear();
    Console.WriteLine("=== CONSOLE GAME MENU ===");
    Console.WriteLine("1. Play Hangman");
    Console.WriteLine("2. Play Rock, Paper, Scissors");
    Console.WriteLine("0. Exit");
    Console.Write("\nChoose an option: ");

    string menuChoice = Console.ReadLine()?.Trim() ?? "";

    switch (menuChoice)
    {
        case "1":
            PlayHangman();
            break;
        case "2":
            PlayRockPaperScissors();
            break;
        case "0":
            Console.WriteLine("\nThanks for playing! Goodbye.");
            return;
        default:
            Console.WriteLine("\nInvalid choice! Please press 1, 2, or 0.");
            Console.ReadKey();
            break;
    }
}


void PlayRockPaperScissors()
{
    string[] choices = { "rock", "paper", "scissors" };
    Random random = new Random();
    int playerScore = 0;   // 1. Opret point til spiller
    int computerScore = 0; // 2. Opret point til computer

    while (true)
    {
        Console.Clear();
        Console.WriteLine("=== Rock, Paper, Scissors (First to 3) ===");
        Console.WriteLine($"Score: You {playerScore} - Computer {computerScore}\n"); // 3. Vis stillingen

        Console.WriteLine("Choose rock, paper, or scissors (or type 'exit' to quit):");
        string userChoice = Console.ReadLine()?.ToLower().Trim() ?? "";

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
            Console.WriteLine("You win this round!");
            playerScore++; // Giv spilleren 1 point
        }
        else
        {
            Console.WriteLine("Computer wins this round!");
            computerScore++; // Giv computeren 1 point
        }

        // 4. Tjek om nogen har nået 3 point
        if (playerScore == 3)
        {
            Console.WriteLine($"\nCongratulations! You won the match {playerScore} - {computerScore}!");
            Console.ReadKey();
            break;
        }

        if (computerScore == 3)
        {
            Console.WriteLine($"\nGame Over! Computer won the match {computerScore} - {playerScore}!");
            Console.ReadKey();
            break;
        }

        Console.WriteLine("\nPress any key for next round...");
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

