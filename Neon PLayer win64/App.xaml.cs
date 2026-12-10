using System.Windows;

namespace NeonPlayer;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        LibVLCSharp.Shared.Core.Initialize();
    }
}
