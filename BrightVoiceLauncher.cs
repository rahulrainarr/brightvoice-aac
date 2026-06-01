using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;

internal static class BrightVoiceLauncher
{
    [STAThread]
    private static void Main()
    {
        string appFolder = AppDomain.CurrentDomain.BaseDirectory;
        string appFile = Path.Combine(appFolder, "index.html");

        if (!File.Exists(appFile))
        {
            MessageBox.Show(
                "BrightVoice AAC could not find index.html. Keep the executable in the extracted BrightVoice AAC folder.",
                "BrightVoice AAC",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = appFile,
                UseShellExecute = true
            });
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                "BrightVoice AAC could not open your browser.\n\n" + exception.Message,
                "BrightVoice AAC",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
