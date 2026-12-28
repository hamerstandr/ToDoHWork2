using System;
using System.Windows;

namespace ToDoHWork2
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            H.UI.Glass.Install();
            base.OnStartup(e);
            
            // Initialize Dashboard Addon Service
            Services.Dashboard.DashboardAddonService.Instance.Initialize();
        }
    }
}
