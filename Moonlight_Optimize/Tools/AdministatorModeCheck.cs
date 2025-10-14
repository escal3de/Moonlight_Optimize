using Moonlight_Optimize.DialogBoxes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Principal;
using System.Text;
using System.Windows;

namespace Moonlight_Optimize.Tools
{
    public static class AdministatorModeCheck
    {
        public static bool IsRunningAsAdministrator()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);

            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }

        public static void RequestAdministratorPrivileges()
        {
            var startInfo = new ProcessStartInfo
            {
                FileName = Process.GetCurrentProcess().MainModule.FileName,
                UseShellExecute = true,
                Verb = "runas"
            };

            try
            {
                Process.Start(startInfo);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                new ErrorDialog("Ограничение доступа. Перезайдите с правами администратора.").ShowDialog();
            }

            Environment.Exit(0);
        }
    }
}
