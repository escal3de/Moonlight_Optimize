using System;
using System.Collections.Generic;
using System.Text;

namespace Moonlight_Optimize.Games
{
    public class Game
    {
        private string gameName { get; set; }
        private OptimizeVariable optimizeVariable { get; set; }

        public Game(string nameName, OptimizeVariable optimizeVariable)
        {
            this.gameName = nameName;
            this.optimizeVariable = optimizeVariable;
        }

        public override string ToString()
        {
            return $"Игра: {gameName}";
        }
    }
}
