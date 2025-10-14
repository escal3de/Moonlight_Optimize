using Moonlight_Optimize.Games;
using System;
using System.Collections.Generic;
using System.Text;

namespace Moonlight_Optimize.Optimize
{
    public class ClaimSettings
    {
        private string gameName { get; set; }
        private OptimizeVariable optimzieVariable { get; set; }

        public ClaimSettings(string gameName, OptimizeVariable optimzieVariable)
        {
            this.gameName = gameName;
            this.optimzieVariable = optimzieVariable;
        }

        public void Claim()
        {
            var graphics = new GraphicsChanger();
            string path = string.Empty;

            switch (gameName, optimzieVariable)
            {
                case ("Fortnite", OptimizeVariable.None):
                    path = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\Optimize\Configs\Fortnite\Fortnite.nip";
                    break;

                case ("Fortnite", OptimizeVariable.Speed):
                    path = @"Optimize\Configs\Fortnite\Fortnite (optimize).nip";
                    break;

                case ("Fortnite", OptimizeVariable.Potato):
                    path = @"Optimize\Configs\Fortnite\Fortnite (p).nip";
                    break;
            }

            graphics.ApplyNipProfile(path, gameName);
        }
    }
}
