namespace Discotec2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            nuovoToolStripMenuItem = new ToolStripMenuItem();
            dettaglioToolStripMenuItem = new ToolStripMenuItem();
            modificaToolStripMenuItem = new ToolStripMenuItem();
            eliminaToolStripMenuItem = new ToolStripMenuItem();
            nuovoToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { nuovoToolStripMenuItem, dettaglioToolStripMenuItem, modificaToolStripMenuItem, eliminaToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // nuovoToolStripMenuItem
            // 
            nuovoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nuovoToolStripMenuItem1 });
            nuovoToolStripMenuItem.Name = "nuovoToolStripMenuItem";
            nuovoToolStripMenuItem.Size = new Size(55, 20);
            nuovoToolStripMenuItem.Text = "&Nuovo";
            // 
            // dettaglioToolStripMenuItem
            // 
            dettaglioToolStripMenuItem.Name = "dettaglioToolStripMenuItem";
            dettaglioToolStripMenuItem.Size = new Size(67, 20);
            dettaglioToolStripMenuItem.Text = "&Dettaglio";
            // 
            // modificaToolStripMenuItem
            // 
            modificaToolStripMenuItem.Name = "modificaToolStripMenuItem";
            modificaToolStripMenuItem.Size = new Size(66, 20);
            modificaToolStripMenuItem.Text = "&Modifica";
            // 
            // eliminaToolStripMenuItem
            // 
            eliminaToolStripMenuItem.Name = "eliminaToolStripMenuItem";
            eliminaToolStripMenuItem.Size = new Size(58, 20);
            eliminaToolStripMenuItem.Text = "&Elimina";
            // 
            // nuovoToolStripMenuItem1
            // 
            nuovoToolStripMenuItem1.Name = "nuovoToolStripMenuItem1";
            nuovoToolStripMenuItem1.Size = new Size(110, 22);
            nuovoToolStripMenuItem1.Text = "&Nuovo";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip1;
        private ToolStripMenuItem nuovoToolStripMenuItem;
        private ToolStripMenuItem dettaglioToolStripMenuItem;
        private ToolStripMenuItem modificaToolStripMenuItem;
        private ToolStripMenuItem eliminaToolStripMenuItem;
        private ToolStripMenuItem nuovoToolStripMenuItem1;
    }
}
