using System;
using System.Runtime.CompilerServices;

string[] listofwords = { "apple", "banana", "cherry", "date", "elderberry" };

Random random = new Random();

string randomWord = listofwords[random.Next(listofwords.Length)];

Console.WriteLine("Welcome to the Random Word Generator!");
Console.WriteLine($"Random word: {randomWord}");
Console.ReadKey();