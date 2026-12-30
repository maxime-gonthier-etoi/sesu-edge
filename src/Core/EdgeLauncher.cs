using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Microsoft.Win32;

namespace SesuEdge
{
    // La navigation est intégralement confiée à Edge. Aucune requête HTTP ne
    // télécharge les installateurs directement depuis cette application.
    internal static class EdgeLauncher
    {
        public static string Find()
        {
            var paths = new List<string>();
            string[] roots = {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles),
                Environment.GetEnvironmentVariable("ProgramFiles(x86)"),
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData)
            };

            foreach (string root in roots)
            {
                if (!String.IsNullOrEmpty(root))
                    paths.Add(Path.Combine(root, @"Microsoft\Edge\Application\msedge.exe"));
            }

            // Détection alternative par l'enregistrement Windows de l'exécutable.
            foreach (RegistryKey hive in new[] { Registry.CurrentUser, Registry.LocalMachine })
            {
                try
                {
                    using (var key = hive.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\msedge.exe"))
                    {
                        if (key != null)
                            paths.Add(Convert.ToString(key.GetValue(null)).Trim('"'));
                    }
                }
                catch (System.Security.SecurityException) { }
                catch (UnauthorizedAccessException) { }
            }

            return paths.FirstOrDefault(File.Exists);
        }

        public static void Open(string exe, string url)
        {
            // Vérification au dernier moment, même pour les lignes déjà validées.
            if (!Catalog.Allowed(url))
                throw new InvalidOperationException("Lien non autorisé.");
            if (!File.Exists(exe))
                throw new FileNotFoundException("Microsoft Edge introuvable.", exe);

            Process.Start(new ProcessStartInfo(exe, "\"" + url + "\"")
            {
                UseShellExecute = false
            });
        }
    }
}
