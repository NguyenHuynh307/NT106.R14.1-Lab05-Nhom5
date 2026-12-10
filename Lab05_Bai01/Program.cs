namespace Lab05_Bai01;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormTrangChinh());
    }
}
