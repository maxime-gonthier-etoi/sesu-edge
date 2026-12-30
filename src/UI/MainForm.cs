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
    public sealed class MainForm : Form
    {
        private static readonly Color Ink = Color.FromArgb(25, 45, 59);
        private static readonly Color Accent = Color.FromArgb(180, 34, 39);
        private static readonly Color Muted = Color.FromArgb(77, 97, 109);
        private readonly DataGridView grid = new DataGridView();
        private readonly Button refresh = new Button();
        private readonly Button select = new Button();
        private readonly Button clear = new Button();
        private readonly Button download = new Button();
        private readonly Button stop = new Button();
        private readonly Label status = new Label();
        private readonly Label summary = new Label();
        private readonly BackgroundWorker worker = new BackgroundWorker();
        private readonly Timer sendTimer = new Timer();
        private readonly Queue<Entry> pending = new Queue<Entry>();
        private ToolStripMenuItem menuRefresh, menuDownload, menuDiagnostic;
        private Scan scan;
        private string edge;
        private int sent, total;

        public MainForm()
        {
            Text = "SESU Edge – Assistant de téléchargement";
            Size = new Size(1080, 670);
            MinimumSize = new Size(820, 510);
            StartPosition = FormStartPosition.CenterScreen;
            Font = new Font("Segoe UI", 10);
            BackColor = Color.FromArgb(244, 247, 249);
            ForeColor = Ink;
            AutoScaleMode = AutoScaleMode.Dpi;

            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); }
            catch { }

            BuildInterface();
            worker.DoWork += ReadCatalog;
            worker.RunWorkerCompleted += DisplayCatalog;
            sendTimer.Interval = 900;
            sendTimer.Tick += delegate { SendNext(); };
            Shown += delegate { StartScan(); };
            FormClosing += delegate { sendTimer.Stop(); };
        }

        // Construction de l'IHM. Pas de traitement métier dans les contrôles.
        private void BuildInterface()
        {
            var menu = new MenuStrip { BackColor = Color.White, Padding = new Padding(12, 4, 0, 4) };
            var file = new ToolStripMenuItem("&Fichier");
            menuRefresh = new ToolStripMenuItem("&Actualiser", null, delegate { StartScan(); });
            menuRefresh.ShortcutKeys = Keys.F5;
            menuDownload = new ToolStripMenuItem("&Télécharger la sélection", null, delegate { StartSend(); });
            file.DropDownItems.AddRange(new ToolStripItem[] {
                menuRefresh, menuDownload, new ToolStripSeparator(),
                new ToolStripMenuItem("&Quitter", null, delegate { Close(); })
            });
            var help = new ToolStripMenuItem("&Aide");
            menuDiagnostic = new ToolStripMenuItem("&Diagnostic", null, delegate { ShowDiagnostic(); });
            help.DropDownItems.AddRange(new ToolStripItem[] {
                new ToolStripMenuItem("&Mode d'emploi", null, delegate { ShowHelp(); }),
                menuDiagnostic,
                new ToolStripMenuItem("Documentation GitHub", null, delegate { OpenDocumentation(); }), new ToolStripSeparator(),
                new ToolStripMenuItem("À &propos", null, delegate { ShowAbout(); })
            });
            menu.Items.Add(file);
            menu.Items.Add(help);
            MainMenuStrip = menu;

            var layout = new TableLayoutPanel {
                Dock = DockStyle.Fill, Padding = new Padding(20, 10, 20, 16),
                ColumnCount = 1, RowCount = 6
            };
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 91));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            Controls.Add(layout);
            Controls.Add(menu);

            var header = new Panel { Dock = DockStyle.Fill };
            var title = new Label {
                Text = "SESU Edge", Font = new Font("Segoe UI", 26, FontStyle.Bold),
                ForeColor = Ink, AutoSize = true, Location = new Point(0, 4)
            };
            var subtitle = new Label {
                Text = "Téléchargements des mises à jour Schneider via Microsoft Edge",
                ForeColor = Muted, AutoSize = true, Location = new Point(3, 53)
            };
            header.Controls.Add(title);
            header.Controls.Add(subtitle);
            // Logo embarqué : facultatif, ne requiert aucun fichier à côté de l'EXE.
            var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("SesuEdge.Brand.png");
            if (stream != null)
            {
                using (stream)
                using (var original = Image.FromStream(stream))
                {
                    var logo = new PictureBox {
                        Image = new Bitmap(original), SizeMode = PictureBoxSizeMode.Zoom,
                        Size = new Size(185, 78), Anchor = AnchorStyles.Right | AnchorStyles.Top,
                        Location = new Point(Math.Max(0, header.Width - 185), 0)
                    };
                    header.Controls.Add(logo);
                    header.Resize += delegate { logo.Left = Math.Max(0, header.Width - logo.Width); };
                }
            }
            layout.Controls.Add(header, 0, 0);

            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            AddButton(toolbar, refresh, "Actualiser  (F5)", 148, delegate { StartScan(); });
            AddButton(toolbar, select, "Tout cocher", 125, delegate { CheckAll(true); });
            AddButton(toolbar, clear, "Tout décocher", 142, delegate { CheckAll(false); });
            layout.Controls.Add(toolbar, 0, 1);

            ConfigureGrid();
            layout.Controls.Add(grid, 0, 2);
            summary.Dock = DockStyle.Fill;
            summary.TextAlign = ContentAlignment.MiddleLeft;
            summary.ForeColor = Ink;
            summary.Text = "En attente de lecture";
            layout.Controls.Add(summary, 0, 3);

            var actions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            actions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            download.Text = "Télécharger les fichiers cochés dans Edge";
            download.BackColor = Accent;
            download.ForeColor = Color.White;
            download.FlatStyle = FlatStyle.Flat;
            download.FlatAppearance.BorderSize = 0;
            download.Font = new Font("Segoe UI Semibold", 11);
            download.Dock = DockStyle.Fill;
            download.Click += delegate { StartSend(); };
            stop.Text = "Arrêter l'envoi";
            stop.Dock = DockStyle.Fill;
            stop.Enabled = false;
            stop.Click += delegate { FinishSend(true); };
            actions.Controls.Add(download, 0, 0);
            actions.Controls.Add(stop, 1, 0);
            layout.Controls.Add(actions, 0, 4);

            status.Dock = DockStyle.Fill;
            status.AutoEllipsis = true;
            status.ForeColor = Muted;
            status.TextAlign = ContentAlignment.MiddleLeft;
            layout.Controls.Add(status, 0, 5);
            SetBusy(false);
        }

        private void ConfigureGrid()
        {
            grid.Dock = DockStyle.Fill;
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.FixedSingle;
            grid.GridColor = Color.FromArgb(222, 229, 233);
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.RowHeadersVisible = false;
            grid.AutoGenerateColumns = false;
            grid.MultiSelect = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeight = 36;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(225, 234, 237);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Ink;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 10);
            grid.DefaultCellStyle.ForeColor = Ink;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(238, 225, 225);
            grid.DefaultCellStyle.SelectionForeColor = Ink;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 250);
            grid.RowTemplate.Height = 30;
            grid.Columns.Add(new DataGridViewCheckBoxColumn { HeaderText = "", Width = 42 });
            grid.Columns.Add(new DataGridViewTextBoxColumn {
                HeaderText = "Mise à jour", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill, ReadOnly = true
            });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Produit", Width = 190, ReadOnly = true });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Taille / type", Width = 118, ReadOnly = true });
            grid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "État", Width = 160, ReadOnly = true });
            grid.CurrentCellDirtyStateChanged += delegate {
                if (grid.IsCurrentCellDirty) grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            grid.CellValueChanged += delegate { UpdateSummary(); };
            grid.CellDoubleClick += delegate(object sender, DataGridViewCellEventArgs e) {
                if (e.RowIndex < 0) return;
                var entry = grid.Rows[e.RowIndex].Tag as Entry;
                if (entry == null) return;
                string site = Catalog.Allowed(entry.Url) ? new Uri(entry.Url).IdnHost : "Non autorisé";
                MessageBox.Show(this, entry.Title + "\n\nID : " + entry.Id + "\nType : " +
                    entry.Kind + "\nServeur : " + site + "\n" + entry.Reason, "Détails de la mise à jour");
            };
        }

        private static void AddButton(FlowLayoutPanel panel, Button button, string text, int width, EventHandler handler)
        {
            button.Text = text;
            button.Width = width;
            button.Height = 32;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Color.FromArgb(190, 204, 211);
            button.BackColor = Color.White;
            button.Click += handler;
            panel.Controls.Add(button);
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
                int index = grid.Rows.Add(allowed && !page, entry.Title, entry.Product + " " + entry.Version,
                    size, allowed ? (page ? "Lien à ouvrir" : "Prêt pour Edge") : entry.Reason);
                DataGridViewRow row = grid.Rows[index];
                row.Tag = entry;
                if (!allowed)
                {
                    row.Cells[0].ReadOnly = true;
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
                if (Convert.ToBoolean(row.Cells[0].Value) && !row.Cells[0].ReadOnly) checkedCount++;
            summary.Text = scan.Found + " / " + scan.Active + " mise(s) à jour active(s) retrouvée(s)  •  " +
                checkedCount + " sélectionnée(s)";
            download.Enabled = menuDownload.Enabled = refresh.Enabled && checkedCount > 0;
        }

        private void CheckAll(bool value)
        {
            foreach (DataGridViewRow row in grid.Rows)
                if (!row.Cells[0].ReadOnly) row.Cells[0].Value = value;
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
                if (entry != null && Convert.ToBoolean(row.Cells[0].Value) &&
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
                "SESU Edge 1.0.0\nProjet maintenu par Maxime Gonthier – ETOI\n\nAssistant indépendant pour Schneider Electric Software Update.\n\n" +
                "Windows 7 SP1 x86 · SESU 3.0.12 · .NET Framework 4.8\n" +
                "Fonctionne en parallèle de SESU, sans remplacer le logiciel officiel.\n" +
                "Gratuit pour usage personnel et professionnel. Revente interdite.\nAucune installation automatique. Projet indépendant de Schneider Electric.",
                "À propos de SESU Edge", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
