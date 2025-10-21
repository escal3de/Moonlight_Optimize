using Moonlight_Optimize.Games;
using System;
using System.Collections.Generic;
using System.Text;

namespace Moonlight_Optimize
{
    public static class AppState
    {
        public static Game? ChoicedGame { get; set; }
        public static OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public static double WindowOpacity { get; set; } = 1;
        public static int GameID { get; set; }
    }
}
