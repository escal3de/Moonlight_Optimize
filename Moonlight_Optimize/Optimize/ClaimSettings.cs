using Moonlight_Optimize.DialogBoxes;
using Moonlight_Optimize.Games;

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
                    path = @"Optimize\Configs\Fortnite\Fortnite.nip";
                    break;

                case ("Fortnite", OptimizeVariable.Speed):
                    path = @"Optimize\Configs\Fortnite\Fortnite (optimize).nip";
                    break;

                case ("Fortnite", OptimizeVariable.Potato):
                    path = @"Optimize\Configs\Fortnite\Fortnite (p).nip";
                    break;
                default: 
                    new ErrorDialog("На эту игру нет оптимизации.").ShowDialog();
                    return;
            }

            graphics.ApplyNipProfile(path, gameName);
        }
    }
}
