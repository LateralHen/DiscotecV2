namespace Discotec2.Forms
{
    partial class RicercaSingolaForm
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
            CampoLabel = new Label();
            CampoBox = new TextBox();
            ConfermaRicercaButton = new Button();
            AnnullaRicercaButton = new Button();
            SuspendLayout();
            // 
            // CampoLabel
            // 
            CampoLabel.AutoSize = true;
            CampoLabel.BackColor = Color.Teal;
            CampoLabel.Font = new Font("Segoe UI", 11F);
            CampoLabel.ForeColor = SystemColors.ButtonHighlight;
            CampoLabel.Location = new Point(12, 55);
            CampoLabel.Name = "CampoLabel";
            CampoLabel.Size = new Size(50, 20);
            CampoLabel.TabIndex = 0;
            CampoLabel.Text = "label1";
            // 
            // CampoBox
            // 
            CampoBox.Font = new Font("Segoe UI", 11F);
            CampoBox.Location = new Point(12, 78);
            CampoBox.Name = "CampoBox";
            CampoBox.Size = new Size(310, 27);
            CampoBox.TabIndex = 1;
            CampoBox.KeyDown += CampoBox_KeyDown;
            // 
            // ConfermaRicercaButton
            // 
            ConfermaRicercaButton.BackColor = SystemColors.ControlDark;
            ConfermaRicercaButton.Font = new Font("Segoe UI", 11F);
            ConfermaRicercaButton.Location = new Point(12, 114);
            ConfermaRicercaButton.Name = "ConfermaRicercaButton";
            ConfermaRicercaButton.Size = new Size(100, 35);
            ConfermaRicercaButton.TabIndex = 2;
            ConfermaRicercaButton.Text = "Conferma";
            ConfermaRicercaButton.UseVisualStyleBackColor = false;
            ConfermaRicercaButton.Click += Conferma_Click;
            // 
            // AnnullaRicercaButton
            // 
            AnnullaRicercaButton.BackColor = SystemColors.ControlDark;
            AnnullaRicercaButton.Font = new Font("Segoe UI", 11F);
            AnnullaRicercaButton.Location = new Point(118, 114);
            AnnullaRicercaButton.Name = "AnnullaRicercaButton";
            AnnullaRicercaButton.Size = new Size(100, 35);
            AnnullaRicercaButton.TabIndex = 3;
            AnnullaRicercaButton.Text = "Annulla";
            AnnullaRicercaButton.UseVisualStyleBackColor = false;
            AnnullaRicercaButton.Click += Annulla_Click;
            // 
            // RicercaSingolaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            ClientSize = new Size(384, 161);
            Controls.Add(AnnullaRicercaButton);
            Controls.Add(ConfermaRicercaButton);
            Controls.Add(CampoBox);
            Controls.Add(CampoLabel);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "RicercaSingolaForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "RicercaSingolaForm";
            Load += RicercaSingolaForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CampoLabel;
        private TextBox CampoBox;
        private Button ConfermaRicercaButton;
        private Button AnnullaRicercaButton;
    }
}