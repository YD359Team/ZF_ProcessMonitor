using ZeppelinForms;
using ZeppelinForms.Linux;
using ZeppelinForms.Theming;
using ZF_ProcessMonitor;

new App(LinuxPlatform.Create())
{
    MainForm = new MainWindow(),
    StartupTheme = Themes.FluentLight,
}.Run();
