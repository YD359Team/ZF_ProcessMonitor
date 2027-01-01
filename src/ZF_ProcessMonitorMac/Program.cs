using AppKit;
using Foundation;
using ZeppelinForms;
using ZeppelinForms.Apple;
using ZeppelinForms.Theming;
using ZF_ProcessMonitor;

NSApplication.Init();
var native = NSApplication.SharedApplication;
var controller = new AppDelegate();
native.Delegate = controller;
native.Run();
GC.KeepAlive(controller);

internal sealed class AppDelegate : NSApplicationDelegate
{
    private App? _app;

    public override void DidFinishLaunching(NSNotification notification)
    {
        _app = new App(ApplePlatform.CreateDesktop())
        {
            MainForm = new MainWindow(),
            StartupTheme = Themes.FluentLight,
        };
        _app.Run();
    }
}
