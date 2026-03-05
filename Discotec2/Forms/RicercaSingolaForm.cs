using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class RicercaSingolaForm : Form
    {
        public RicercaSingolaForm(string CampoRicerca)
        {
            InitializeComponent();

            CampoLabel.Text = CampoRicerca;
            this.Text = $"Ricerca per {CampoRicerca}";
            CampoBox.Focus();


        }

        private void Annulla_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Conferma_Click(object sender, EventArgs e)
        {
            string valore = CampoBox.Text.Trim();

            // Se l'utente non ha scritto nulla, non facciamo nulla
            if (string.IsNullOrEmpty(valore)) return;

            // Creiamo l'oggetto articolo "filtro"
            Articolo articoloFiltro = new Articolo();

            // Capiamo cosa stiamo cercando in base alla Label
            string tipo = CampoLabel.Text;

            switch (tipo)
            {
                case "Marca": articoloFiltro.Marca = valore; break;
                case "Sigla": articoloFiltro.Sigla = valore; break;
                case "Autore": articoloFiltro.Autore = valore; break;
                case "Esecutore": articoloFiltro.Esecutore = valore; break;
                case "Titolo": articoloFiltro.Titolo = valore; break;
                case "Genere": articoloFiltro.Genere = valore; break;
                case "Distribuzione": articoloFiltro.Distribuzione = valore; break;
            }

            // Apriamo la Elenco1Form passando il filtro
            Elenco1Form elenco = new Elenco1Form(articoloFiltro);

            // Nascondiamo questa finestrella di ricerca
            this.Hide();

            // Mostriamo l'elenco (Modale)
            elenco.ShowDialog();

            // Quando l'elenco viene chiuso, chiudiamo anche questa
            this.Close();
        }

        private void RicercaSingolaForm_Load(object sender, EventArgs e)
        {
            // 1. Impostiamo la modalità manuale
            this.StartPosition = FormStartPosition.Manual;

            // 2. Se abbiamo un 'proprietario' (la MainForm), ci posizioniamo rispetto a lui
            if (this.Owner != null)
            {
                this.Location = new Point(this.Owner.Location.X + 50, this.Owner.Location.Y + 80);
            }
            else
            {
                // Coordinata fissa di sicurezza
                this.Location = new Point(50, 80);
            }

            // Spostiamo il focus sulla box solo dopo che la form è carica
            CampoBox.Focus();
        }

        private void CampoBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) {
                e.SuppressKeyPress = true; // evita beep
                Conferma_Click(sender, e);
            }
        }
    }
}
