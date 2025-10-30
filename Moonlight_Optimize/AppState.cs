using Moonlight_Optimize.Games;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows;

namespace Moonlight_Optimize
{
    public class AppSettings
    {
        public Game? ChoicedGame { get; set; }
        public OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public double WindowOpacity { get; set; } = 1;
        public int GameID { get; set; }
        public bool SettingsSmartMode { get; set; } = true;
        public bool SettingsFPSMode { get; set; } = true;
        public bool SettingsBestGraphMode { get; set; } = true;
        public bool SettingsShadow { get; set; } = true;
        public bool SettingsGrass { get; set; } = true;
        public bool SettingsPartickles { get; set; } = true;
    }

    public static class AppState
    {
        public static Game? ChoicedGame { get; set; }
        public static OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public static double WindowOpacity { get; set; } = 1;
        public static int GameID { get; set; }
        public static bool SettingsSmartMode { get; set; } = true;
        public static bool SettingsFPSMode { get; set; } = true;
        public static bool SettingsBestGraphMode { get; set; } = true;
        public static bool SettingsShadow { get; set; } = true;
        public static bool SettingsGrass { get; set; } = true;
        public static bool SettingsPartickles { get; set; } = true;

        public static AppSettings ToSerializable()
        {
            return new AppSettings
            {
                ChoicedGame = ChoicedGame,
                OptimizeVariable = OptimizeVariable,
                WindowOpacity = WindowOpacity,
                GameID = GameID,
                SettingsSmartMode = SettingsSmartMode,
                SettingsFPSMode = SettingsFPSMode,
                SettingsBestGraphMode = SettingsBestGraphMode,
                SettingsShadow = SettingsShadow,
                SettingsGrass = SettingsGrass,
                SettingsPartickles = SettingsPartickles
            };
        }

        public static void LoadFrom(AppSettings settings)
        {
            if (settings == null) return;

            ChoicedGame = settings.ChoicedGame;
            OptimizeVariable = settings.OptimizeVariable;
            WindowOpacity = settings.WindowOpacity;
            GameID = settings.GameID;
            SettingsSmartMode = settings.SettingsSmartMode;
            SettingsFPSMode = settings.SettingsFPSMode;
            SettingsBestGraphMode = settings.SettingsBestGraphMode;
            SettingsShadow = settings.SettingsShadow;
            SettingsGrass = settings.SettingsGrass;
            SettingsPartickles = settings.SettingsPartickles;
        }
    }
}
