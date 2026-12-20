using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baseballSimCS1
{
    internal class Roster
    {
        public string teamName;
        public bool homeTeam;
        public bool awayTeam;
        public List<Player> players;
        private readonly List<int> takenPlayerNumbers;
        readonly Random random;

        public Roster(string teamName, bool homeTeam)
        {
            this.teamName = teamName;
            this.homeTeam = homeTeam;
            awayTeam = !homeTeam;
            takenPlayerNumbers = new();
            random = Rng.Random;
            players = CreatePlayers();
        }

        public List<Player> CreatePlayers()
        {
            List<Player> players = new();
            for (int i = 0; i < 25; i++)
            {
                players.Add(new Player(GetPlayerNumber(), homeTeam));
            }
            return players;
        }

        public int GetPlayerNumber()
        {
            int possibleNumber = random.Next(0, 101);
            if (takenPlayerNumbers.Contains(possibleNumber))
            {
                return GetPlayerNumber();
            }
            else
            {
                takenPlayerNumbers.Add(possibleNumber);
                return possibleNumber;
            }
        }

        public List<Player> GetStarters()
        {
            return players.Take(10).ToList();
        }


    }
}
