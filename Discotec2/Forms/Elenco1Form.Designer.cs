namespace Discotec2.Forms
{
    partial class Elenco1Form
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
            nuovoToolStripMenuItem = new ToolStripMenuItem();
            DettaglioToolStripMenuItem = new ToolStripMenuItem();
            modificaToolStripMenuItem = new ToolStripMenuItem();
            eliminaToolStripMenuItem = new ToolStripMenuItem();
            stampaToolStripMenuItem = new ToolStripMenuItem();
            cercaToolStripMenuItem = new ToolStripMenuItem();
            successiviToolStripMenuItem = new ToolStripMenuItem();
            precedentiToolStripMenuItem = new ToolStripMenuItem();
            fineToolStripMenuItem = new ToolStripMenuItem();
            dgvArticoli = new DataGridView();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticoli).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Font = new Font("Segoe UI", 11F);
            menuStrip1.Items.AddRange(new ToolStripItem[] { nuovoToolStripMenuItem, DettaglioToolStripMenuItem, modificaToolStripMenuItem, eliminaToolStripMenuItem, stampaToolStripMenuItem, cercaToolStripMenuItem, successiviToolStripMenuItem, precedentiToolStripMenuItem, fineToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // nuovoToolStripMenuItem
            // 
            nuovoToolStripMenuItem.Name = "nuovoToolStripMenuItem";
            nuovoToolStripMenuItem.Size = new Size(65, 24);
            nuovoToolStripMenuItem.Text = "Nuovo";
            nuovoToolStripMenuItem.Click += nuovoToolStripMenuItem_Click;
            // 
            // DettaglioToolStripMenuItem
            // 
            DettaglioToolStripMenuItem.Name = "DettaglioToolStripMenuItem";
            DettaglioToolStripMenuItem.Size = new Size(84, 24);
            DettaglioToolStripMenuItem.Text = "Dettaglio";
            DettaglioToolStripMenuItem.Click += DettaglioToolStripMenuItem_Click;
            // 
            // modificaToolStripMenuItem
            // 
            modificaToolStripMenuItem.Name = "modificaToolStripMenuItem";
            modificaToolStripMenuItem.Size = new Size(80, 24);
            modificaToolStripMenuItem.Text = "Modifica";
            modificaToolStripMenuItem.Click += modificaToolStripMenuItem_Click;
            // 
            // eliminaToolStripMenuItem
            // 
            eliminaToolStripMenuItem.Name = "eliminaToolStripMenuItem";
            eliminaToolStripMenuItem.Size = new Size(70, 24);
            eliminaToolStripMenuItem.Text = "Elimina";
            // 
            // stampaToolStripMenuItem
            // 
            stampaToolStripMenuItem.Name = "stampaToolStripMenuItem";
            stampaToolStripMenuItem.Size = new Size(72, 24);
            stampaToolStripMenuItem.Text = "Stampa";
            stampaToolStripMenuItem.Click += stampaToolStripMenuItem_Click;
            // 
            // cercaToolStripMenuItem
            // 
            cercaToolStripMenuItem.Name = "cercaToolStripMenuItem";
            cercaToolStripMenuItem.Size = new Size(58, 24);
            cercaToolStripMenuItem.Text = "Cerca";
            // 
            // successiviToolStripMenuItem
            // 
            successiviToolStripMenuItem.Name = "successiviToolStripMenuItem";
            successiviToolStripMenuItem.Size = new Size(86, 24);
            successiviToolStripMenuItem.Text = "Successivi";
            // 
            // precedentiToolStripMenuItem
            // 
            precedentiToolStripMenuItem.Name = "precedentiToolStripMenuItem";
            precedentiToolStripMenuItem.Size = new Size(91, 24);
            precedentiToolStripMenuItem.Text = "Precedenti";
            // 
            // fineToolStripMenuItem
            // 
            fineToolStripMenuItem.Name = "fineToolStripMenuItem";
            fineToolStripMenuItem.Size = new Size(48, 24);
            fineToolStripMenuItem.Text = "Fine";
            fineToolStripMenuItem.Click += fineToolStripMenuItem_Click;
            // 
            // dgvArticoli
            // 
            dgvArticoli.AllowUserToAddRows = false;
            dgvArticoli.AllowUserToDeleteRows = false;
            dgvArticoli.AllowUserToResizeRows = false;
            dgvArticoli.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArticoli.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvArticoli.Dock = DockStyle.Fill;
            dgvArticoli.Location = new Point(0, 28);
            dgvArticoli.Name = "dgvArticoli";
            dgvArticoli.ReadOnly = true;
            dgvArticoli.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArticoli.Size = new Size(800, 422);
            dgvArticoli.TabIndex = 1;
            dgvArticoli.CellDoubleClick += dgvArticoli_CellDoubleClick;
            dgvArticoli.CellFormatting += dgvArticoli_CellFormatting;
            dgvArticoli.KeyDown += dgvArticoli_KeyDown;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // Elenco1Form
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(dgvArticoli);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Elenco1Form";
            Text = "Elenco1Form";
            WindowState = FormWindowState.Maximized;
            Load += Elenco1Form_Load;
            KeyDown += Elenco1Form_KeyDown;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticoli).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem nuovoToolStripMenuItem;
        private DataGridView dgvArticoli;
        private ToolStripMenuItem DettaglioToolStripMenuItem;
        private ToolStripMenuItem modificaToolStripMenuItem;
        private ToolStripMenuItem eliminaToolStripMenuItem;
        private ToolStripMenuItem stampaToolStripMenuItem;
        private ToolStripMenuItem cercaToolStripMenuItem;
        private ToolStripMenuItem successiviToolStripMenuItem;
        private ToolStripMenuItem precedentiToolStripMenuItem;
        private ToolStripMenuItem fineToolStripMenuItem;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}