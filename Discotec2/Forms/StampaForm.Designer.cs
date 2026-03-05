namespace Discotec2.Forms
{
    partial class StampaForm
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
            AnnullaStampaButton = new Button();
            ConfermaStampaButton = new Button();
            CampoBox = new TextBox();
            CampoLabel = new Label();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            SuspendLayout();
            // 
            // AnnullaStampaButton
            // 
            AnnullaStampaButton.BackColor = SystemColors.ControlDark;
            AnnullaStampaButton.Font = new Font("Segoe UI", 11F);
            AnnullaStampaButton.Location = new Point(118, 114);
            AnnullaStampaButton.Name = "AnnullaStampaButton";
            AnnullaStampaButton.Size = new Size(100, 35);
            AnnullaStampaButton.TabIndex = 7;
            AnnullaStampaButton.Text = "Annulla";
            AnnullaStampaButton.UseVisualStyleBackColor = false;
            AnnullaStampaButton.Click += AnnullaStampaButton_Click;
            // 
            // ConfermaStampaButton
            // 
            ConfermaStampaButton.BackColor = SystemColors.ControlDark;
            ConfermaStampaButton.Font = new Font("Segoe UI", 11F);
            ConfermaStampaButton.Location = new Point(12, 114);
            ConfermaStampaButton.Name = "ConfermaStampaButton";
            ConfermaStampaButton.Size = new Size(100, 35);
            ConfermaStampaButton.TabIndex = 6;
            ConfermaStampaButton.Text = "Conferma";
            ConfermaStampaButton.UseVisualStyleBackColor = false;
            ConfermaStampaButton.Click += ConfermaStampaButton_Click;
            // 
            // CampoBox
            // 
            CampoBox.Font = new Font("Segoe UI", 11F);
            CampoBox.Location = new Point(37, 56);
            CampoBox.Name = "CampoBox";
            CampoBox.Size = new Size(310, 27);
            CampoBox.TabIndex = 5;
            CampoBox.KeyDown += CampoBox_KeyDown;
            // 
            // CampoLabel
            // 
            CampoLabel.AutoSize = true;
            CampoLabel.BackColor = Color.Teal;
            CampoLabel.Font = new Font("Segoe UI", 11F);
            CampoLabel.ForeColor = SystemColors.ButtonHighlight;
            CampoLabel.Location = new Point(37, 33);
            CampoLabel.Name = "CampoLabel";
            CampoLabel.Size = new Size(50, 20);
            CampoLabel.TabIndex = 4;
            CampoLabel.Text = "label1";
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // StampaForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 161);
            Controls.Add(AnnullaStampaButton);
            Controls.Add(ConfermaStampaButton);
            Controls.Add(CampoBox);
            Controls.Add(CampoLabel);
            Name = "StampaForm";
            Text = "StampaForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button AnnullaStampaButton;
        private Button ConfermaStampaButton;
        private TextBox CampoBox;
        private Label CampoLabel;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}