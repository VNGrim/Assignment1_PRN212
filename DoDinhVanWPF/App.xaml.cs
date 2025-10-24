using System.Configuration;
using System.Data;
using System.Windows;
using DoDinhVanWPF.Infrastructure;

namespace DoDinhVanWPF;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        AppServices.Initialize();
        base.OnStartup(e);
    }
}

