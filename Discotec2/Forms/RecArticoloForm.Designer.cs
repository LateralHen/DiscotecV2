namespace Discotec2.Forms
{
    partial class RecArticoloForm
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
            TitoloForm = new Label();
            AnnullaButton = new Button();
            ConfermaButton = new Button();
            DistribuzioneBox = new TextBox();
            DistribuzioneLabel = new Label();
            TitoloBox = new TextBox();
            TitoloLabel = new Label();
            txtCollocazione = new TextBox();
            CollocazioneLabel = new Label();
            AutoreBox = new TextBox();
            AutoreLabel = new Label();
            EsecutoreBox = new TextBox();
            EsecutoreLabel = new Label();
            SiglaBox = new TextBox();
            SiglaLabel = new Label();
            MarcaBox = new TextBox();
            MarcaLabel = new Label();
            txtCodiceBarre = new TextBox();
            CodiceLabel = new Label();
            txtQuantitaSupporti = new TextBox();
            txtTipo = new TextBox();
            TipoLabel = new Label();
            QuantitaSupLabel = new Label();
            SupportLabel = new Label();
            txtDataDisco = new TextBox();
            DataDiscoLabel = new Label();
            txtDataUscita = new TextBox();
            DataUscitaLabel = new Label();
            txtEsistenza = new TextBox();
            EsistenzaLabel = new Label();
            txtCliente = new TextBox();
            ClienteLabel = new Label();
            txtPrezzoVendita = new TextBox();
            PrezzoVenditaLabel = new Label();
            txtScorta = new TextBox();
            ScortaLabel = new Label();
            txtIVA = new TextBox();
            IVALabel = new Label();
            txtPrezzoListino = new TextBox();
            PrezzoListinoLabel = new Label();
            txtGenere = new TextBox();
            GenereLabel = new Label();
            SuspendLayout();
            // 
            // TitoloForm
            // 
            TitoloForm.BackColor = Color.Navy;
            TitoloForm.Dock = DockStyle.Top;
            TitoloForm.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            TitoloForm.ForeColor = SystemColors.Control;
            TitoloForm.Location = new Point(0, 0);
            TitoloForm.Name = "TitoloForm";
            TitoloForm.Size = new Size(1058, 34);
            TitoloForm.TabIndex = 0;
            TitoloForm.Text = "Dettagli Codice";
            TitoloForm.TextAlign = ContentAlignment.TopCenter;
            // 
            // AnnullaButton
            // 
            AnnullaButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            AnnullaButton.Location = new Point(641, 630);
            AnnullaButton.Name = "AnnullaButton";
            AnnullaButton.Size = new Size(120, 45);
            AnnullaButton.TabIndex = 1;
            AnnullaButton.Text = "Annulla";
            AnnullaButton.UseVisualStyleBackColor = true;
            AnnullaButton.Click += AnnullaButton_Click;
            // 
            // ConfermaButton
            // 
            ConfermaButton.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            ConfermaButton.Location = new Point(304, 630);
            ConfermaButton.Name = "ConfermaButton";
            ConfermaButton.Size = new Size(120, 45);
            ConfermaButton.TabIndex = 2;
            ConfermaButton.Text = "Conferma";
            ConfermaButton.UseVisualStyleBackColor = true;
            ConfermaButton.Visible = false;
            ConfermaButton.Click += ConfermaButton_Click;
            // 
            // DistribuzioneBox
            // 
            DistribuzioneBox.Font = new Font("Courier New", 14.25F);
            DistribuzioneBox.Location = new Point(56, 402);
            DistribuzioneBox.Name = "DistribuzioneBox";
            DistribuzioneBox.ReadOnly = true;
            DistribuzioneBox.Size = new Size(256, 29);
            DistribuzioneBox.TabIndex = 27;
            // 
            // DistribuzioneLabel
            // 
            DistribuzioneLabel.AutoSize = true;
            DistribuzioneLabel.BackColor = Color.Transparent;
            DistribuzioneLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            DistribuzioneLabel.ForeColor = SystemColors.ActiveCaptionText;
            DistribuzioneLabel.Location = new Point(56, 374);
            DistribuzioneLabel.Name = "DistribuzioneLabel";
            DistribuzioneLabel.Size = new Size(131, 25);
            DistribuzioneLabel.TabIndex = 26;
            DistribuzioneLabel.Text = "Distribuzione";
            // 
            // TitoloBox
            // 
            TitoloBox.Font = new Font("Courier New", 14.25F);
            TitoloBox.Location = new Point(56, 317);
            TitoloBox.Name = "TitoloBox";
            TitoloBox.ReadOnly = true;
            TitoloBox.Size = new Size(824, 29);
            TitoloBox.TabIndex = 25;
            // 
            // TitoloLabel
            // 
            TitoloLabel.AutoSize = true;
            TitoloLabel.BackColor = Color.Transparent;
            TitoloLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            TitoloLabel.ForeColor = SystemColors.ActiveCaptionText;
            TitoloLabel.Location = new Point(56, 289);
            TitoloLabel.Name = "TitoloLabel";
            TitoloLabel.Size = new Size(64, 25);
            TitoloLabel.TabIndex = 24;
            TitoloLabel.Text = "Titolo";
            // 
            // txtCollocazione
            // 
            txtCollocazione.Font = new Font("Courier New", 14.25F);
            txtCollocazione.Location = new Point(348, 402);
            txtCollocazione.Name = "txtCollocazione";
            txtCollocazione.ReadOnly = true;
            txtCollocazione.Size = new Size(76, 29);
            txtCollocazione.TabIndex = 23;
            // 
            // CollocazioneLabel
            // 
            CollocazioneLabel.AutoSize = true;
            CollocazioneLabel.BackColor = Color.Transparent;
            CollocazioneLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            CollocazioneLabel.ForeColor = SystemColors.ActiveCaptionText;
            CollocazioneLabel.Location = new Point(348, 374);
            CollocazioneLabel.Name = "CollocazioneLabel";
            CollocazioneLabel.Size = new Size(125, 25);
            CollocazioneLabel.TabIndex = 22;
            CollocazioneLabel.Text = "Collocazione";
            // 
            // AutoreBox
            // 
            AutoreBox.Font = new Font("Courier New", 14.25F);
            AutoreBox.Location = new Point(56, 247);
            AutoreBox.Name = "AutoreBox";
            AutoreBox.ReadOnly = true;
            AutoreBox.Size = new Size(413, 29);
            AutoreBox.TabIndex = 21;
            // 
            // AutoreLabel
            // 
            AutoreLabel.AutoSize = true;
            AutoreLabel.BackColor = Color.Transparent;
            AutoreLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            AutoreLabel.ForeColor = SystemColors.ActiveCaptionText;
            AutoreLabel.Location = new Point(56, 219);
            AutoreLabel.Name = "AutoreLabel";
            AutoreLabel.Size = new Size(74, 25);
            AutoreLabel.TabIndex = 20;
            AutoreLabel.Text = "Autore";
            // 
            // EsecutoreBox
            // 
            EsecutoreBox.Font = new Font("Courier New", 14.25F);
            EsecutoreBox.Location = new Point(498, 247);
            EsecutoreBox.Name = "EsecutoreBox";
            EsecutoreBox.ReadOnly = true;
            EsecutoreBox.Size = new Size(382, 29);
            EsecutoreBox.TabIndex = 19;
            // 
            // EsecutoreLabel
            // 
            EsecutoreLabel.AutoSize = true;
            EsecutoreLabel.BackColor = Color.Transparent;
            EsecutoreLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            EsecutoreLabel.ForeColor = SystemColors.ActiveCaptionText;
            EsecutoreLabel.Location = new Point(498, 219);
            EsecutoreLabel.Name = "EsecutoreLabel";
            EsecutoreLabel.Size = new Size(98, 25);
            EsecutoreLabel.TabIndex = 18;
            EsecutoreLabel.Text = "Esecutore";
            // 
            // SiglaBox
            // 
            SiglaBox.Font = new Font("Courier New", 14.25F);
            SiglaBox.Location = new Point(414, 173);
            SiglaBox.Name = "SiglaBox";
            SiglaBox.ReadOnly = true;
            SiglaBox.Size = new Size(167, 29);
            SiglaBox.TabIndex = 17;
            // 
            // SiglaLabel
            // 
            SiglaLabel.AutoSize = true;
            SiglaLabel.BackColor = Color.Transparent;
            SiglaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            SiglaLabel.ForeColor = SystemColors.ActiveCaptionText;
            SiglaLabel.Location = new Point(414, 145);
            SiglaLabel.Name = "SiglaLabel";
            SiglaLabel.Size = new Size(55, 25);
            SiglaLabel.TabIndex = 16;
            SiglaLabel.Text = "Sigla";
            // 
            // MarcaBox
            // 
            MarcaBox.Font = new Font("Courier New", 14.25F);
            MarcaBox.Location = new Point(56, 173);
            MarcaBox.Name = "MarcaBox";
            MarcaBox.ReadOnly = true;
            MarcaBox.Size = new Size(331, 29);
            MarcaBox.TabIndex = 15;
            // 
            // MarcaLabel
            // 
            MarcaLabel.AutoSize = true;
            MarcaLabel.BackColor = Color.Transparent;
            MarcaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            MarcaLabel.ForeColor = SystemColors.ActiveCaptionText;
            MarcaLabel.Location = new Point(56, 145);
            MarcaLabel.Name = "MarcaLabel";
            MarcaLabel.Size = new Size(67, 25);
            MarcaLabel.TabIndex = 14;
            MarcaLabel.Text = "Marca";
            // 
            // txtCodiceBarre
            // 
            txtCodiceBarre.Font = new Font("Courier New", 14.25F);
            txtCodiceBarre.Location = new Point(207, 73);
            txtCodiceBarre.Name = "txtCodiceBarre";
            txtCodiceBarre.ReadOnly = true;
            txtCodiceBarre.Size = new Size(226, 29);
            txtCodiceBarre.TabIndex = 29;
            // 
            // CodiceLabel
            // 
            CodiceLabel.AutoSize = true;
            CodiceLabel.BackColor = Color.Transparent;
            CodiceLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            CodiceLabel.ForeColor = SystemColors.ActiveCaptionText;
            CodiceLabel.Location = new Point(56, 73);
            CodiceLabel.Name = "CodiceLabel";
            CodiceLabel.Size = new Size(140, 25);
            CodiceLabel.TabIndex = 28;
            CodiceLabel.Text = "Codice a barre";
            // 
            // txtQuantitaSupporti
            // 
            txtQuantitaSupporti.Font = new Font("Courier New", 14.25F);
            txtQuantitaSupporti.Location = new Point(804, 173);
            txtQuantitaSupporti.Name = "txtQuantitaSupporti";
            txtQuantitaSupporti.ReadOnly = true;
            txtQuantitaSupporti.Size = new Size(76, 29);
            txtQuantitaSupporti.TabIndex = 30;
            // 
            // txtTipo
            // 
            txtTipo.Font = new Font("Courier New", 14.25F);
            txtTipo.Location = new Point(685, 173);
            txtTipo.Name = "txtTipo";
            txtTipo.ReadOnly = true;
            txtTipo.Size = new Size(76, 29);
            txtTipo.TabIndex = 31;
            // 
            // TipoLabel
            // 
            TipoLabel.AutoSize = true;
            TipoLabel.BackColor = Color.Transparent;
            TipoLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            TipoLabel.ForeColor = SystemColors.ActiveCaptionText;
            TipoLabel.Location = new Point(685, 145);
            TipoLabel.Name = "TipoLabel";
            TipoLabel.Size = new Size(52, 25);
            TipoLabel.TabIndex = 32;
            TipoLabel.Text = "Tipo";
            // 
            // QuantitaSupLabel
            // 
            QuantitaSupLabel.AutoSize = true;
            QuantitaSupLabel.BackColor = Color.Transparent;
            QuantitaSupLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            QuantitaSupLabel.ForeColor = SystemColors.ActiveCaptionText;
            QuantitaSupLabel.Location = new Point(804, 145);
            QuantitaSupLabel.Name = "QuantitaSupLabel";
            QuantitaSupLabel.Size = new Size(89, 25);
            QuantitaSupLabel.TabIndex = 33;
            QuantitaSupLabel.Text = "Quantita";
            // 
            // SupportLabel
            // 
            SupportLabel.BackColor = Color.Transparent;
            SupportLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            SupportLabel.ForeColor = SystemColors.ActiveCaptionText;
            SupportLabel.Location = new Point(685, 105);
            SupportLabel.Name = "SupportLabel";
            SupportLabel.Size = new Size(195, 25);
            SupportLabel.TabIndex = 34;
            SupportLabel.Text = "Supporto";
            SupportLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // txtDataDisco
            // 
            txtDataDisco.Font = new Font("Courier New", 14.25F);
            txtDataDisco.Location = new Point(711, 402);
            txtDataDisco.Name = "txtDataDisco";
            txtDataDisco.ReadOnly = true;
            txtDataDisco.Size = new Size(106, 29);
            txtDataDisco.TabIndex = 36;
            // 
            // DataDiscoLabel
            // 
            DataDiscoLabel.AutoSize = true;
            DataDiscoLabel.BackColor = Color.Transparent;
            DataDiscoLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            DataDiscoLabel.ForeColor = SystemColors.ActiveCaptionText;
            DataDiscoLabel.Location = new Point(711, 374);
            DataDiscoLabel.Name = "DataDiscoLabel";
            DataDiscoLabel.Size = new Size(106, 25);
            DataDiscoLabel.TabIndex = 35;
            DataDiscoLabel.Text = "Data Disco";
            // 
            // txtDataUscita
            // 
            txtDataUscita.Font = new Font("Courier New", 14.25F);
            txtDataUscita.Location = new Point(823, 402);
            txtDataUscita.Name = "txtDataUscita";
            txtDataUscita.ReadOnly = true;
            txtDataUscita.Size = new Size(111, 29);
            txtDataUscita.TabIndex = 38;
            // 
            // DataUscitaLabel
            // 
            DataUscitaLabel.AutoSize = true;
            DataUscitaLabel.BackColor = Color.Transparent;
            DataUscitaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            DataUscitaLabel.ForeColor = SystemColors.ActiveCaptionText;
            DataUscitaLabel.Location = new Point(823, 374);
            DataUscitaLabel.Name = "DataUscitaLabel";
            DataUscitaLabel.Size = new Size(111, 25);
            DataUscitaLabel.TabIndex = 37;
            DataUscitaLabel.Text = "Data Uscita";
            // 
            // txtEsistenza
            // 
            txtEsistenza.Font = new Font("Courier New", 14.25F);
            txtEsistenza.Location = new Point(236, 460);
            txtEsistenza.Name = "txtEsistenza";
            txtEsistenza.ReadOnly = true;
            txtEsistenza.Size = new Size(76, 29);
            txtEsistenza.TabIndex = 40;
            // 
            // EsistenzaLabel
            // 
            EsistenzaLabel.AutoSize = true;
            EsistenzaLabel.BackColor = Color.Transparent;
            EsistenzaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            EsistenzaLabel.ForeColor = SystemColors.ActiveCaptionText;
            EsistenzaLabel.Location = new Point(127, 460);
            EsistenzaLabel.Name = "EsistenzaLabel";
            EsistenzaLabel.Size = new Size(91, 25);
            EsistenzaLabel.TabIndex = 39;
            EsistenzaLabel.Text = "Esistenza";
            // 
            // txtCliente
            // 
            txtCliente.Font = new Font("Courier New", 14.25F);
            txtCliente.Location = new Point(236, 512);
            txtCliente.Name = "txtCliente";
            txtCliente.ReadOnly = true;
            txtCliente.Size = new Size(76, 29);
            txtCliente.TabIndex = 42;
            // 
            // ClienteLabel
            // 
            ClienteLabel.AutoSize = true;
            ClienteLabel.BackColor = Color.Transparent;
            ClienteLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            ClienteLabel.ForeColor = SystemColors.ActiveCaptionText;
            ClienteLabel.Location = new Point(145, 512);
            ClienteLabel.Name = "ClienteLabel";
            ClienteLabel.Size = new Size(73, 25);
            ClienteLabel.TabIndex = 41;
            ClienteLabel.Text = "Cliente";
            // 
            // txtPrezzoVendita
            // 
            txtPrezzoVendita.Font = new Font("Courier New", 14.25F);
            txtPrezzoVendita.Location = new Point(236, 563);
            txtPrezzoVendita.Name = "txtPrezzoVendita";
            txtPrezzoVendita.ReadOnly = true;
            txtPrezzoVendita.Size = new Size(76, 29);
            txtPrezzoVendita.TabIndex = 44;
            // 
            // PrezzoVenditaLabel
            // 
            PrezzoVenditaLabel.AutoSize = true;
            PrezzoVenditaLabel.BackColor = Color.Transparent;
            PrezzoVenditaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            PrezzoVenditaLabel.ForeColor = SystemColors.ActiveCaptionText;
            PrezzoVenditaLabel.Location = new Point(118, 559);
            PrezzoVenditaLabel.Name = "PrezzoVenditaLabel";
            PrezzoVenditaLabel.Size = new Size(100, 50);
            PrezzoVenditaLabel.TabIndex = 43;
            PrezzoVenditaLabel.Text = "Prezzo\r\ndi vendita";
            // 
            // txtScorta
            // 
            txtScorta.Font = new Font("Courier New", 14.25F);
            txtScorta.Location = new Point(629, 563);
            txtScorta.Name = "txtScorta";
            txtScorta.ReadOnly = true;
            txtScorta.Size = new Size(76, 29);
            txtScorta.TabIndex = 50;
            // 
            // ScortaLabel
            // 
            ScortaLabel.AutoSize = true;
            ScortaLabel.BackColor = Color.Transparent;
            ScortaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            ScortaLabel.ForeColor = SystemColors.ActiveCaptionText;
            ScortaLabel.Location = new Point(547, 563);
            ScortaLabel.Name = "ScortaLabel";
            ScortaLabel.Size = new Size(70, 25);
            ScortaLabel.TabIndex = 49;
            ScortaLabel.Text = "Scorta";
            // 
            // txtIVA
            // 
            txtIVA.Font = new Font("Courier New", 14.25F);
            txtIVA.Location = new Point(629, 512);
            txtIVA.Name = "txtIVA";
            txtIVA.ReadOnly = true;
            txtIVA.Size = new Size(76, 29);
            txtIVA.TabIndex = 48;
            // 
            // IVALabel
            // 
            IVALabel.AutoSize = true;
            IVALabel.BackColor = Color.Transparent;
            IVALabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            IVALabel.ForeColor = SystemColors.ActiveCaptionText;
            IVALabel.Location = new Point(547, 512);
            IVALabel.Name = "IVALabel";
            IVALabel.Size = new Size(43, 25);
            IVALabel.TabIndex = 47;
            IVALabel.Text = "IVA";
            // 
            // txtPrezzoListino
            // 
            txtPrezzoListino.Font = new Font("Courier New", 14.25F);
            txtPrezzoListino.Location = new Point(629, 460);
            txtPrezzoListino.Name = "txtPrezzoListino";
            txtPrezzoListino.ReadOnly = true;
            txtPrezzoListino.Size = new Size(76, 29);
            txtPrezzoListino.TabIndex = 46;
            // 
            // PrezzoListinoLabel
            // 
            PrezzoListinoLabel.AutoSize = true;
            PrezzoListinoLabel.BackColor = Color.Transparent;
            PrezzoListinoLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            PrezzoListinoLabel.ForeColor = SystemColors.ActiveCaptionText;
            PrezzoListinoLabel.Location = new Point(547, 460);
            PrezzoListinoLabel.Name = "PrezzoListinoLabel";
            PrezzoListinoLabel.Size = new Size(72, 50);
            PrezzoListinoLabel.TabIndex = 45;
            PrezzoListinoLabel.Text = "Prezzo\r\nListino";
            // 
            // txtGenere
            // 
            txtGenere.Font = new Font("Courier New", 14.25F);
            txtGenere.Location = new Point(629, 402);
            txtGenere.Name = "txtGenere";
            txtGenere.ReadOnly = true;
            txtGenere.Size = new Size(76, 29);
            txtGenere.TabIndex = 52;
            // 
            // GenereLabel
            // 
            GenereLabel.AutoSize = true;
            GenereLabel.BackColor = Color.Transparent;
            GenereLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            GenereLabel.ForeColor = SystemColors.ActiveCaptionText;
            GenereLabel.Location = new Point(629, 374);
            GenereLabel.Name = "GenereLabel";
            GenereLabel.Size = new Size(76, 25);
            GenereLabel.TabIndex = 51;
            GenereLabel.Text = "Genere";
            // 
            // RecArticoloForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(1058, 719);
            Controls.Add(txtGenere);
            Controls.Add(GenereLabel);
            Controls.Add(txtScorta);
            Controls.Add(ScortaLabel);
            Controls.Add(txtIVA);
            Controls.Add(IVALabel);
            Controls.Add(txtPrezzoListino);
            Controls.Add(PrezzoListinoLabel);
            Controls.Add(txtPrezzoVendita);
            Controls.Add(PrezzoVenditaLabel);
            Controls.Add(txtCliente);
            Controls.Add(ClienteLabel);
            Controls.Add(txtEsistenza);
            Controls.Add(EsistenzaLabel);
            Controls.Add(txtDataUscita);
            Controls.Add(DataUscitaLabel);
            Controls.Add(txtDataDisco);
            Controls.Add(DataDiscoLabel);
            Controls.Add(SupportLabel);
            Controls.Add(QuantitaSupLabel);
            Controls.Add(TipoLabel);
            Controls.Add(txtTipo);
            Controls.Add(txtQuantitaSupporti);
            Controls.Add(txtCodiceBarre);
            Controls.Add(CodiceLabel);
            Controls.Add(DistribuzioneBox);
            Controls.Add(DistribuzioneLabel);
            Controls.Add(TitoloBox);
            Controls.Add(TitoloLabel);
            Controls.Add(txtCollocazione);
            Controls.Add(CollocazioneLabel);
            Controls.Add(AutoreBox);
            Controls.Add(AutoreLabel);
            Controls.Add(EsecutoreBox);
            Controls.Add(EsecutoreLabel);
            Controls.Add(SiglaBox);
            Controls.Add(SiglaLabel);
            Controls.Add(MarcaBox);
            Controls.Add(MarcaLabel);
            Controls.Add(ConfermaButton);
            Controls.Add(AnnullaButton);
            Controls.Add(TitoloForm);
            KeyPreview = true;
            Name = "RecArticoloForm";
            Text = "RecArticoloForm";
            WindowState = FormWindowState.Maximized;
            Load += RecArticoloForm_Load;
            KeyDown += RecArticoloForm_KeyDown;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label TitoloForm;
        private Button AnnullaButton;
        private Button ConfermaButton;
        private TextBox DistribuzioneBox;
        private Label DistribuzioneLabel;
        private TextBox TitoloBox;
        private Label TitoloLabel;
        private TextBox txtCollocazione;
        private Label CollocazioneLabel;
        private TextBox AutoreBox;
        private Label AutoreLabel;
        private TextBox EsecutoreBox;
        private Label EsecutoreLabel;
        private TextBox SiglaBox;
        private Label SiglaLabel;
        private TextBox MarcaBox;
        private Label MarcaLabel;
        private TextBox txtCodiceBarre;
        private Label CodiceLabel;
        private TextBox txtQuantitaSupporti;
        private TextBox txtTipo;
        private Label TipoLabel;
        private Label QuantitaSupLabel;
        private Label SupportLabel;
        private TextBox txtDataDisco;
        private Label DataDiscoLabel;
        private TextBox txtDataUscita;
        private Label DataUscitaLabel;
        private TextBox txtEsistenza;
        private Label EsistenzaLabel;
        private TextBox txtCliente;
        private Label ClienteLabel;
        private TextBox txtPrezzoVendita;
        private Label PrezzoVenditaLabel;
        private TextBox txtScorta;
        private Label ScortaLabel;
        private TextBox txtIVA;
        private Label IVALabel;
        private TextBox txtPrezzoListino;
        private Label PrezzoListinoLabel;
        private TextBox txtGenere;
        private Label GenereLabel;
    }
}