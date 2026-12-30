namespace SesuEdge
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                sendTimer.Dispose();
                worker.Dispose();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré pour le concepteur Windows Forms

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cellStyle = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle alternateStyle = new System.Windows.Forms.DataGridViewCellStyle();
            this.menu = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRefresh = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDownload = new System.Windows.Forms.ToolStripMenuItem();
            this.fileSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuQuit = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDiagnostic = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDocumentation = new System.Windows.Forms.ToolStripMenuItem();
            this.helpSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.header = new System.Windows.Forms.Panel();
            this.title = new System.Windows.Forms.Label();
            this.subtitle = new System.Windows.Forms.Label();
            this.logo = new System.Windows.Forms.PictureBox();
            this.toolbar = new System.Windows.Forms.FlowLayoutPanel();
            this.refresh = new System.Windows.Forms.Button();
            this.select = new System.Windows.Forms.Button();
            this.clear = new System.Windows.Forms.Button();
            this.grid = new System.Windows.Forms.DataGridView();
            this.columnChecked = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.columnTitle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnProduct = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnSize = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.columnState = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.summary = new System.Windows.Forms.Label();
            this.actions = new System.Windows.Forms.TableLayoutPanel();
            this.download = new System.Windows.Forms.Button();
            this.stop = new System.Windows.Forms.Button();
            this.status = new System.Windows.Forms.Label();
            this.menu.SuspendLayout();
            this.layout.SuspendLayout();
            this.header.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logo)).BeginInit();
            this.toolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // menu
            // 
            this.menu.BackColor = System.Drawing.Color.White;
            this.menu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.fileMenu, this.helpMenu });
            this.menu.Location = new System.Drawing.Point(0, 0);
            this.menu.Name = "menu";
            this.menu.Padding = new System.Windows.Forms.Padding(12, 4, 0, 4);
            this.menu.Size = new System.Drawing.Size(1064, 27);
            this.menu.TabIndex = 0;
            // 
            // fileMenu
            // 
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuRefresh, this.menuDownload, this.fileSeparator, this.menuQuit });
            this.fileMenu.Name = "fileMenu";
            this.fileMenu.Text = "&Fichier";
            this.menuRefresh.Name = "menuRefresh";
            this.menuRefresh.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.menuRefresh.Text = "&Actualiser";
            this.menuRefresh.Click += new System.EventHandler(this.Refresh_Click);
            this.menuDownload.Name = "menuDownload";
            this.menuDownload.Enabled = false;
            this.menuDownload.Text = "&Télécharger la sélection";
            this.menuDownload.Click += new System.EventHandler(this.Download_Click);
            this.fileSeparator.Name = "fileSeparator";
            this.menuQuit.Name = "menuQuit";
            this.menuQuit.Text = "&Quitter";
            this.menuQuit.Click += new System.EventHandler(this.Quit_Click);
            // 
            // helpMenu
            // 
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuHelp, this.menuDiagnostic, this.menuDocumentation, this.helpSeparator, this.menuAbout });
            this.helpMenu.Name = "helpMenu";
            this.helpMenu.Text = "&Aide";
            this.menuHelp.Name = "menuHelp";
            this.menuHelp.Text = "&Mode d'emploi";
            this.menuHelp.Click += new System.EventHandler(this.Help_Click);
            this.menuDiagnostic.Name = "menuDiagnostic";
            this.menuDiagnostic.Enabled = false;
            this.menuDiagnostic.Text = "&Diagnostic";
            this.menuDiagnostic.Click += new System.EventHandler(this.Diagnostic_Click);
            this.menuDocumentation.Name = "menuDocumentation";
            this.menuDocumentation.Text = "Documentation GitHub";
            this.menuDocumentation.Click += new System.EventHandler(this.Documentation_Click);
            this.helpSeparator.Name = "helpSeparator";
            this.menuAbout.Name = "menuAbout";
            this.menuAbout.Text = "À &propos";
            this.menuAbout.Click += new System.EventHandler(this.About_Click);
            // 
            // layout
            // 
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.header, 0, 0);
            this.layout.Controls.Add(this.toolbar, 0, 1);
            this.layout.Controls.Add(this.grid, 0, 2);
            this.layout.Controls.Add(this.summary, 0, 3);
            this.layout.Controls.Add(this.actions, 0, 4);
            this.layout.Controls.Add(this.status, 0, 5);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.Location = new System.Drawing.Point(0, 27);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(20, 10, 20, 16);
            this.layout.RowCount = 6;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 91F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 32F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.layout.Size = new System.Drawing.Size(1064, 604);
            this.layout.TabIndex = 1;
            // 
            // header
            // 
            this.header.Controls.Add(this.title);
            this.header.Controls.Add(this.subtitle);
            this.header.Controls.Add(this.logo);
            this.header.Dock = System.Windows.Forms.DockStyle.Fill;
            this.header.Location = new System.Drawing.Point(23, 13);
            this.header.Name = "header";
            this.header.Size = new System.Drawing.Size(1018, 85);
            this.header.TabIndex = 0;
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.title.ForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            this.title.Location = new System.Drawing.Point(0, 4);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(187, 47);
            this.title.TabIndex = 0;
            this.title.Text = "SESU Edge";
            // 
            // subtitle
            // 
            this.subtitle.AutoSize = true;
            this.subtitle.ForeColor = System.Drawing.Color.FromArgb(77, 97, 109);
            this.subtitle.Location = new System.Drawing.Point(3, 53);
            this.subtitle.Name = "subtitle";
            this.subtitle.Size = new System.Drawing.Size(415, 19);
            this.subtitle.TabIndex = 1;
            this.subtitle.Text = "Téléchargements des mises à jour Schneider via Microsoft Edge";
            // 
            // logo
            // 
            this.logo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            this.logo.Image = ((System.Drawing.Image)(resources.GetObject("logo.Image")));
            this.logo.Location = new System.Drawing.Point(833, 0);
            this.logo.Name = "logo";
            this.logo.Size = new System.Drawing.Size(185, 78);
            this.logo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logo.TabIndex = 2;
            this.logo.TabStop = false;
            // 
            // toolbar
            // 
            this.toolbar.Controls.Add(this.refresh);
            this.toolbar.Controls.Add(this.select);
            this.toolbar.Controls.Add(this.clear);
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbar.Location = new System.Drawing.Point(23, 104);
            this.toolbar.Name = "toolbar";
            this.toolbar.Size = new System.Drawing.Size(1018, 36);
            this.toolbar.TabIndex = 1;
            this.toolbar.WrapContents = false;
            // 
            // refresh
            // 
            this.refresh.BackColor = System.Drawing.Color.White;
            this.refresh.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 204, 211);
            this.refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refresh.Location = new System.Drawing.Point(3, 3);
            this.refresh.Name = "refresh";
            this.refresh.Size = new System.Drawing.Size(148, 32);
            this.refresh.TabIndex = 0;
            this.refresh.Text = "Actualiser  (F5)";
            this.refresh.UseVisualStyleBackColor = false;
            this.refresh.Click += new System.EventHandler(this.Refresh_Click);
            // 
            // select
            // 
            this.select.BackColor = System.Drawing.Color.White;
            this.select.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 204, 211);
            this.select.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.select.Location = new System.Drawing.Point(157, 3);
            this.select.Name = "select";
            this.select.Size = new System.Drawing.Size(125, 32);
            this.select.TabIndex = 1;
            this.select.Text = "Tout cocher";
            this.select.UseVisualStyleBackColor = false;
            this.select.Click += new System.EventHandler(this.Select_Click);
            // 
            // clear
            // 
            this.clear.BackColor = System.Drawing.Color.White;
            this.clear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 204, 211);
            this.clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.clear.Location = new System.Drawing.Point(288, 3);
            this.clear.Name = "clear";
            this.clear.Size = new System.Drawing.Size(142, 32);
            this.clear.TabIndex = 2;
            this.clear.Text = "Tout décocher";
            this.clear.UseVisualStyleBackColor = false;
            this.clear.Click += new System.EventHandler(this.Clear_Click);
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            alternateStyle.BackColor = System.Drawing.Color.FromArgb(247, 249, 250);
            this.grid.AlternatingRowsDefaultCellStyle = alternateStyle;
            this.grid.AutoGenerateColumns = false;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            headerStyle.BackColor = System.Drawing.Color.FromArgb(225, 234, 237);
            headerStyle.ForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            headerStyle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.grid.ColumnHeadersDefaultCellStyle = headerStyle;
            this.grid.ColumnHeadersHeight = 36;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.columnChecked, this.columnTitle, this.columnProduct, this.columnSize, this.columnState });
            cellStyle.ForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            cellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(238, 225, 225);
            cellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            this.grid.DefaultCellStyle = cellStyle;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(222, 229, 233);
            this.grid.Location = new System.Drawing.Point(23, 146);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.RowHeadersVisible = false;
            this.grid.RowTemplate.Height = 30;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1018, 295);
            this.grid.TabIndex = 2;
            this.grid.CurrentCellDirtyStateChanged += new System.EventHandler(this.Grid_CurrentCellDirtyStateChanged);
            this.grid.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellValueChanged);
            this.grid.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Grid_CellDoubleClick);
            // 
            // colonnes : conserver les noms (le moteur retrouve les cellules par nom)
            // 
            this.columnChecked.HeaderText = "";
            this.columnChecked.Name = "columnChecked";
            this.columnChecked.Width = 42;
            this.columnTitle.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.columnTitle.HeaderText = "Mise à jour";
            this.columnTitle.Name = "columnTitle";
            this.columnTitle.ReadOnly = true;
            this.columnProduct.HeaderText = "Produit";
            this.columnProduct.Name = "columnProduct";
            this.columnProduct.ReadOnly = true;
            this.columnProduct.Width = 190;
            this.columnSize.HeaderText = "Taille / type";
            this.columnSize.Name = "columnSize";
            this.columnSize.ReadOnly = true;
            this.columnSize.Width = 118;
            this.columnState.HeaderText = "État";
            this.columnState.Name = "columnState";
            this.columnState.ReadOnly = true;
            this.columnState.Width = 160;
            // 
            // summary
            // 
            this.summary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summary.ForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            this.summary.Location = new System.Drawing.Point(23, 447);
            this.summary.Name = "summary";
            this.summary.Size = new System.Drawing.Size(1018, 26);
            this.summary.TabIndex = 3;
            this.summary.Text = "En attente de lecture";
            this.summary.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // actions
            // 
            this.actions.ColumnCount = 2;
            this.actions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actions.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.actions.Controls.Add(this.download, 0, 0);
            this.actions.Controls.Add(this.stop, 1, 0);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.Location = new System.Drawing.Point(23, 479);
            this.actions.Name = "actions";
            this.actions.RowCount = 1;
            this.actions.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.actions.Size = new System.Drawing.Size(1018, 42);
            this.actions.TabIndex = 4;
            // 
            // download
            // 
            this.download.BackColor = System.Drawing.Color.FromArgb(180, 34, 39);
            this.download.Dock = System.Windows.Forms.DockStyle.Fill;
            this.download.Enabled = false;
            this.download.FlatAppearance.BorderSize = 0;
            this.download.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.download.Font = new System.Drawing.Font("Segoe UI Semibold", 11F);
            this.download.ForeColor = System.Drawing.Color.White;
            this.download.Location = new System.Drawing.Point(3, 3);
            this.download.Name = "download";
            this.download.Size = new System.Drawing.Size(892, 36);
            this.download.TabIndex = 0;
            this.download.Text = "Télécharger les fichiers cochés dans Edge";
            this.download.UseVisualStyleBackColor = false;
            this.download.Click += new System.EventHandler(this.Download_Click);
            // 
            // stop
            // 
            this.stop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stop.Enabled = false;
            this.stop.Location = new System.Drawing.Point(901, 3);
            this.stop.Name = "stop";
            this.stop.Size = new System.Drawing.Size(114, 36);
            this.stop.TabIndex = 1;
            this.stop.Text = "Arrêter l'envoi";
            this.stop.UseVisualStyleBackColor = true;
            this.stop.Click += new System.EventHandler(this.Stop_Click);
            // 
            // status
            // 
            this.status.AutoEllipsis = true;
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.ForeColor = System.Drawing.Color.FromArgb(77, 97, 109);
            this.status.Location = new System.Drawing.Point(23, 527);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(1018, 28);
            this.status.TabIndex = 5;
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(244, 247, 249);
            this.ClientSize = new System.Drawing.Size(1064, 631);
            this.Controls.Add(this.layout);
            this.Controls.Add(this.menu);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(25, 45, 59);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menu;
            this.MinimumSize = new System.Drawing.Size(820, 510);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SESU Edge – Assistant de téléchargement";
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.actions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.toolbar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logo)).EndInit();
            this.header.ResumeLayout(false);
            this.header.PerformLayout();
            this.layout.ResumeLayout(false);
            this.menu.ResumeLayout(false);
            this.menu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem menuRefresh;
        private System.Windows.Forms.ToolStripMenuItem menuDownload;
        private System.Windows.Forms.ToolStripSeparator fileSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuQuit;
        private System.Windows.Forms.ToolStripMenuItem helpMenu;
        private System.Windows.Forms.ToolStripMenuItem menuHelp;
        private System.Windows.Forms.ToolStripMenuItem menuDiagnostic;
        private System.Windows.Forms.ToolStripMenuItem menuDocumentation;
        private System.Windows.Forms.ToolStripSeparator helpSeparator;
        private System.Windows.Forms.ToolStripMenuItem menuAbout;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Panel header;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label subtitle;
        private System.Windows.Forms.PictureBox logo;
        private System.Windows.Forms.FlowLayoutPanel toolbar;
        private System.Windows.Forms.Button refresh;
        private System.Windows.Forms.Button select;
        private System.Windows.Forms.Button clear;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn columnChecked;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnTitle;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnSize;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnState;
        private System.Windows.Forms.Label summary;
        private System.Windows.Forms.TableLayoutPanel actions;
        private System.Windows.Forms.Button download;
        private System.Windows.Forms.Button stop;
        private System.Windows.Forms.Label status;
    }
}
