using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CasinoSIM
{
    internal class Player
    {
        public string name;
        public int Balance;
        public int playedGames;
        public int pointsWon;

        public Player()
        {
            name = null;
            Balance = 0;
            playedGames = 0;
            pointsWon = 0;
        }
        public Player(string N)
        {
            name = N;
            Balance = 0;
            playedGames = 0;
            pointsWon = 0;
        }
        public Player(string N,int B, int pG, int pW)
        {
            name = N;
            Balance = B;
            playedGames = pG;
            pointsWon = pW;
        }

        public void AddBalance(int amount)
        {
            if (amount > 0)
            {
                Balance += amount;
            }
            else
            {
                Console.WriteLine("Invalid amount!");
                return;
            }
        }

        public void WithDrawBalance(int amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid amount!");
                return;
            }

            if (Balance >= amount)
            {
                Balance -= amount;
            }
            else
            {
                Console.WriteLine("Not enough balance!");
            }
        }

        public void AddPlayedGame()
        {
           playedGames++;
        }

        public void AddPointsWon(int amount)
        {
            if (amount > 0)
            {
                pointsWon += amount;
            }
            else
            {
                Console.WriteLine("Invalid amount!");
                return;
            }
        }

        public void ShowStats()
        {
            Console.WriteLine($"Name:  {name}");
            Console.WriteLine($"Balance:  {Balance}");
            Console.WriteLine($"Played Games:  {playedGames}");
            Console.WriteLine($"Points Won:  {pointsWon}");
        }
    }
}
