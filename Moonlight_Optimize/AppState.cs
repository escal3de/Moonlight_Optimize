using Moonlight_Optimize.Games;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Pages.Settings;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Moonlight_Optimize
{
    public class AppSettings
    {
        public Game? ChoicedGame { get; set; }
        public OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public double WindowOpacity { get; set; } = 1;
        public int GameID { get; set; }
        public bool SettingsSmartMode { get; set; } = false;
        public bool SettingsFPSMode { get; set; } = false;
        public bool SettingsBestGraphMode { get; set; } = false;
        public bool SettingsShadow { get; set; } = false;
        public bool SettingsGrass { get; set; } = false;
        public bool SettingsPartickles { get; set; } = false;
        public string SettingsVideoCard { get; set; } = "NVIDIA";
        public OptimizeLevel OptimizeLevel { get; set; } = OptimizeLevel.Low;
        public SettingsResetVariable ResetVariable { get; set; } = SettingsResetVariable.Config;
        public string SettingsActivePage { get; set; } = "SettingsPage";
        public bool SettingsAnimationMode { get; set; } = false;
        public bool SettingsSoundMode { get; set; } = false;
    }

    public static class AppState
    {
        public static Game? ChoicedGame { get; set; }
        public static OptimizeVariable OptimizeVariable { get; set; } = OptimizeVariable.None;
        public static double WindowOpacity { get; set; } = 1;
        public static int GameID { get; set; }
        public static bool SettingsSmartMode { get; set; } = false;
        public static bool SettingsFPSMode { get; set; } = false;
        public static bool SettingsBestGraphMode { get; set; } = false;
        public static bool SettingsShadow { get; set; } = false;
        public static bool SettingsGrass { get; set; } = false;
        public static bool SettingsPartickles { get; set; } = false;
        public static string SettingsVideoCard { get; set; } = "NVIDIA";
        public static OptimizeLevel OptimizeLevel { get; set; } = OptimizeLevel.Low;
        public static SettingsResetVariable ResetVariable { get; set; } = SettingsResetVariable.Config;
        public static string SettingsActivePage { get; set; } = "SettingsPage";
        public static bool SettingsAnimationMode { get; set; } = false;
        public static bool SettingsSoundMode { get; set; } = false;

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
                SettingsPartickles = SettingsPartickles,
                SettingsVideoCard = SettingsVideoCard,
                OptimizeLevel = OptimizeLevel,
                ResetVariable = ResetVariable,
                SettingsActivePage = SettingsActivePage,
                SettingsAnimationMode = SettingsAnimationMode,
                SettingsSoundMode = SettingsSoundMode,
            };
        }

        public static AppSettings ToReset()
        {
            return new AppSettings
            {
                ChoicedGame = null,
                OptimizeVariable = OptimizeVariable.None,
                WindowOpacity = 1,
                GameID = 0,
                SettingsSmartMode = false,
                SettingsFPSMode = false,
                SettingsBestGraphMode = false,
                SettingsShadow = false,
                SettingsGrass = false,
                SettingsPartickles = false,
                SettingsVideoCard = "NVIDIA",
                OptimizeLevel = OptimizeLevel.Low,
                ResetVariable = SettingsResetVariable.Config,
                SettingsActivePage = SettingsActivePage,
                SettingsAnimationMode = SettingsAnimationMode,
                SettingsSoundMode = SettingsSoundMode,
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
            SettingsVideoCard = settings.SettingsVideoCard;
            OptimizeLevel = settings.OptimizeLevel;
            ResetVariable = settings.ResetVariable;
            SettingsActivePage = settings.SettingsActivePage;
            SettingsAnimationMode = settings.SettingsAnimationMode;
            SettingsSoundMode = settings.SettingsSoundMode;
        }
    }
}
