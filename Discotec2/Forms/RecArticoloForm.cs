using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class RecArticoloForm : Form
    {
        public RecArticoloForm()
        {
            InitializeComponent();
        }

        private void AnnullaButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        
    }
}
