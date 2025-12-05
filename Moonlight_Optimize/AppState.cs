using Moonlight_Optimize.Games;
using Moonlight_Optimize.Pages;
using Moonlight_Optimize.Pages.Plugins;
using Moonlight_Optimize.Pages.Plugins.PluginsExtension;
using Moonlight_Optimize.Pages.Settings;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Moonlight_Optimize
{
    #region ДАННЫЕ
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
        public static string? PluginsButtonTurnContent { get; set; }
        public static Crossair? CrossairInstance { get; set; }
        public static FPS? FPSWindowInstance { get; set; }
        public static Time? TimeWindowInstance { get; set; }
        public static bool CrossairIsActive { get; set; } = false;
        public static bool FPSWindowIsActive { get; set; } = false;
        public static bool TimeWindowIsActive { get; set; } = false;
        public static Button? ActiveButtonPlugin { get; set; } = null;
        public static bool BorderAddIsActive { get; set; } = true;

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
    #endregion

    #region ЦВЕТА
    public class AppColors
    {
        public string MainColor { get; set; } = "#540797";
        public SolidColorBrush MainDarkColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B016E"));
        public SolidColorBrush DarkPurple { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6A1E9E"));
    }

    public static class AppStateColors
    {
        public static string MainColor { get; set; } = "#540797";
        public static SolidColorBrush MainDarkColor { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B016E"));
        public static SolidColorBrush DarkPurple { get; set; } = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6A1E9E"));

        public static AppColors ToSerializable()
        {
            return new AppColors
            {
                MainColor = MainColor,
                MainDarkColor = MainDarkColor,
                DarkPurple = DarkPurple
            };
        }

        public static AppColors ToReset()
        {
            return new AppColors
            {
                MainColor = "#540797",
                MainDarkColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#3B016E")),
                DarkPurple = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#6A1E9E"))
            };
        }

        public static void LoadFrom(AppColors colors)
        {
            if (colors == null) return;

            MainColor = colors.MainColor;
            MainDarkColor = colors.MainDarkColor;
            DarkPurple = colors.DarkPurple;
        }
    }
    #endregion
}
