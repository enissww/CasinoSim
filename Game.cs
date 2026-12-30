using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CasinoSIM
{
    internal class Game
    {
        public void DiceGame(Player player)
        {
            Random random = new Random();
            int randomDice = random.Next(1, 7);

            Console.Write("Your Guess is: ");
            int playerGuess = int.Parse(Console.ReadLine());

            if (playerGuess < 1 || playerGuess > 6)
            {
                Console.WriteLine("Invalid guess!");
                return;
            }

            if (playerGuess == randomDice)
            {
                Console.WriteLine("You WON, +20 points!");
                player.AddBalance(20);
            }
            else
            {
                Console.WriteLine($"Wrong! The dice number was {randomDice}.");
                Console.WriteLine("You lost 10 points!");
                player.WithDrawBalance(10);
            }

            player.AddPlayedGame();
        }

        public void RouletteGame(Player player)
        {
            Random random = new Random();
            int randomColor = random.Next(0, 2);

            Console.WriteLine("Choose Red or Black:");
            string choice = Console.ReadLine();
            string randomColorName;

            if (randomColor == 0)
            {
                randomColorName = "Red";
            }
            else
            {
                randomColorName = "Black";
            }

            if (choice == randomColorName)
            {
                Console.WriteLine("You WON, +20 points!");
                player.AddBalance(20);
            }
            else
            {
                Console.WriteLine($"Wrong! The color was {randomColorName}.");
                Console.WriteLine("You lost 10 points!");
                player.WithDrawBalance(10);
            }

            player.AddPlayedGame();
        }

        public void SlotMachine(Player player)
        {
            string[] symbols = { "Cherry", "Lemon", "Seven", "Bell"};
            Random random = new Random();
            string sym1 = symbols[random.Next(0,4)];
            string sym2 = symbols[random.Next(0,4)];
            string sym3 = symbols[random.Next(0,4)];

            Console.WriteLine($"{sym1}   |   {sym2}   |   {sym3}");

            if(sym1 == sym3 && sym2 == sym3)
            {
                if (sym1 == "Cherry")
                {
                    player.AddBalance(30);
                    Console.WriteLine("You won 30 points!");
                }
                if (sym1 == "Lemon")
                {
                    player.AddBalance(40);
                    Console.WriteLine("You won 40 points!");
                }
                if(sym1 == "Bell")
                {
                    player.AddBalance(60);
                    Console.WriteLine("You won 60 points!");
                }
                if (sym1 == "Seven")
                {
                    player.AddBalance(100);
                    Console.WriteLine("You won 100 points!");
                }
            }
            else if(sym1 == "Seven" && sym2 == "Seven"||
                    sym1 == "Seven" && sym3 == "Seven"||
                    sym2 == "Seven" && sym3 == "Seven")
            {
                player.AddBalance(40);
                Console.WriteLine("You won 40 points!");
            }
            else if(sym1 == sym2 || sym2 == sym3 || sym1 == sym3) 
            {
                player.AddBalance(20);
                Console.WriteLine("You won 20 points!");
            }
            else
            {
                player.WithDrawBalance(20);
                Console.WriteLine("You lose 20 points! :(");
            }

            player.AddPlayedGame();
        }
    }
}
