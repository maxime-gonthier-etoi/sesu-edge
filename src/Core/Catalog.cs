using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Xml;

namespace SesuEdge
{
    // Adaptateur en lecture seule du catalogue SESU.
    // Les références Schneider sont résolues dans l'AppDomain dédié depuis le
    // dossier d'installation. Le gestionnaire de mises à jour n'est pas lancé.
    public class Catalog : MarshalByRefObject
    {
        private const string SesuNamespace = "SchneiderElectric.SesuBrick.DAD.";
        private const int CacheLimit = 16 * 1024 * 1024;

        // Le domaine est détruit explicitement à la fin de chaque recherche.
        public override object InitializeLifetimeService()
        {
            return null;
        }

        // ETAPE 1 : photographie de l'état du dernier contrôle officiel.
        // On utilise FileShare pour ne pas bloquer l'application SESU.
        private static string DataPath()
        {
            return Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                @"Schneider Electric\Software Update\UpdateManagerData");
        }

        private static byte[] GetBytes(string path)
        {
            using (var file = new FileStream(path, FileMode.Open, FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete))
            using (var buffer = new MemoryStream())
            {
                if (file.Length > CacheLimit)
                    throw new InvalidDataException("Cache trop volumineux.");

                file.CopyTo(buffer);
                return buffer.ToArray();
            }
        }

        // Condition de validation : un contrôle réussi doit avoir eu lieu,
        // et aucun contrôle plus récent ne doit être en attente.
        // Aucune donnée masquée ou absente du dernier contrôle n'est retenue.
        internal static HashSet<string> Active(byte[] snapshot, out string stamp)
        {
            var ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var document = new XmlDocument();
            document.XmlResolver = null;

            // Interdire les DTD et les résolutions externes lors de la lecture XML.
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null,
                MaxCharactersInDocument = CacheLimit
            };
            using (var buffer = new MemoryStream(snapshot))
            using (var gzip = new GZipStream(buffer, CompressionMode.Decompress))
            using (var reader = XmlReader.Create(gzip, settings))
            {
                document.Load(reader);
            }

            XmlNode end = document.SelectSingleNode(
                "/UpdateManagerPersistent/LastSuccessfulCheckForUpdatesEndTimePersistent");
            XmlNode start = document.SelectSingleNode(
                "/UpdateManagerPersistent/LastCheckForUpdatesStartTimePersistent");
            DateTimeOffset endDate, startDate;

            if (end == null || !DateTimeOffset.TryParse(end.InnerText, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out endDate) || endDate.Year < 2000)
            {
                throw new InvalidDataException(
                    "Aucune recherche SESU réussie dans le cache. Lancez une recherche dans SESU.");
            }

            if (start != null && DateTimeOffset.TryParse(start.InnerText, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out startDate) && startDate > endDate)
            {
                throw new InvalidDataException(
                    "La dernière recherche SESU n'est pas terminée ou a échoué. Relancez-la dans SESU.");
            }

            stamp = endDate.ToLocalTime().ToString("dd/MM/yyyy HH:mm:ss");
            XmlNode histories = document.SelectSingleNode("/UpdateManagerPersistent/UpdateHistoriesPersistent");
            if (histories == null)
                throw new InvalidDataException("Format de cache SESU non reconnu.");

            foreach (XmlElement history in histories.SelectNodes("UpdateHistory"))
            {
                string id = history.GetAttribute("Id");
                bool visible = history.GetAttribute("IsHidden") == "false";
                bool current = history.GetAttribute("NumberNotFetchedDuringChecks") == "0";

                if (id.Length > 0 && visible && current)
                    ids.Add(id);
            }

            return ids;
        }

        // INTERVERROUILLAGE : seuls les liens initiaux HTTPS vers les hôtes
        // Schneider prévus sont transmis au navigateur. Pas de sous-domaines
        // arbitraires, d'identifiants dans l'URL ni de port personnalisé.
        public static bool Allowed(string url)
        {
            Uri uri;
            if (!Uri.TryCreate(url, UriKind.Absolute, out uri) ||
                uri.Scheme != "https" || uri.Port != 443 || uri.UserInfo.Length != 0 ||
                url.IndexOf('"') >= 0 || url.Any(char.IsControl))
            {
                return false;
            }

            switch (uri.IdnHost.ToLowerInvariant())
            {
                case "download.dad.se.com":
                case "www.seupdate.schneider-electric.com":
                case "sw.dad.se.com":
                case "www.se.com":
                case "se.com":
                case "www.schneider-electric.com":
                case "download.schneider-electric.com":
                    return true;
                default:
                    return false;
            }
        }

        // Lecture d'une propriété déclarée par le contrat de SESU.
        // Une signature inconnue est une incompatibilité, jamais un prétexte
        // pour désactiver les vérifications faites par SESU.
        private static object Property(Type type, object instance, string name)
        {
            var property = type.GetProperty(name, BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.Instance | BindingFlags.Static);
            if (property == null)
                throw new MissingMemberException(type.FullName, name);

            return property.GetValue(instance, null);
        }

        private static string AsText(object value)
        {
            return Convert.ToString(value, CultureInfo.InvariantCulture) ?? "";
        }

        private static string ErrorText(Exception error)
        {
            while (error is TargetInvocationException && error.InnerException != null)
                error = error.InnerException;

            return error.GetType().Name + ": " + error.Message;
        }

        // ETAPE 2 : lire la liste des produits déjà enregistrés dans SESU.
        // Le nom de la méthode interne est obfusqué, mais la signature est
        // identifiable dans la version 3.0.12. Exiger une correspondance unique.
        private static IEnumerable ReadProducts(Assembly manager)
        {
            Type reader = manager.GetType("SchneiderElectric.SoftwareUpdate.ConfigFilesReader", true);
            var methods = reader.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                .Where(method =>
                    method.GetParameters().Length == 0 &&
                    method.ReturnType.IsGenericType &&
                    method.ReturnType.GetGenericTypeDefinition() == typeof(List<>) &&
                    method.ReturnType.GetGenericArguments()[0].FullName ==
                        "SchneiderElectric.SoftwareUpdate.ProductDescription")
                .ToArray();

            if (methods.Length != 1)
                throw new InvalidOperationException("Lecteur de produits incompatible avec cette version de SESU.");

            return (IEnumerable)methods[0].Invoke(null, null);
        }

        // ETAPE 3 : interroger le catalogue de production avec le moteur SESU.
        // ETAPE 4 : croiser les résultats avec les identifiants de la photographie.
        public Scan Query(string installation)
        {
            var result = new Scan();
            string path = DataPath();
            byte[] snapshot = GetBytes(path);
            string stamp;
            HashSet<string> activeIds = Active(snapshot, out stamp);
            result.Active = activeIds.Count;
            result.Stamp = stamp;

            if (activeIds.Count == 0)
                return result;

            // Les DLL ne sont ni copiées, ni modifiées, ni redistribuées.
            Assembly manager = Assembly.LoadFrom(Path.Combine(installation, "UpdateManager.dll"));
            Assembly library = Assembly.LoadFrom(Path.Combine(installation, "SesuBrick.DAD.dll"));
            IEnumerable products = ReadProducts(manager);

            Type connect = library.GetType(SesuNamespace + "SesuConnect", true);
            Type server = library.GetType(SesuNamespace + "NotificationServer", true);
            Type notification = library.GetType(SesuNamespace + "ISesuNotification", true);
            Type update = library.GetType(SesuNamespace + "ISesuUpdate", true);

            MethodInfo fetch = connect.GetMethod("GetUpdates",
                new Type[] { typeof(Guid), typeof(string), server, typeof(CultureInfo) });
            if (fetch == null)
                throw new MissingMethodException("SesuConnect.GetUpdates");

            object production = Enum.Parse(server, "Production");
            string endpoint = AsText(connect.GetMethod("GetServerUrl", new Type[] { server })
                .Invoke(null, new object[] { production }));

            // Ne pas effectuer de recherche sur un serveur différent de celui attendu.
            if (!Allowed(endpoint) || new Uri(endpoint).IdnHost != "sw.dad.se.com")
                throw new InvalidOperationException("Serveur de catalogue inattendu.");

            object client = Activator.CreateInstance(connect);
            var found = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var queried = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            try
            {
                foreach (object product in products)
                {
                    Type productType = product.GetType();
                    string name = AsText(Property(productType, product, "DisplayName"));
                    string version = AsText(Property(productType, product, "Version"));
                    Guid code = (Guid)Property(productType, product, "Code");
                    bool missing = (bool)Property(productType, product, "VersionNotFoundInRegistry");

                    // Ne rechercher que les produits valides et dédupliquer code/version.
                    if (code == Guid.Empty || String.IsNullOrWhiteSpace(version) || missing)
                        continue;
                    if (!queried.Add(code.ToString() + "|" + version))
                        continue;

                    result.Products++;
                    try
                    {
                        var updates = (IEnumerable)fetch.Invoke(client,
                            new object[] { code, version, production, CultureInfo.GetCultureInfo("fr-FR") });
                        int count = 0;

                        foreach (object item in updates)
                        {
                            string id = AsText(Property(notification, item, "Id"));
                            if (!activeIds.Contains(id) || found.Contains(id))
                                continue;

                            Entry entry = ReadEntry(item, notification, update, id, name, version);
                            result.Entries.Add(entry);
                            found.Add(id);
                            count++;
                        }

                        result.Notes.Add(name + " " + version + " : " + count +
                            " mise(s) à jour du dernier contrôle retrouvée(s).");
                    }
                    catch (Exception error)
                    {
                        // Une erreur sur un produit ne bloque pas tous les autres.
                        // La liste partielle reste explicitement signalée dans l'IHM.
                        result.Errors++;
                        result.Notes.Add(name + " " + version + " : " + ErrorText(error));
                    }
                }
            }
            finally
            {
                var disposable = client as IDisposable;
                if (disposable != null)
                    disposable.Dispose();
            }

            result.Found = found.Count;
            foreach (string id in activeIds.Where(id => !found.Contains(id)))
                result.Notes.Add("ID actif non retrouvé : " + id);

            // Si SESU a modifié le cache entre-temps, la sélection n'est plus fiable.
            if (!snapshot.SequenceEqual(GetBytes(path)))
                throw new InvalidOperationException(
                    "Le cache SESU a changé pendant la lecture. Cliquez de nouveau sur Actualiser.");

            return result;
        }

        // Restitution du contrat SESU vers le modèle indépendant de l'IHM.
        // Les types complexes restent visibles mais ne peuvent pas être cochés.
        private static Entry ReadEntry(object item, Type notification, Type update,
            string id, string name, string version)
        {
            var entry = new Entry
            {
                Id = id,
                Title = AsText(Property(notification, item, "Title")),
                Product = name,
                Version = version,
                Kind = AsText(Property(update, item, "UpdateType")),
                Size = (long)Property(update, item, "DownloadSize"),
                Url = AsText(Property(update, item, "DownloadUri"))
            };

            if (entry.Kind == "WebUpdate" && !Allowed(entry.Url))
                entry.Url = AsText(Property(notification, item, "AdditionalInfoUri"));

            if (entry.Kind != "SingleFile" && entry.Kind != "WebUpdate")
                entry.Reason = "Type non pris en charge : " + entry.Kind;
            else if (!Allowed(entry.Url))
                entry.Reason = "Lien absent ou domaine non autorisé";

            return entry;
        }
    }
}
