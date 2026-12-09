using System;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class RicercaGlobale : Form
    {
        public RicercaGlobale()
        {
            InitializeComponent();

            // Colleghiamo manualmente gli eventi ai bottoni se non l'hai fatto dal designer
            this.CercaButton.Click += new System.EventHandler(this.CercaButton_Click);
            this.AnnullaButton.Click += new System.EventHandler(this.AnnullaButton_Click);
            this.Load += new System.EventHandler(this.RicercaGlobale_Load);

            // Scorciatoie: Invio per cercare, ESC per uscire
            this.AcceptButton = CercaButton;
            this.CancelButton = AnnullaButton;
        }

        private void RicercaGlobale_Load(object? sender, EventArgs e)
        {
            // Porta il cursore sulla prima casella all'apertura
            this.ActiveControl = MarcaBox;
        }

        private void CercaButton_Click(object? sender, EventArgs e)
        {
            // Creiamo l'oggetto Articolo (il nostro "blocco" di dati)
            Articolo filtro = new Articolo();

            // Riempiamo le proprietà mappandole sui tuoi nomi del Designer
            filtro.Marca = MarcaBox.Text.Trim();
            filtro.Sigla = SiglaBox.Text.Trim();
            filtro.Autore = AutoreBox.Text.Trim();
            filtro.Esecutore = EsecutoreBox.Text.Trim();
            filtro.Titolo = TitoloBox.Text.Trim();
            filtro.Genere = GenereBox.Text.Trim();
            filtro.Distribuzione = DistribuzioneBox.Text.Trim();

            // Verifica se l'utente ha inserito almeno un dato
            if (filtro.IsVuoto())
            {
                MessageBox.Show("Inserisci almeno un criterio di ricerca!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                MarcaBox.Focus();
                return;
            }
            // 1. Creiamo la griglia universale
            Elenco1Form frmElenco = new Elenco1Form(filtro);

            // 2. Chiudiamo SUBITO la ricerca globale. 
            // Essendo stata aperta con ShowDialog(), il controllo torna al MainForm.

            // 3. Mostriamo la griglia. 
            // Dato che la ricerca si è chiusa, la griglia apparirà sopra la MainForm.
            frmElenco.Show();
            // frmElenco.BringToFront(); // Forza la finestra in primo piano assoluto
            this.Close();
        }

        private void AnnullaButton_Click(object? sender, EventArgs e)
        {
            this.Close();
        }
    }
}