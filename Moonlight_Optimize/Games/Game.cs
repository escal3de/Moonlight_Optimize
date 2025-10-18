using System;
using System.Collections.Generic;
using System.Text;

namespace Moonlight_Optimize.Games
{
    public class Game
    {
        public string GameName { get; }
        public OptimizeVariable OptimizeVariable { get; }

        public Game(string gameName, OptimizeVariable optimizeVariable)
        {
            GameName = gameName ?? string.Empty;
            OptimizeVariable = optimizeVariable;
        }

        public override string ToString()
        {
            return GameName;
        }
    }
}
