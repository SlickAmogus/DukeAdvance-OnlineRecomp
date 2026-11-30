using System;
using System.Windows.Forms;

namespace DukeAdvanceLauncher
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Updater.CleanUp();
            GameFiles.AdoptLooseFiles();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LauncherForm());
        }
    }
}
