using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasinoSIM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            CasinoManager casinoManager = new CasinoManager();

            int choice = 0;
            while(choice != 7)
            {
                Console.WriteLine("=== CASINO MANAGEMENT SYSTEM ===");
                Console.WriteLine("1. Register Player");
                Console.WriteLine("2. Show Players");
                Console.WriteLine("3. Show Player Stats");
                Console.WriteLine("4. Play Game");
                Console.WriteLine("5. Deposit Balance");
                Console.WriteLine("6. Withdraw Balance");
                Console.WriteLine("7. Exit");

                Console.Write("Choose an option: ");
                choice = int.Parse(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        casinoManager.RegisterPlayer();
                        break;
                    case 2:
                        casinoManager.ShowPlayers();
                        break;
                    case 3:
                        Console.Write("Enter player name: ");
                        string name = Console.ReadLine();
                        casinoManager.ShowPlayerStats(name); 
                        break;
                    case 4:
                        Console.Write("Enter player name: ");
                        string playerName = Console.ReadLine();
                        casinoManager.PlayGame(playerName); 
                        break;
                    case 5:
                        Console.Write("Enter player name: ");
                        string depositName = Console.ReadLine();
                        casinoManager.DepositBalance(depositName);
                        break;
                    case 6:
                        Console.Write("Enter player name: ");
                        string withdrawName = Console.ReadLine();
                        casinoManager.WithDrawBalance(withdrawName);
                        break;
                    case 7:
                        Console.WriteLine("Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }
    }
}
