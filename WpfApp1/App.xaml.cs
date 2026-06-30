using System.Configuration;
using System.Data;
using System.Windows;
using System;
using System.Diagnostics;
using System.Linq;
using System.Security.Principal;

namespace WpfApp1
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {                                                                                   
          
            bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent())
                .IsInRole(WindowsBuiltInRole.Administrator);

            if (isAdmin)
            {
              
                base.OnStartup(e);
                return;
            }

          
            try
            {
                string currentExe = Environment.ProcessPath;

                ProcessStartInfo startInfo = new ProcessStartInfo()
                {
                    FileName = currentExe,
                    UseShellExecute = true,
                    Verb = "runas"
                };

                Process.Start(startInfo);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося запустити від імені адміністратора: " + ex.Message);
            }

            Shutdown();
        }
    }
}