namespace Discotec2.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            articoliToolStripMenuItem = new ToolStripMenuItem();
            ricercaToolStripMenuItem = new ToolStripMenuItem();
            globaleToolStripMenuItem = new ToolStripMenuItem();
            marcaToolStripMenuItem = new ToolStripMenuItem();
            siglaToolStripMenuItem = new ToolStripMenuItem();
            autoreToolStripMenuItem = new ToolStripMenuItem();
            esecutoreToolStripMenuItem = new ToolStripMenuItem();
            genereToolStripMenuItem = new ToolStripMenuItem();
            distribuzioneToolStripMenuItem = new ToolStripMenuItem();
            fornitoriToolStripMenuItem = new ToolStripMenuItem();
            elencoToolStripMenuItem = new ToolStripMenuItem();
            stampaToolStripMenuItem1 = new ToolStripMenuItem();
            venditaToolStripMenuItem = new ToolStripMenuItem();
            stampaToolStripMenuItem = new ToolStripMenuItem();
            perTitoloToolStripMenuItem = new ToolStripMenuItem();
            fornitoriToolStripMenuItem1 = new ToolStripMenuItem();
            marcaToolStripMenuItem1 = new ToolStripMenuItem();
            autoreToolStripMenuItem1 = new ToolStripMenuItem();
            esecutoreToolStripMenuItem1 = new ToolStripMenuItem();
            vendutiDistribuzioneToolStripMenuItem = new ToolStripMenuItem();
            vendutiToolStripMenuItem = new ToolStripMenuItem();
            servizioToolStripMenuItem = new ToolStripMenuItem();
            copieDiSicurenzaToolStripMenuItem = new ToolStripMenuItem();
            ripristinoDatiToolStripMenuItem = new ToolStripMenuItem();
            riorganizzazioneMensileToolStripMenuItem = new ToolStripMenuItem();
            impostaDistribuzioneToolStripMenuItem = new ToolStripMenuItem();
            caricamentoArchivioASCIIToolStripMenuItem = new ToolStripMenuItem();
            azzeraVendutiDistribuzioneToolStripMenuItem = new ToolStripMenuItem();
            azzeraVendutiToolStripMenuItem = new ToolStripMenuItem();
            uscitaToolStripMenuItem = new ToolStripMenuItem();
            RicArticoloTitolo = new Label();
            ArticoliPanel = new Panel();
            label1 = new Label();
            AnnullaCodiceButton = new Button();
            CercaCodiceButton = new Button();
            CodiceBox = new TextBox();
            panel1 = new Panel();
            VenditaTitoloLabel = new Label();
            menuStrip1.SuspendLayout();
            ArticoliPanel.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { articoliToolStripMenuItem, ricercaToolStripMenuItem, fornitoriToolStripMenuItem, venditaToolStripMenuItem, stampaToolStripMenuItem, servizioToolStripMenuItem, uscitaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // articoliToolStripMenuItem
            // 
            articoliToolStripMenuItem.Name = "articoliToolStripMenuItem";
            articoliToolStripMenuItem.Size = new Size(57, 20);
            articoliToolStripMenuItem.Text = "Articoli";
            articoliToolStripMenuItem.Click += articoliToolStripMenuItem_Click;
            // 
            // ricercaToolStripMenuItem
            // 
            ricercaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { globaleToolStripMenuItem, marcaToolStripMenuItem, siglaToolStripMenuItem, autoreToolStripMenuItem, esecutoreToolStripMenuItem, genereToolStripMenuItem, distribuzioneToolStripMenuItem });
            ricercaToolStripMenuItem.Name = "ricercaToolStripMenuItem";
            ricercaToolStripMenuItem.Size = new Size(57, 20);
            ricercaToolStripMenuItem.Text = "Ricerca";
            // 
            // globaleToolStripMenuItem
            // 
            globaleToolStripMenuItem.Name = "globaleToolStripMenuItem";
            globaleToolStripMenuItem.Size = new Size(143, 22);
            globaleToolStripMenuItem.Text = "Globale";
            globaleToolStripMenuItem.Click += globaleToolStripMenuItem_Click;
            // 
            // marcaToolStripMenuItem
            // 
            marcaToolStripMenuItem.Name = "marcaToolStripMenuItem";
            marcaToolStripMenuItem.Size = new Size(143, 22);
            marcaToolStripMenuItem.Text = "Marca";
            // 
            // siglaToolStripMenuItem
            // 
            siglaToolStripMenuItem.Name = "siglaToolStripMenuItem";
            siglaToolStripMenuItem.Size = new Size(143, 22);
            siglaToolStripMenuItem.Text = "Sigla";
            // 
            // autoreToolStripMenuItem
            // 
            autoreToolStripMenuItem.Name = "autoreToolStripMenuItem";
            autoreToolStripMenuItem.Size = new Size(143, 22);
            autoreToolStripMenuItem.Text = "Autore";
            // 
            // esecutoreToolStripMenuItem
            // 
            esecutoreToolStripMenuItem.Name = "esecutoreToolStripMenuItem";
            esecutoreToolStripMenuItem.Size = new Size(143, 22);
            esecutoreToolStripMenuItem.Text = "Esecutore";
            // 
            // genereToolStripMenuItem
            // 
            genereToolStripMenuItem.Name = "genereToolStripMenuItem";
            genereToolStripMenuItem.Size = new Size(143, 22);
            genereToolStripMenuItem.Text = "Genere";
            // 
            // distribuzioneToolStripMenuItem
            // 
            distribuzioneToolStripMenuItem.Name = "distribuzioneToolStripMenuItem";
            distribuzioneToolStripMenuItem.Size = new Size(143, 22);
            distribuzioneToolStripMenuItem.Text = "Distribuzione";
            // 
            // fornitoriToolStripMenuItem
            // 
            fornitoriToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { elencoToolStripMenuItem, stampaToolStripMenuItem1 });
            fornitoriToolStripMenuItem.Name = "fornitoriToolStripMenuItem";
            fornitoriToolStripMenuItem.Size = new Size(64, 20);
            fornitoriToolStripMenuItem.Text = "Fornitori";
            // 
            // elencoToolStripMenuItem
            // 
            elencoToolStripMenuItem.Name = "elencoToolStripMenuItem";
            elencoToolStripMenuItem.Size = new Size(114, 22);
            elencoToolStripMenuItem.Text = "Elenco";
            // 
            // stampaToolStripMenuItem1
            // 
            stampaToolStripMenuItem1.Name = "stampaToolStripMenuItem1";
            stampaToolStripMenuItem1.Size = new Size(114, 22);
            stampaToolStripMenuItem1.Text = "Stampa";
            // 
            // venditaToolStripMenuItem
            // 
            venditaToolStripMenuItem.Name = "venditaToolStripMenuItem";
            venditaToolStripMenuItem.Size = new Size(58, 20);
            venditaToolStripMenuItem.Text = "Vendita";
            venditaToolStripMenuItem.Click += venditaToolStripMenuItem_Click;
            // 
            // stampaToolStripMenuItem
            // 
            stampaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { perTitoloToolStripMenuItem, fornitoriToolStripMenuItem1, marcaToolStripMenuItem1, autoreToolStripMenuItem1, esecutoreToolStripMenuItem1, vendutiDistribuzioneToolStripMenuItem, vendutiToolStripMenuItem });
            stampaToolStripMenuItem.Name = "stampaToolStripMenuItem";
            stampaToolStripMenuItem.Size = new Size(59, 20);
            stampaToolStripMenuItem.Text = "Stampa";
            // 
            // perTitoloToolStripMenuItem
            // 
            perTitoloToolStripMenuItem.Name = "perTitoloToolStripMenuItem";
            perTitoloToolStripMenuItem.Size = new Size(185, 22);
            perTitoloToolStripMenuItem.Text = "Per titolo";
            // 
            // fornitoriToolStripMenuItem1
            // 
            fornitoriToolStripMenuItem1.Name = "fornitoriToolStripMenuItem1";
            fornitoriToolStripMenuItem1.Size = new Size(185, 22);
            fornitoriToolStripMenuItem1.Text = "Fornitori";
            // 
            // marcaToolStripMenuItem1
            // 
            marcaToolStripMenuItem1.Name = "marcaToolStripMenuItem1";
            marcaToolStripMenuItem1.Size = new Size(185, 22);
            marcaToolStripMenuItem1.Text = "Marca";
            // 
            // autoreToolStripMenuItem1
            // 
            autoreToolStripMenuItem1.Name = "autoreToolStripMenuItem1";
            autoreToolStripMenuItem1.Size = new Size(185, 22);
            autoreToolStripMenuItem1.Text = "Autore";
            // 
            // esecutoreToolStripMenuItem1
            // 
            esecutoreToolStripMenuItem1.Name = "esecutoreToolStripMenuItem1";
            esecutoreToolStripMenuItem1.Size = new Size(185, 22);
            esecutoreToolStripMenuItem1.Text = "Esecutore";
            // 
            // vendutiDistribuzioneToolStripMenuItem
            // 
            vendutiDistribuzioneToolStripMenuItem.Name = "vendutiDistribuzioneToolStripMenuItem";
            vendutiDistribuzioneToolStripMenuItem.Size = new Size(185, 22);
            vendutiDistribuzioneToolStripMenuItem.Text = "Venduti distribuzione";
            // 
            // vendutiToolStripMenuItem
            // 
            vendutiToolStripMenuItem.Name = "vendutiToolStripMenuItem";
            vendutiToolStripMenuItem.Size = new Size(185, 22);
            vendutiToolStripMenuItem.Text = "Venduti";
            // 
            // servizioToolStripMenuItem
            // 
            servizioToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { copieDiSicurenzaToolStripMenuItem, ripristinoDatiToolStripMenuItem, riorganizzazioneMensileToolStripMenuItem, impostaDistribuzioneToolStripMenuItem, caricamentoArchivioASCIIToolStripMenuItem, azzeraVendutiDistribuzioneToolStripMenuItem, azzeraVendutiToolStripMenuItem });
            servizioToolStripMenuItem.Name = "servizioToolStripMenuItem";
            servizioToolStripMenuItem.Size = new Size(59, 20);
            servizioToolStripMenuItem.Text = "Servizio";
            // 
            // copieDiSicurenzaToolStripMenuItem
            // 
            copieDiSicurenzaToolStripMenuItem.Name = "copieDiSicurenzaToolStripMenuItem";
            copieDiSicurenzaToolStripMenuItem.Size = new Size(222, 22);
            copieDiSicurenzaToolStripMenuItem.Text = "Copie di sicurenza";
            // 
            // ripristinoDatiToolStripMenuItem
            // 
            ripristinoDatiToolStripMenuItem.Name = "ripristinoDatiToolStripMenuItem";
            ripristinoDatiToolStripMenuItem.Size = new Size(222, 22);
            ripristinoDatiToolStripMenuItem.Text = "Ripristino dati";
            // 
            // riorganizzazioneMensileToolStripMenuItem
            // 
            riorganizzazioneMensileToolStripMenuItem.Name = "riorganizzazioneMensileToolStripMenuItem";
            riorganizzazioneMensileToolStripMenuItem.Size = new Size(222, 22);
            riorganizzazioneMensileToolStripMenuItem.Text = "Riorganizzazione mensile ";
            // 
            // impostaDistribuzioneToolStripMenuItem
            // 
            impostaDistribuzioneToolStripMenuItem.Name = "impostaDistribuzioneToolStripMenuItem";
            impostaDistribuzioneToolStripMenuItem.Size = new Size(222, 22);
            impostaDistribuzioneToolStripMenuItem.Text = "Imposta Distribuzione";
            // 
            // caricamentoArchivioASCIIToolStripMenuItem
            // 
            caricamentoArchivioASCIIToolStripMenuItem.Name = "caricamentoArchivioASCIIToolStripMenuItem";
            caricamentoArchivioASCIIToolStripMenuItem.Size = new Size(222, 22);
            caricamentoArchivioASCIIToolStripMenuItem.Text = "Caricamento archivio ASCII";
            // 
            // azzeraVendutiDistribuzioneToolStripMenuItem
            // 
            azzeraVendutiDistribuzioneToolStripMenuItem.Name = "azzeraVendutiDistribuzioneToolStripMenuItem";
            azzeraVendutiDistribuzioneToolStripMenuItem.Size = new Size(222, 22);
            azzeraVendutiDistribuzioneToolStripMenuItem.Text = "Azzera venduti distribuzione";
            // 
            // azzeraVendutiToolStripMenuItem
            // 
            azzeraVendutiToolStripMenuItem.Name = "azzeraVendutiToolStripMenuItem";
            azzeraVendutiToolStripMenuItem.Size = new Size(222, 22);
            azzeraVendutiToolStripMenuItem.Text = "Azzera venduti";
            // 
            // uscitaToolStripMenuItem
            // 
            uscitaToolStripMenuItem.Name = "uscitaToolStripMenuItem";
            uscitaToolStripMenuItem.Size = new Size(51, 20);
            uscitaToolStripMenuItem.Text = "Uscita";
            uscitaToolStripMenuItem.Click += uscitaToolStripMenuItem_Click;
            // 
            // RicArticoloTitolo
            // 
            RicArticoloTitolo.BackColor = Color.Navy;
            RicArticoloTitolo.Dock = DockStyle.Top;
            RicArticoloTitolo.Font = new Font("Segoe UI", 20F);
            RicArticoloTitolo.ForeColor = SystemColors.ButtonFace;
            RicArticoloTitolo.Location = new Point(0, 0);
            RicArticoloTitolo.Name = "RicArticoloTitolo";
            RicArticoloTitolo.Size = new Size(296, 37);
            RicArticoloTitolo.TabIndex = 0;
            RicArticoloTitolo.Text = "Richiesta codice";
            RicArticoloTitolo.TextAlign = ContentAlignment.TopCenter;
            // 
            // ArticoliPanel
            // 
            ArticoliPanel.BackColor = SystemColors.ButtonShadow;
            ArticoliPanel.BorderStyle = BorderStyle.Fixed3D;
            ArticoliPanel.Controls.Add(label1);
            ArticoliPanel.Controls.Add(AnnullaCodiceButton);
            ArticoliPanel.Controls.Add(CercaCodiceButton);
            ArticoliPanel.Controls.Add(CodiceBox);
            ArticoliPanel.Controls.Add(RicArticoloTitolo);
            ArticoliPanel.Location = new Point(69, 47);
            ArticoliPanel.Name = "ArticoliPanel";
            ArticoliPanel.Size = new Size(300, 150);
            ArticoliPanel.TabIndex = 1;
            ArticoliPanel.Visible = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13F);
            label1.Location = new Point(26, 58);
            label1.Name = "label1";
            label1.Size = new Size(66, 25);
            label1.TabIndex = 4;
            label1.Text = "Codice";
            // 
            // AnnullaCodiceButton
            // 
            AnnullaCodiceButton.Location = new Point(177, 103);
            AnnullaCodiceButton.Name = "AnnullaCodiceButton";
            AnnullaCodiceButton.Size = new Size(75, 23);
            AnnullaCodiceButton.TabIndex = 3;
            AnnullaCodiceButton.Text = "Annulla";
            AnnullaCodiceButton.UseVisualStyleBackColor = true;
            AnnullaCodiceButton.Click += AnnullaCodiceButton_Click;
            // 
            // CercaCodiceButton
            // 
            CercaCodiceButton.Font = new Font("Segoe UI", 9F);
            CercaCodiceButton.Location = new Point(26, 103);
            CercaCodiceButton.Name = "CercaCodiceButton";
            CercaCodiceButton.Size = new Size(75, 23);
            CercaCodiceButton.TabIndex = 2;
            CercaCodiceButton.Text = "Conferma";
            CercaCodiceButton.UseVisualStyleBackColor = true;
            CercaCodiceButton.Click += CercaCodiceButton_Click;
            // 
            // CodiceBox
            // 
            CodiceBox.Location = new Point(98, 58);
            CodiceBox.Name = "CodiceBox";
            CodiceBox.Size = new Size(154, 23);
            CodiceBox.TabIndex = 1;
            CodiceBox.KeyDown += CodiceBox_KeyDown;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ButtonShadow;
            panel1.Controls.Add(VenditaTitoloLabel);
            panel1.Location = new Point(411, 47);
            panel1.Name = "panel1";
            panel1.Size = new Size(300, 150);
            panel1.TabIndex = 2;
            // 
            // VenditaTitoloLabel
            // 
            VenditaTitoloLabel.AutoSize = true;
            VenditaTitoloLabel.BackColor = Color.Navy;
            VenditaTitoloLabel.ForeColor = SystemColors.ButtonHighlight;
            VenditaTitoloLabel.Location = new Point(74, 54);
            VenditaTitoloLabel.Name = "VenditaTitoloLabel";
            VenditaTitoloLabel.Size = new Size(0, 15);
            VenditaTitoloLabel.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(menuStrip1);
            Controls.Add(ArticoliPanel);
            MainMenuStrip = menuStrip1;
            Name = "MainForm";
            Text = "MainForm";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ArticoliPanel.ResumeLayout(false);
            ArticoliPanel.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem articoliToolStripMenuItem;
        private ToolStripMenuItem ricercaToolStripMenuItem;
        private ToolStripMenuItem fornitoriToolStripMenuItem;
        private ToolStripMenuItem venditaToolStripMenuItem;
        private ToolStripMenuItem stampaToolStripMenuItem;
        private ToolStripMenuItem servizioToolStripMenuItem;
        private ToolStripMenuItem uscitaToolStripMenuItem;
        private ToolStripMenuItem globaleToolStripMenuItem;
        private ToolStripMenuItem marcaToolStripMenuItem;
        private ToolStripMenuItem siglaToolStripMenuItem;
        private ToolStripMenuItem autoreToolStripMenuItem;
        private ToolStripMenuItem esecutoreToolStripMenuItem;
        private ToolStripMenuItem genereToolStripMenuItem;
        private ToolStripMenuItem distribuzioneToolStripMenuItem;
        private ToolStripMenuItem elencoToolStripMenuItem;
        private ToolStripMenuItem stampaToolStripMenuItem1;
        private ToolStripMenuItem perTitoloToolStripMenuItem;
        private ToolStripMenuItem fornitoriToolStripMenuItem1;
        private ToolStripMenuItem marcaToolStripMenuItem1;
        private ToolStripMenuItem autoreToolStripMenuItem1;
        private ToolStripMenuItem esecutoreToolStripMenuItem1;
        private ToolStripMenuItem vendutiDistribuzioneToolStripMenuItem;
        private ToolStripMenuItem vendutiToolStripMenuItem;
        private ToolStripMenuItem copieDiSicurenzaToolStripMenuItem;
        private ToolStripMenuItem ripristinoDatiToolStripMenuItem;
        private ToolStripMenuItem riorganizzazioneMensileToolStripMenuItem;
        private ToolStripMenuItem impostaDistribuzioneToolStripMenuItem;
        private ToolStripMenuItem caricamentoArchivioASCIIToolStripMenuItem;
        private ToolStripMenuItem azzeraVendutiDistribuzioneToolStripMenuItem;
        private ToolStripMenuItem azzeraVendutiToolStripMenuItem;
        private Label RicArticoloTitolo;
        private Panel ArticoliPanel;
        private Button AnnullaCodiceButton;
        private Button CercaCodiceButton;
        private TextBox CodiceBox;
        private Label label1;
        private Panel panel1;
        private Label VenditaTitoloLabel;
    }
}