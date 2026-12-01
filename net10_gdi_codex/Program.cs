namespace GdiTutorial;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        if (args.Contains("--self-test"))
            return SmokeTest.Run();
        Application.Run(new MainForm());
        return 0;
    }
}
