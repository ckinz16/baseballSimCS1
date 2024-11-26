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
        private List<int> takenPlayerNumbers;
        Random random;

        public Roster(string teamName, bool homeTeam)
        {
            this.teamName = teamName;
            this.homeTeam = homeTeam;
            awayTeam = !homeTeam;
            players = new();
            takenPlayerNumbers = new();
            random = new();
            CreatePlayers();
        }

        public Roster CreatePlayers()
        {
            for (int i = 0; i < 25; i++)
            {
                players.Add(new Player(GetPlayerNumber(), homeTeam));
            }
            return this;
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
            List<Player> starters = players.Take(9).ToList();

            return starters;
        }


    }
}
