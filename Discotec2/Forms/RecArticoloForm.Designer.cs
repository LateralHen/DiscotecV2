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
            label1 = new Label();
            AnnullaButton = new Button();
            ConfermaButton = new Button();
            DistribuzioneBox = new TextBox();
            DistribuzioneLabel = new Label();
            TitoloBox = new TextBox();
            TitoloLabel = new Label();
            GenereBox = new TextBox();
            GenereLabel = new Label();
            AutoreBox = new TextBox();
            AutoreLabel = new Label();
            EsecutoreBox = new TextBox();
            EsecutoreLabel = new Label();
            SiglaBox = new TextBox();
            SiglaLabel = new Label();
            MarcaBox = new TextBox();
            MarcaLabel = new Label();
            textBox1 = new TextBox();
            label2 = new Label();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            TipoLabel = new Label();
            QuantitaSupLabel = new Label();
            SupportLabel = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            textBox5 = new TextBox();
            label7 = new Label();
            textBox6 = new TextBox();
            label8 = new Label();
            textBox7 = new TextBox();
            label9 = new Label();
            textBox8 = new TextBox();
            label10 = new Label();
            textBox9 = new TextBox();
            label11 = new Label();
            textBox10 = new TextBox();
            label12 = new Label();
            textBox11 = new TextBox();
            label13 = new Label();
            textBox12 = new TextBox();
            label14 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.Navy;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 16F);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(1058, 34);
            label1.TabIndex = 0;
            label1.Text = "Dettagli Codice";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // AnnullaButton
            // 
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
            ConfermaButton.Location = new Point(304, 630);
            ConfermaButton.Name = "ConfermaButton";
            ConfermaButton.Size = new Size(120, 45);
            ConfermaButton.TabIndex = 2;
            ConfermaButton.Text = "Conferma";
            ConfermaButton.UseVisualStyleBackColor = true;
            ConfermaButton.Visible = false;
            // 
            // DistribuzioneBox
            // 
            DistribuzioneBox.Font = new Font("Segoe UI", 14F);
            DistribuzioneBox.Location = new Point(56, 402);
            DistribuzioneBox.Name = "DistribuzioneBox";
            DistribuzioneBox.Size = new Size(256, 32);
            DistribuzioneBox.TabIndex = 27;
            // 
            // DistribuzioneLabel
            // 
            DistribuzioneLabel.AutoSize = true;
            DistribuzioneLabel.BackColor = Color.Teal;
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
            TitoloBox.Font = new Font("Segoe UI", 14F);
            TitoloBox.Location = new Point(56, 317);
            TitoloBox.Name = "TitoloBox";
            TitoloBox.Size = new Size(824, 32);
            TitoloBox.TabIndex = 25;
            // 
            // TitoloLabel
            // 
            TitoloLabel.AutoSize = true;
            TitoloLabel.BackColor = Color.Teal;
            TitoloLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            TitoloLabel.ForeColor = SystemColors.ActiveCaptionText;
            TitoloLabel.Location = new Point(56, 289);
            TitoloLabel.Name = "TitoloLabel";
            TitoloLabel.Size = new Size(64, 25);
            TitoloLabel.TabIndex = 24;
            TitoloLabel.Text = "Titolo";
            // 
            // GenereBox
            // 
            GenereBox.Font = new Font("Segoe UI", 14F);
            GenereBox.Location = new Point(348, 402);
            GenereBox.Name = "GenereBox";
            GenereBox.Size = new Size(76, 32);
            GenereBox.TabIndex = 23;
            // 
            // GenereLabel
            // 
            GenereLabel.AutoSize = true;
            GenereLabel.BackColor = Color.Teal;
            GenereLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            GenereLabel.ForeColor = SystemColors.ActiveCaptionText;
            GenereLabel.Location = new Point(348, 374);
            GenereLabel.Name = "GenereLabel";
            GenereLabel.Size = new Size(125, 25);
            GenereLabel.TabIndex = 22;
            GenereLabel.Text = "Collocazione";
            // 
            // AutoreBox
            // 
            AutoreBox.Font = new Font("Segoe UI", 14F);
            AutoreBox.Location = new Point(56, 247);
            AutoreBox.Name = "AutoreBox";
            AutoreBox.Size = new Size(413, 32);
            AutoreBox.TabIndex = 21;
            // 
            // AutoreLabel
            // 
            AutoreLabel.AutoSize = true;
            AutoreLabel.BackColor = SystemColors.Highlight;
            AutoreLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            AutoreLabel.ForeColor = SystemColors.Control;
            AutoreLabel.Location = new Point(56, 219);
            AutoreLabel.Name = "AutoreLabel";
            AutoreLabel.Size = new Size(74, 25);
            AutoreLabel.TabIndex = 20;
            AutoreLabel.Text = "Autore";
            // 
            // EsecutoreBox
            // 
            EsecutoreBox.Font = new Font("Segoe UI", 14F);
            EsecutoreBox.Location = new Point(498, 247);
            EsecutoreBox.Name = "EsecutoreBox";
            EsecutoreBox.Size = new Size(382, 32);
            EsecutoreBox.TabIndex = 19;
            // 
            // EsecutoreLabel
            // 
            EsecutoreLabel.AutoSize = true;
            EsecutoreLabel.BackColor = Color.Teal;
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
            SiglaBox.Font = new Font("Segoe UI", 14F);
            SiglaBox.Location = new Point(414, 173);
            SiglaBox.Name = "SiglaBox";
            SiglaBox.Size = new Size(167, 32);
            SiglaBox.TabIndex = 17;
            // 
            // SiglaLabel
            // 
            SiglaLabel.AutoSize = true;
            SiglaLabel.BackColor = Color.Teal;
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
            MarcaBox.Font = new Font("Segoe UI", 14F);
            MarcaBox.Location = new Point(56, 173);
            MarcaBox.Name = "MarcaBox";
            MarcaBox.Size = new Size(331, 32);
            MarcaBox.TabIndex = 15;
            // 
            // MarcaLabel
            // 
            MarcaLabel.AutoSize = true;
            MarcaLabel.BackColor = Color.Teal;
            MarcaLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            MarcaLabel.ForeColor = SystemColors.ActiveCaptionText;
            MarcaLabel.Location = new Point(56, 145);
            MarcaLabel.Name = "MarcaLabel";
            MarcaLabel.Size = new Size(67, 25);
            MarcaLabel.TabIndex = 14;
            MarcaLabel.Text = "Marca";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 14F);
            textBox1.Location = new Point(207, 73);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(226, 32);
            textBox1.TabIndex = 29;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Teal;
            label2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(56, 73);
            label2.Name = "label2";
            label2.Size = new Size(140, 25);
            label2.TabIndex = 28;
            label2.Text = "Codice a barre";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 14F);
            textBox2.Location = new Point(804, 173);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(76, 32);
            textBox2.TabIndex = 30;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 14F);
            textBox3.Location = new Point(685, 173);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(76, 32);
            textBox3.TabIndex = 31;
            // 
            // TipoLabel
            // 
            TipoLabel.AutoSize = true;
            TipoLabel.BackColor = Color.Teal;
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
            QuantitaSupLabel.BackColor = Color.Teal;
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
            SupportLabel.BackColor = Color.Teal;
            SupportLabel.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            SupportLabel.ForeColor = SystemColors.ActiveCaptionText;
            SupportLabel.Location = new Point(685, 105);
            SupportLabel.Name = "SupportLabel";
            SupportLabel.Size = new Size(195, 25);
            SupportLabel.TabIndex = 34;
            SupportLabel.Text = "Supporto";
            SupportLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // textBox4
            // 
            textBox4.Font = new Font("Segoe UI", 14F);
            textBox4.Location = new Point(711, 402);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(106, 32);
            textBox4.TabIndex = 36;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Teal;
            label6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label6.ForeColor = SystemColors.ActiveCaptionText;
            label6.Location = new Point(711, 374);
            label6.Name = "label6";
            label6.Size = new Size(106, 25);
            label6.TabIndex = 35;
            label6.Text = "Data Disco";
            // 
            // textBox5
            // 
            textBox5.Font = new Font("Segoe UI", 14F);
            textBox5.Location = new Point(823, 402);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(111, 32);
            textBox5.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = Color.Teal;
            label7.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label7.ForeColor = SystemColors.ActiveCaptionText;
            label7.Location = new Point(823, 374);
            label7.Name = "label7";
            label7.Size = new Size(111, 25);
            label7.TabIndex = 37;
            label7.Text = "Data Uscita";
            // 
            // textBox6
            // 
            textBox6.Font = new Font("Segoe UI", 14F);
            textBox6.Location = new Point(138, 467);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(76, 32);
            textBox6.TabIndex = 40;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Teal;
            label8.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label8.ForeColor = SystemColors.ActiveCaptionText;
            label8.Location = new Point(56, 467);
            label8.Name = "label8";
            label8.Size = new Size(91, 25);
            label8.TabIndex = 39;
            label8.Text = "Esistenza";
            // 
            // textBox7
            // 
            textBox7.Font = new Font("Segoe UI", 14F);
            textBox7.Location = new Point(138, 519);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(76, 32);
            textBox7.TabIndex = 42;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BackColor = Color.Teal;
            label9.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(56, 519);
            label9.Name = "label9";
            label9.Size = new Size(73, 25);
            label9.TabIndex = 41;
            label9.Text = "Cliente";
            // 
            // textBox8
            // 
            textBox8.Font = new Font("Segoe UI", 14F);
            textBox8.Location = new Point(138, 570);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(76, 32);
            textBox8.TabIndex = 44;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BackColor = Color.Teal;
            label10.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(32, 566);
            label10.Name = "label10";
            label10.Size = new Size(100, 50);
            label10.TabIndex = 43;
            label10.Text = "Prezzo\r\ndi vendita";
            // 
            // textBox9
            // 
            textBox9.Font = new Font("Segoe UI", 14F);
            textBox9.Location = new Point(629, 563);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(76, 32);
            textBox9.TabIndex = 50;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BackColor = Color.Teal;
            label11.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(547, 563);
            label11.Name = "label11";
            label11.Size = new Size(70, 25);
            label11.TabIndex = 49;
            label11.Text = "Scorta";
            // 
            // textBox10
            // 
            textBox10.Font = new Font("Segoe UI", 14F);
            textBox10.Location = new Point(629, 512);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(76, 32);
            textBox10.TabIndex = 48;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.BackColor = Color.Teal;
            label12.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label12.ForeColor = SystemColors.ActiveCaptionText;
            label12.Location = new Point(547, 512);
            label12.Name = "label12";
            label12.Size = new Size(43, 25);
            label12.TabIndex = 47;
            label12.Text = "IVA";
            // 
            // textBox11
            // 
            textBox11.Font = new Font("Segoe UI", 14F);
            textBox11.Location = new Point(629, 460);
            textBox11.Name = "textBox11";
            textBox11.Size = new Size(76, 32);
            textBox11.TabIndex = 46;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.BackColor = Color.Teal;
            label13.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label13.ForeColor = SystemColors.ActiveCaptionText;
            label13.Location = new Point(547, 460);
            label13.Name = "label13";
            label13.Size = new Size(72, 50);
            label13.TabIndex = 45;
            label13.Text = "Prezzo\r\nListino";
            // 
            // textBox12
            // 
            textBox12.Font = new Font("Segoe UI", 14F);
            textBox12.Location = new Point(629, 402);
            textBox12.Name = "textBox12";
            textBox12.Size = new Size(76, 32);
            textBox12.TabIndex = 52;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.BackColor = Color.Teal;
            label14.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            label14.ForeColor = SystemColors.ActiveCaptionText;
            label14.Location = new Point(629, 374);
            label14.Name = "label14";
            label14.Size = new Size(76, 25);
            label14.TabIndex = 51;
            label14.Text = "Genere";
            // 
            // RecArticoloForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Teal;
            ClientSize = new Size(1058, 719);
            Controls.Add(textBox12);
            Controls.Add(label14);
            Controls.Add(textBox9);
            Controls.Add(label11);
            Controls.Add(textBox10);
            Controls.Add(label12);
            Controls.Add(textBox11);
            Controls.Add(label13);
            Controls.Add(textBox8);
            Controls.Add(label10);
            Controls.Add(textBox7);
            Controls.Add(label9);
            Controls.Add(textBox6);
            Controls.Add(label8);
            Controls.Add(textBox5);
            Controls.Add(label7);
            Controls.Add(textBox4);
            Controls.Add(label6);
            Controls.Add(SupportLabel);
            Controls.Add(QuantitaSupLabel);
            Controls.Add(TipoLabel);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(DistribuzioneBox);
            Controls.Add(DistribuzioneLabel);
            Controls.Add(TitoloBox);
            Controls.Add(TitoloLabel);
            Controls.Add(GenereBox);
            Controls.Add(GenereLabel);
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
            Controls.Add(label1);
            Name = "RecArticoloForm";
            Text = "RecArticoloForm";
            WindowState = FormWindowState.Maximized;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button AnnullaButton;
        private Button ConfermaButton;
        private TextBox DistribuzioneBox;
        private Label DistribuzioneLabel;
        private TextBox TitoloBox;
        private Label TitoloLabel;
        private TextBox GenereBox;
        private Label GenereLabel;
        private TextBox AutoreBox;
        private Label AutoreLabel;
        private TextBox EsecutoreBox;
        private Label EsecutoreLabel;
        private TextBox SiglaBox;
        private Label SiglaLabel;
        private TextBox MarcaBox;
        private Label MarcaLabel;
        private TextBox textBox1;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox3;
        private Label TipoLabel;
        private Label QuantitaSupLabel;
        private Label SupportLabel;
        private TextBox textBox4;
        private Label label6;
        private TextBox textBox5;
        private Label label7;
        private TextBox textBox6;
        private Label label8;
        private TextBox textBox7;
        private Label label9;
        private TextBox textBox8;
        private Label label10;
        private TextBox textBox9;
        private Label label11;
        private TextBox textBox10;
        private Label label12;
        private TextBox textBox11;
        private Label label13;
        private TextBox textBox12;
        private Label label14;
    }
}