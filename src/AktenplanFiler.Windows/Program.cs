using System.Windows.Forms;

namespace AktenplanFiler.Windows;

internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Length == 1 && args[0] == "--version")
        {
            MessageBox.Show("Aktenplan-Filer 0.1.0 (Projektgerüst)", "Ablegen");
            return 0;
        }

        ApplicationConfiguration.Initialize();
        MessageBox.Show(
            "Das Projektgerüst ist eingerichtet.\nDie Ablagefunktion wird noch implementiert.",
            "Ablegen");
        return 0;
    }
}
