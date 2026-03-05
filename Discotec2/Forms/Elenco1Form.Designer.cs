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
            dEToolStripMenuItem = new ToolStripMenuItem();
            modificaToolStripMenuItem = new ToolStripMenuItem();
            eliminaToolStripMenuItem = new ToolStripMenuItem();
            stampaToolStripMenuItem = new ToolStripMenuItem();
            cercaToolStripMenuItem = new ToolStripMenuItem();
            successiviToolStripMenuItem = new ToolStripMenuItem();
            precedentiToolStripMenuItem = new ToolStripMenuItem();
            fineToolStripMenuItem = new ToolStripMenuItem();
            dgvArticoli = new DataGridView();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvArticoli).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { nuovoToolStripMenuItem, dEToolStripMenuItem, modificaToolStripMenuItem, eliminaToolStripMenuItem, stampaToolStripMenuItem, cercaToolStripMenuItem, successiviToolStripMenuItem, precedentiToolStripMenuItem, fineToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // nuovoToolStripMenuItem
            // 
            nuovoToolStripMenuItem.Name = "nuovoToolStripMenuItem";
            nuovoToolStripMenuItem.Size = new Size(55, 20);
            nuovoToolStripMenuItem.Text = "Nuovo";
            nuovoToolStripMenuItem.Click += nuovoToolStripMenuItem_Click;
            // 
            // dEToolStripMenuItem
            // 
            dEToolStripMenuItem.Name = "dEToolStripMenuItem";
            dEToolStripMenuItem.Size = new Size(67, 20);
            dEToolStripMenuItem.Text = "Dettaglio";
            // 
            // modificaToolStripMenuItem
            // 
            modificaToolStripMenuItem.Name = "modificaToolStripMenuItem";
            modificaToolStripMenuItem.Size = new Size(66, 20);
            modificaToolStripMenuItem.Text = "Modifica";
            modificaToolStripMenuItem.Click += modificaToolStripMenuItem_Click;
            // 
            // eliminaToolStripMenuItem
            // 
            eliminaToolStripMenuItem.Name = "eliminaToolStripMenuItem";
            eliminaToolStripMenuItem.Size = new Size(58, 20);
            eliminaToolStripMenuItem.Text = "Elimina";
            // 
            // stampaToolStripMenuItem
            // 
            stampaToolStripMenuItem.Name = "stampaToolStripMenuItem";
            stampaToolStripMenuItem.Size = new Size(59, 20);
            stampaToolStripMenuItem.Text = "Stampa";
            // 
            // cercaToolStripMenuItem
            // 
            cercaToolStripMenuItem.Name = "cercaToolStripMenuItem";
            cercaToolStripMenuItem.Size = new Size(49, 20);
            cercaToolStripMenuItem.Text = "Cerca";
            // 
            // successiviToolStripMenuItem
            // 
            successiviToolStripMenuItem.Name = "successiviToolStripMenuItem";
            successiviToolStripMenuItem.Size = new Size(72, 20);
            successiviToolStripMenuItem.Text = "Successivi";
            // 
            // precedentiToolStripMenuItem
            // 
            precedentiToolStripMenuItem.Name = "precedentiToolStripMenuItem";
            precedentiToolStripMenuItem.Size = new Size(75, 20);
            precedentiToolStripMenuItem.Text = "Precedenti";
            // 
            // fineToolStripMenuItem
            // 
            fineToolStripMenuItem.Name = "fineToolStripMenuItem";
            fineToolStripMenuItem.Size = new Size(41, 20);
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
            dgvArticoli.Location = new Point(0, 24);
            dgvArticoli.Name = "dgvArticoli";
            dgvArticoli.ReadOnly = true;
            dgvArticoli.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArticoli.Size = new Size(800, 426);
            dgvArticoli.TabIndex = 1;
            dgvArticoli.CellDoubleClick += dgvArticoli_CellDoubleClick;
            dgvArticoli.KeyDown += dgvArticoli_KeyDown;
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
        private ToolStripMenuItem dEToolStripMenuItem;
        private ToolStripMenuItem modificaToolStripMenuItem;
        private ToolStripMenuItem eliminaToolStripMenuItem;
        private ToolStripMenuItem stampaToolStripMenuItem;
        private ToolStripMenuItem cercaToolStripMenuItem;
        private ToolStripMenuItem successiviToolStripMenuItem;
        private ToolStripMenuItem precedentiToolStripMenuItem;
        private ToolStripMenuItem fineToolStripMenuItem;
    }
}