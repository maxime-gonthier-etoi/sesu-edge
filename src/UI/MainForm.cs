using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace SesuEdge
{
    // IHM : états successifs INACTIF -> LECTURE -> PRET -> ENVOI -> PRET.
    // Les opérations réseau sont exécutées hors du thread d'affichage.
    public partial class MainForm : Form
    {
        private readonly BackgroundWorker worker = new BackgroundWorker();
        private readonly Timer sendTimer = new Timer();
        private readonly Queue<Entry> pending = new Queue<Entry>();
        private Scan scan;
        private string edge;
        private int sent, total;

        public MainForm()
        {
            InitializeComponent();

            // Le concepteur Visual Studio doit pouvoir ouvrir cette fenêtre
            // sur un poste sans SESU. Ne pas initialiser le moteur en mode édition.
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            worker.DoWork += ReadCatalog;
            worker.RunWorkerCompleted += DisplayCatalog;
            sendTimer.Interval = 900;
            sendTimer.Tick += delegate { SendNext(); };
            SetBusy(false);
        }

        // Les événements sont raccordés dans MainForm.Designer.cs. Leur logique
        // reste ici pour que les modifications graphiques ne touchent pas au moteur.
        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (!DesignMode && LicenseManager.UsageMode != LicenseUsageMode.Designtime)
                StartScan();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            sendTimer.Stop();
        }

        private void Refresh_Click(object sender, EventArgs e) { StartScan(); }
        private void Select_Click(object sender, EventArgs e) { CheckAll(true); }
        private void Clear_Click(object sender, EventArgs e) { CheckAll(false); }
        private void Download_Click(object sender, EventArgs e) { StartSend(); }
        private void Stop_Click(object sender, EventArgs e) { FinishSend(true); }
        private void Quit_Click(object sender, EventArgs e) { Close(); }
        private void Help_Click(object sender, EventArgs e) { ShowHelp(); }
        private void Diagnostic_Click(object sender, EventArgs e) { ShowDiagnostic(); }
        private void Documentation_Click(object sender, EventArgs e) { OpenDocumentation(); }
        private void About_Click(object sender, EventArgs e) { ShowAbout(); }

        private void Grid_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (grid.IsCurrentCellDirty)
                grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void Grid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (!DesignMode) UpdateSummary();
        }

        private void Grid_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var entry = grid.Rows[e.RowIndex].Tag as Entry;
            if (entry == null) return;
            string site = Catalog.Allowed(entry.Url) ? new Uri(entry.Url).IdnHost : "Non autorisé";
            MessageBox.Show(this, entry.Title + "\n\nID : " + entry.Id + "\nType : " +
                entry.Kind + "\nServeur : " + site + "\n" + entry.Reason, "Détails de la mise à jour");
        }

        // Test technique du chargement des ressources et des contrôles WinForms.
        // La fenêtre n'est pas affichée, donc aucune recherche SESU ne démarre.
        internal bool VerifyDesignerLayout()
        {
            PerformLayout();
            return logo.Image != null && Icon != null &&
                MainMenuStrip == menu && menu.Items.Count == 2 &&
                grid.Columns.Count == 5 && columnChecked.Index >= 0 &&
                refresh.Parent == toolbar && download.Parent == actions &&
                !download.Enabled && !worker.IsBusy;
        }

        // ETAT LECTURE : isoler le chargement des DLL SESU dans leur propre domaine.
        private void StartScan()
        {
            if (worker.IsBusy || sendTimer.Enabled) return;
            string installation = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Schneider Electric\SESU");
            grid.Rows.Clear();
            scan = null;
            if (!File.Exists(Path.Combine(installation, "UpdateManager.dll")))
            {
                scan = new Scan();
                scan.Notes.Add("SESU introuvable : " + installation);
                status.Text = "SESU introuvable dans Program Files.";
                SetBusy(false);
                return;
            }
            SetBusy(true);
            summary.Text = "Lecture du catalogue Schneider en cours…";
            status.Text = "Patientez : lecture du dernier contrôle officiel de SESU.";
            worker.RunWorkerAsync(installation);
        }

        private static void ReadCatalog(object sender, DoWorkEventArgs e)
        {
            string path = (string)e.Argument;
            var setup = new AppDomainSetup {
                ApplicationBase = path,
                ConfigurationFile = Path.Combine(path, "SoftwareUpdate.exe.config")
            };
            AppDomain domain = AppDomain.CreateDomain("Catalogue SESU", null, setup);
            try
            {
                var catalog = (Catalog)domain.CreateInstanceFromAndUnwrap(
                    typeof(Catalog).Assembly.Location, typeof(Catalog).FullName);
                e.Result = catalog.Query(path);
            }
            finally
            {
                AppDomain.Unload(domain);
            }
        }

        // ETAT PRET : ne présenter que les identifiants actifs issus du contrôle.
        private void DisplayCatalog(object sender, RunWorkerCompletedEventArgs e)
        {
            if (IsDisposed || Disposing) return;
            if (e.Error != null)
            {
                scan = new Scan();
                scan.Notes.Add(e.Error.ToString());
                summary.Text = "Lecture du catalogue impossible";
                status.Text = "Lecture impossible. Consultez Aide > Diagnostic.";
                SetBusy(false);
                return;
            }
            scan = (Scan)e.Result;
            foreach (Entry entry in scan.Entries.OrderBy(x => x.Product).ThenBy(x => x.Title))
            {
                bool allowed = String.IsNullOrEmpty(entry.Reason);
                bool page = entry.Kind == "WebUpdate";
                string size = page ? "Page web" : entry.Size > 0
                    ? (entry.Size / 1048576.0).ToString("0.0") + " Mio" : entry.Kind;
                // Utiliser les colonnes nommées par le concepteur : leur ordre
                // visuel peut être modifié sans réécrire le traitement des données.
                DataGridViewRow row = grid.Rows[grid.Rows.Add()];
                row.Tag = entry;
                row.Cells[columnChecked.Index].Value = allowed && !page;
                row.Cells[columnTitle.Index].Value = entry.Title;
                row.Cells[columnProduct.Index].Value = entry.Product + " " + entry.Version;
                row.Cells[columnSize.Index].Value = size;
                row.Cells[columnState.Index].Value = allowed
                    ? (page ? "Lien à ouvrir" : "Prêt pour Edge") : entry.Reason;
                if (!allowed)
                {
                    row.Cells[columnChecked.Index].ReadOnly = true;
                    row.DefaultCellStyle.ForeColor = Color.Gray;
                }
            }
            status.Text = "Dernier contrôle SESU : " + scan.Stamp + "  •  " + scan.Products +
                " produit(s)  •  " + scan.Errors + " erreur(s)";
            if (scan.Found < scan.Active) status.Text += "  •  catalogue partiel : voir Diagnostic";
            if (scan.Active == 0) status.Text = "Aucune mise à jour active dans le dernier contrôle SESU.";
            SetBusy(false);
        }

        private void SetBusy(bool busy)
        {
            refresh.Enabled = menuRefresh.Enabled = !busy;
            select.Enabled = clear.Enabled = !busy;
            grid.Enabled = !busy;
            menuDiagnostic.Enabled = !busy && scan != null;
            UpdateSummary();
        }

        private void UpdateSummary()
        {
            if (scan == null)
            {
                download.Enabled = menuDownload.Enabled = false;
                return;
            }
            int checkedCount = 0;
            foreach (DataGridViewRow row in grid.Rows)
                if (Convert.ToBoolean(row.Cells[columnChecked.Index].Value) && !row.Cells[columnChecked.Index].ReadOnly) checkedCount++;
            summary.Text = scan.Found + " / " + scan.Active + " mise(s) à jour active(s) retrouvée(s)  •  " +
                checkedCount + " sélectionnée(s)";
            download.Enabled = menuDownload.Enabled = refresh.Enabled && checkedCount > 0;
        }

        private void CheckAll(bool value)
        {
            foreach (DataGridViewRow row in grid.Rows)
                if (!row.Cells[columnChecked.Index].ReadOnly) row.Cells[columnChecked.Index].Value = value;
            UpdateSummary();
        }

        // ETAT ENVOI : la temporisation évite d'ouvrir simultanément tous les liens.
        // Le statut ne dit jamais qu'un fichier est téléchargé : Edge seul le sait.
        private void StartSend()
        {
            if (worker.IsBusy || sendTimer.Enabled) return;
            grid.EndEdit();
            pending.Clear();
            foreach (DataGridViewRow row in grid.Rows)
            {
                var entry = row.Tag as Entry;
                if (entry != null && Convert.ToBoolean(row.Cells[columnChecked.Index].Value) &&
                    String.IsNullOrEmpty(entry.Reason) && Catalog.Allowed(entry.Url))
                    pending.Enqueue(entry);
            }
            if (pending.Count == 0) return;
            edge = EdgeLauncher.Find();
            if (edge == null)
            {
                using (var dialog = new OpenFileDialog {
                    Title = "Sélectionner Microsoft Edge", Filter = "Microsoft Edge|msedge.exe"
                })
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK) return;
                    edge = dialog.FileName;
                }
            }
            if (MessageBox.Show(this, "Transmettre " + pending.Count + " lien(s) à Microsoft Edge ?\n" +
                "Aucun fichier ne sera installé automatiquement.", "Confirmer", MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question) != DialogResult.OK)
            {
                pending.Clear();
                return;
            }
            total = pending.Count;
            sent = 0;
            SetBusy(true);
            stop.Enabled = true;
            sendTimer.Start();
            SendNext();
        }

        private void SendNext()
        {
            if (pending.Count == 0)
            {
                FinishSend(false);
                return;
            }
            Entry entry = pending.Dequeue();
            try
            {
                EdgeLauncher.Open(edge, entry.Url);
                sent++;
                status.Text = "Lien transmis : " + sent + " / " + total + "  •  " + entry.Title;
            }
            catch (Exception ex)
            {
                FinishSend(true);
                MessageBox.Show(this, ex.Message, "Erreur Edge");
            }
        }

        private void FinishSend(bool cancelled)
        {
            sendTimer.Stop();
            pending.Clear();
            stop.Enabled = false;
            SetBusy(false);
            status.Text = (cancelled ? "Envoi arrêté : " : "Envoi terminé : ") + sent + " / " + total +
                " liens transmis. Vérifiez les téléchargements dans Edge (Ctrl+J).";
        }

        private void ShowDiagnostic()
        {
            if (scan == null) return;
            string report = "Dernier contrôle : " + scan.Stamp + "\r\nID actifs : " + scan.Active +
                "\r\nRetrouvés : " + scan.Found + "\r\nProduits : " + scan.Products + "\r\nErreurs : " +
                scan.Errors + "\r\n\r\n" + String.Join("\r\n", scan.Notes);
            using (var dialog = new Form { Text = "Diagnostic SESU Edge", Size = new Size(760, 500),
                StartPosition = FormStartPosition.CenterParent })
            {
                var text = new TextBox { Multiline = true, ReadOnly = true, Dock = DockStyle.Fill,
                    ScrollBars = ScrollBars.Both, WordWrap = false, Text = report };
                var copy = new Button { Text = "Copier le diagnostic", Dock = DockStyle.Bottom, Height = 38 };
                copy.Click += delegate { Clipboard.SetText(report); };
                dialog.Controls.Add(text);
                dialog.Controls.Add(copy);
                dialog.ShowDialog(this);
            }
        }

        private void ShowHelp()
        {
            MessageBox.Show(this,
                "1. Ouvrir Schneider Electric Software Update (SESU).\n" +
                "2. Rechercher les mises à jour, puis attendre la fin du contrôle.\n" +
                "3. Dans SESU Edge, actualiser la liste (F5).\n" +
                "4. Cocher les fichiers voulus et les transmettre à Edge.\n" +
                "5. Vérifier Ctrl+J dans Edge et installer manuellement.\n\n" +
                "Après installation, refaire une recherche officielle. Les mises à jour masquées restent exclues.",
                "Mode d'emploi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void OpenDocumentation()
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://github.com/maxime-gonthier-etoi/sesu-edge")
                    { UseShellExecute = true });
            }
            catch (Exception ex) { MessageBox.Show(this, ex.Message, "Documentation"); }
        }

        private void ShowAbout()
        {
            MessageBox.Show(this,
                "SESU Edge " + Application.ProductVersion + "\nProjet maintenu par Maxime Gonthier – ETOI\n\nAssistant indépendant pour Schneider Electric Software Update.\n\n" +
                "Windows 7 SP1 x86 · SESU 3.0.12 · .NET Framework 4.8\n" +
                "Fonctionne en parallèle de SESU, sans remplacer le logiciel officiel.\n" +
                "Gratuit pour usage personnel et professionnel. Revente interdite.\nAucune installation automatique. Projet indépendant de Schneider Electric.",
                "À propos de SESU Edge", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
