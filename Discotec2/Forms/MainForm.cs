namespace Discotec2.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void uscitaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void elencoToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Fornitori -> Elenco  (tu hai già Elenco2Form)

        }

        private void globaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaGlobale frmRicerca = new RicercaGlobale();
            // Passiamo 'this' (la MainForm) come proprietario
            // frmRicerca.ShowDialog(this);
            frmRicerca.Show();
        }

        private void articoliToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // 1. Disabilita il menu principale per "bloccare" l'utente
            menuStrip1.Enabled = false;
            // Posiziona il pannello al centro o dove preferisci
            VenditaPanel.Location = new Point(50, 80);
            VenditaPanel.Visible = true;
            VenditaPanel.BringToFront(); // Indispensabile!
            CodiceBox.Focus();
        }


        private void AnnullaCodiceButton_Click(object sender, EventArgs e)
        {
            // 1. Pulisce il campo testo
            CodiceBox.Clear();

            // 2. Nasconde il pannello di login
            VenditaPanel.Visible = false;

            // 3. Riabilita il menu principale
            menuStrip1.Enabled = true;

        }
        private void CercaCodiceButton_Click(object sender, EventArgs e)
        {
            string codiceInserito = CodiceBox.Text.Trim();

            if (string.IsNullOrEmpty(codiceInserito))
            {
                MessageBox.Show("Inserisci un codice!", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            Articolo articolo = new Articolo { Codice = codiceInserito };

            // 1. Ripuliamo e nascondiamo il pannello "ChiediCodice"
            AnnullaCodiceButton_Click(this, EventArgs.Empty);

            // 2. Creiamo la finestra Elenco1 passando il codice inserito!
            Elenco1Form frmElenco = new Elenco1Form(articolo);

            // 3. Mostriamo la finestra. 
            // Usiamo Show() invece di ShowDialog() perché in VB6 l'elenco 
            // era una finestra indipendente navigabile.
            frmElenco.Show();
        }

        private void CodiceBox_KeyDown(object sender, KeyEventArgs e)
        {
            // Controlla se il tasto premuto è "Invio" (Enter)
            if (e.KeyCode == Keys.Enter)
            {
                // Questo comando blocca il fastidioso suono "DING" di errore di Windows
                e.SuppressKeyPress = true;

                // Simula a tutti gli effetti il click del mouse sul bottone Conferma
                CercaCodiceButton.PerformClick();
            }
        }

        private void venditaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Disabilita il menu principale per "bloccare" l'utente
            menuStrip1.Enabled = false;
            // Posiziona il pannello al centro o dove preferisci
            VenditaPanel.Location = new Point(50, 80);
            VenditaPanel.Visible = true;
            VenditaPanel.BringToFront();
            CodiceVenditaBox.Focus();
        }

        private void EsciVenditaButton_Click(object sender, EventArgs e)
        {
            // 2. Nasconde il pannello di login
            VenditaPanel.Visible = false;

            // 3. Riabilita il menu principale
            menuStrip1.Enabled = true;
        }
    }
}
