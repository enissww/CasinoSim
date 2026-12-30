using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CasinoSIM
{
    internal class CasinoManager
    {
        Player[] player = new Player[100];
        int playerCount = 0;

        public CasinoManager()
        {
            player = new Player[100];
            playerCount = 0;
        }

        public void RegisterPlayer()
        {
            if (playerCount >= 100)
            {
                Console.WriteLine("Player limit reached!");
                return;
            }

            Console.Write("Enter player name: ");
            string name = Console.ReadLine();

            Player newPlayer = new Player(name);

            player[playerCount] = newPlayer;
            playerCount++;

            Console.WriteLine("Player registered successfully!");
        }

        public void ShowPlayers()
        {
            if (playerCount == 0)
            {
                Console.WriteLine("No registered players");
                return;
            }

            for (int i = 0; i < playerCount; i++)
            {
                Console.WriteLine($"{i + 1}. {player[i].name}");
            }
        }

        public Player FindPlayer(string name)
        {
            for (int i = 0;i < playerCount; i++)
            {
                if (player[i].name == name)
                {
                    return player[i];
                }
            }
            return null;
        }

        public void ShowPlayerStats(string name)
        {
            Player foundPlayer = FindPlayer(name);
            if (foundPlayer == null)
            {
                Console.WriteLine("Player not found!");
                return;
            }
            foundPlayer.ShowStats();
        }
        public void DepositBalance(string name)
        {
            Player foundPlayer = FindPlayer(name);

            if (foundPlayer == null)
            {
                Console.WriteLine("Player not found!");
                return;
            }

            Console.Write("Enter amount to deposit: ");
            int amount = int.Parse(Console.ReadLine());
            
            foundPlayer.AddBalance(amount);
            Console.WriteLine($"Your current balance is: {foundPlayer.Balance} points.");
            Console.WriteLine("Balance updated successfully!");
        }
        public void WithDrawBalance(string name)
        {
            Player foundPlayer = FindPlayer(name);

            if (foundPlayer == null)
            {
                Console.WriteLine("Player not found!");
                return;
            }

            Console.Write("Enter amount to withdraw: ");
            int amount = int.Parse(Console.ReadLine());

            foundPlayer.WithDrawBalance(amount);
            Console.WriteLine($"Your current balance is: {foundPlayer.Balance} points.");
            Console.WriteLine("Balance updated successfully!");
        }
        public void PlayGame(string name)
        {
            Player foundplayer = FindPlayer(name);

            if (foundplayer == null)
            {
                Console.WriteLine("Player not found!");
                return;
            }

            Game game = new Game();

            Console.WriteLine("Choose a game:");
            Console.WriteLine("1. Dice Game");
            Console.WriteLine("2. Roulette Game");
            Console.WriteLine("3. Slot Machine");

            Console.Write("Your choice: ");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    game.DiceGame(foundplayer);
                    break;
                case 2: 
                    game.RouletteGame(foundplayer);
                    break;
                case 3:
                    game.SlotMachine(foundplayer);
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }
}
