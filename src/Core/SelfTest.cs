using System;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace SesuEdge
{
    // Tests sans réseau et sans données utilisateur. Code retour 0 = OK.
    internal static class SelfTest
    {
        public static int Run()
        {
            try
            {
                if (!Catalog.Allowed("https://download.dad.se.com/update.exe")) return 1;
                if (Catalog.Allowed("http://download.dad.se.com/update.exe")) return 2;
                if (Catalog.Allowed("https://download.dad.se.com.example.org/update.exe")) return 3;
                if (Catalog.Allowed("https://download.dad.se.com@evil.example/update.exe")) return 4;
                if (Catalog.Allowed("https://download.dad.se.com:8443/update.exe")) return 5;

                const string xml = "<UpdateManagerPersistent>" +
                    "<LastCheckForUpdatesStartTimePersistent>2026-01-02T10:00:00Z</LastCheckForUpdatesStartTimePersistent>" +
                    "<LastSuccessfulCheckForUpdatesEndTimePersistent>2026-01-02T10:01:00Z</LastSuccessfulCheckForUpdatesEndTimePersistent>" +
                    "<UpdateHistoriesPersistent>" +
                    "<UpdateHistory Id='visible' IsHidden='false' NumberNotFetchedDuringChecks='0'/>" +
                    "<UpdateHistory Id='hidden' IsHidden='true' NumberNotFetchedDuringChecks='0'/>" +
                    "<UpdateHistory Id='old' IsHidden='false' NumberNotFetchedDuringChecks='1'/>" +
                    "</UpdateHistoriesPersistent></UpdateManagerPersistent>";
                byte[] compressed;
                using (var buffer = new MemoryStream())
                {
                    using (var gzip = new GZipStream(buffer, CompressionMode.Compress, true))
                    {
                        byte[] bytes = Encoding.UTF8.GetBytes(xml);
                        gzip.Write(bytes, 0, bytes.Length);
                    }
                    compressed = buffer.ToArray();
                }
                string stamp;
                var ids = Catalog.Active(compressed, out stamp);
                return ids.Count == 1 && ids.Contains("visible") ? 0 : 6;
            }
            catch { return 99; }
        }
    }
}
