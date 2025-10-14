using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.IO;
using Moonlight_Optimize.DialogBoxes;

namespace Moonlight_Optimize.Optimize
{
    public class Graphics
    {
        private const string GraphicsComponent = @"C:\Users\Stase\source\repos\Moonlight_Optimize\Moonlight_Optimize\bin\Debug\net10.0-windows\Optimize\Component\graphicscomponent.exe";

        public void ApplyNipProfile(string nipFilePath, string GameName)
        {
            try
            {
                if (!File.Exists(nipFilePath))
                {
                    new ErrorDialog("Ошибка: Конфиги не найдены или удалены, переустановите версию.").ShowDialog();
                    return;
                }

                if (!File.Exists(GraphicsComponent))
                {
                    new ErrorDialog("Ошибка: отсутствует графический компонент, переустановите версию.").ShowDialog();
                    return;
                }

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = GraphicsComponent,
                    Arguments = $"-importProfile \"{nipFilePath}\" -profileName \"{GameName}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        new InfoDialog("Настройки игры успешно применены!").ShowDialog();
                    }

                    else
                    {
                        new ErrorDialog("Ошибка: Не удалось применить конфиг.").ShowDialog();
                    }
                }
            }

            catch (Exception ex)
            {
                new ErrorDialog("Критическая ошибка: {ex.Message}").ShowDialog();
            }
        }
    }
}
