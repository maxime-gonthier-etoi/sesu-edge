using System;
using System.Windows.Forms;

namespace SesuEdge
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            if (args.Length == 1 && args[0] == "--self-test")
            {
                // Test hors ligne, utilisable sur un poste sans SESU.
                Environment.ExitCode = SelfTest.Run();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length == 1 && args[0] == "--self-test-ui")
            {
                // Contrôle hors ligne de la construction graphique et du logo.
                try
                {
                    using (var form = new MainForm())
                        Environment.ExitCode = form.VerifyDesignerLayout() ? 0 : 1;
                }
                catch (Exception)
                {
                    Environment.ExitCode = 2;
                }
                return;
            }

            Application.Run(new MainForm());
        }
    }
}
