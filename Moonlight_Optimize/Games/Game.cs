using System;
using System.Collections.Generic;
using System.Text;

namespace Moonlight_Optimize.Games
{
    public class Game
    {
        private string gameName { get; }
        private OptimizeVariable optimizeVariable { get; }

        public Game(string gameName, OptimizeVariable optimizeVariable)
        {
            this.gameName = gameName ?? string.Empty;
            this.optimizeVariable = optimizeVariable;
        }

        public override string ToString()
        {
            return gameName;
        }
    }
}
