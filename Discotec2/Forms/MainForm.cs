using Microsoft.Data.Sqlite;

namespace Discotec2.Forms
{
    public partial class MainForm : Form
    {
        private const string ConnectionString = @"Data Source=C:\Discotec\Discotec.db;";

        // Codice (valore esatto del DB) dell'articolo trovato nel pannello Vendita; null = nessuno
        private object? _codiceVendita;

        public MainForm()
        {
            InitializeComponent();

            // Spazio nel campo Quantità = conferma vendita
            QuantitaVenditaBox.KeyDown += QuantitaVenditaBox_KeyDown;
            // Se si cambia il codice a mano, bisogna ripetere la ricerca con Invio
            CodiceVenditaBox.TextChanged += (s, e) => _codiceVendita = null;

            AggiungiVociImportazione();
            AggiungiVociServizio();
        }

        // -------------------- SERVIZIO - IMPORTAZIONE DA ARCHIVI ESTERNI -------------------

        /// <summary>
        /// Aggiunge in fondo al menu Servizio la voce "Importa da database esterno..." e collega
        /// la voce già esistente "Caricamento archivio ASCII" all'importazione da file di testo.
        /// Il menu principale resta invariato.
        /// </summary>
        private void AggiungiVociImportazione()
        {
            var importa = new ToolStripMenuItem("Importa da database esterno (Access, Excel, CSV, SQLite)...")
            {
                Name = "importaDatabaseEsternoToolStripMenuItem",
                ShortcutKeys = Keys.Control | Keys.I
            };
            importa.Click += (s, e) => ApriImportazione(null);

            servizioToolStripMenuItem.DropDownItems.Add(new ToolStripSeparator());
            servizioToolStripMenuItem.DropDownItems.Add(importa);

            caricamentoArchivioASCIIToolStripMenuItem.Click += (s, e) => ApriImportazione(Data.Importazione.TipoSorgente.Csv);
        }

        private void ApriImportazione(Data.Importazione.TipoSorgente? tipo)
        {
            using var frm = new ImportazioneForm(tipo);
            frm.ShowDialog(this);
        }

        private void uscitaToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void elencoToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Fornitori -> Elenco: apre l'elenco dei fornitori (tabella Fornitori)
            FornitoriElencoForm frmFornitori = new FornitoriElencoForm();
            frmFornitori.Show();
        }

        private void globaleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaGlobale frmRicerca = new RicercaGlobale();
            // Passiamo 'this' (la MainForm) come proprietario
            // frmRicerca.ShowDialog(this);
            frmRicerca.Show();
        }

        // -------------------- RICERCA ARTICOLI  PER CODICE - BOTTONE ARTICOLI -------------------

        private void articoliToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // 1. Disabilita il menu principale per "bloccare" l'utente
            menuStrip1.Enabled = false;
            // Posiziona il pannello al centro o dove preferisci
            ArticoliPanel.Location = new Point(50, 80);
            ArticoliPanel.Visible = true;
            ArticoliPanel.BringToFront(); // Indispensabile!
            CodiceBox.Focus();
        }


        private void AnnullaCodiceButton_Click(object sender, EventArgs e)
        {
            // 1. Pulisce il campo testo
            CodiceBox.Clear();

            // 2. Nasconde il pannello di login
            ArticoliPanel.Visible = false;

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

        // -------------------- PARTE VENDITA/ENTRATA - BOTTONE VENDITA -------------------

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
            PulisciPanelVendita(); // Pulisce i campi per la prossima volta
            // 3. Riabilita il menu principale
            menuStrip1.Enabled = true;
        }

        private void CercaArticoloPerVendita(string codice)
        {
            using (SqliteConnection cn = new SqliteConnection(ConnectionString))
            {
                cn.Open();
                // Se il codice esiste identico vince lui, altrimenti il primo che inizia così
                string sql = @"SELECT Codice, Marca, Sigla, Esistenza FROM Articoli
                               WHERE Codice = @esatto OR Codice LIKE @cod
                               ORDER BY (Codice = @esatto) DESC, Codice LIMIT 1";
                using (SqliteCommand cmd = new SqliteCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@esatto", codice);
                    cmd.Parameters.AddWithValue("@cod", codice + "%");
                    using (SqliteDataReader dr = cmd.ExecuteReader())
                    {
                        if (dr.Read())
                        {
                            // Memorizziamo il codice esatto: la vendita aggiornerà solo questo articolo
                            _codiceVendita = dr["Codice"];
                            MarcaVenditaBox.Text = dr["Marca"].ToString();
                            SiglaVenditaBox.Text = dr["Sigla"].ToString();
                            // FEATURE 1: Carica l'esistenza attuale nel campo apposito
                            EsistenzaVenditaBox.Text = dr["Esistenza"].ToString();

                            // Riporta sempre la quantità a 1 per la nuova operazione
                            QuantitaVenditaBox.Text = "1";
                            ConfermaVenditaButton.Focus();
                        }
                        else
                        {
                            // Codice non trovato: non devono restare i dati dell'articolo precedente
                            _codiceVendita = null;
                            MarcaVenditaBox.Clear();
                            SiglaVenditaBox.Clear();
                            EsistenzaVenditaBox.Clear();
                            MessageBox.Show("Codice non trovato in archivio.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            CodiceVenditaBox.SelectAll();
                            CodiceVenditaBox.Focus();
                        }
                    }
                }
            }
        }

        private void ConfermaVenditaButton_Click(object sender, EventArgs e)
        {
            // Si può confermare solo un articolo effettivamente trovato con la ricerca
            if (_codiceVendita == null)
            {
                MessageBox.Show("Leggi o scrivi un codice valido e premi Invio prima di confermare.", "Vendita", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CodiceVenditaBox.Focus();
                return;
            }

            // Controlliamo che i campi siano numeri validi
            if (!int.TryParse(QuantitaVenditaBox.Text, out int qtaOperazione) ||
                !int.TryParse(EsistenzaVenditaBox.Text, out int giacenzaAttuale))
            {
                MessageBox.Show("Inserire valori numerici validi!");
                return;
            }

            // FEATURE 2: Se qta > 0 è vendita, se qta < 0 è reso/entrata
            // Controllo sicurezza: Non posso vendere più di quello che ho (se qta è positiva)
            if (qtaOperazione > giacenzaAttuale)
            {
                MessageBox.Show("Attenzione: Giacenza insufficiente per questa vendita!");
                return;
            }

            using (SqliteConnection cn = new SqliteConnection(ConnectionString))
            {
                cn.Open();
                // Sottraendo la qta, gestiamo tutto:
                // Vendita: Esistenza (5) - Qta (1) = 4
                // Entrata: Esistenza (5) - Qta (-1) = 6
                // Codice esatto: aggiorna un solo articolo, mai tutti quelli con lo stesso prefisso
                string sql = "UPDATE Articoli SET Esistenza = Esistenza - @qta WHERE Codice = @cod";

                using (SqliteCommand cmd = new SqliteCommand(sql, cn))
                {
                    cmd.Parameters.AddWithValue("@qta", qtaOperazione);
                    cmd.Parameters.AddWithValue("@cod", _codiceVendita);

                    cmd.ExecuteNonQuery();
                    //MessageBox.Show(qtaOperazione > 0 ? "Vendita registrata!" : "Entrata registrata!");

                    PulisciPanelVendita();
                }
            }
        }

        private void PulisciPanelVendita()
        {
            _codiceVendita = null;
            CodiceVenditaBox.Clear();
            MarcaVenditaBox.Clear();
            SiglaVenditaBox.Clear();
            EsistenzaVenditaBox.Clear();
            CodiceVenditaBox.Focus();
        }

        private void QuantitaVenditaBox_KeyDown(object? sender, KeyEventArgs e)
        {
            // Controlla se il tasto premuto è "Spazio" (Space) per confermare la vendita senza dover premere il bottone
            if (e.KeyCode == Keys.Space)
            {
                e.SuppressKeyPress = true; // Evita lo spazio nel testo o il 'beep'
                ConfermaVenditaButton_Click(this, EventArgs.Empty);
            }
        }

        private void CodiceVenditaBox_KeyDown(object sender, KeyEventArgs e)
        {
            // controlla se il tasto premuto è "Invio" (Enter),
            // viene usato dalla pistola barcode per confermare il codice dopo la scansione
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // Evita il "beep" e lo spazio
                string codice = CodiceVenditaBox.Text.Trim();

                //2 casi: se è nel db , carica i dati, altrimenti non carica nulla e lascia i barcode solo
                CercaArticoloPerVendita(codice);

            }
        }

        private void marcaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Marca");
            frmRicercaSingola.ShowDialog();
        }

        private void siglaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Sigla");
            frmRicercaSingola.ShowDialog();
        }

        private void autoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Autore");
            frmRicercaSingola.ShowDialog();
        }

        private void esecutoreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Esecutore");
            frmRicercaSingola.ShowDialog();
        }

        private void genereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Genere");
            frmRicercaSingola.ShowDialog();
        }

        private void distribuzioneToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RicercaSingolaForm frmRicercaSingola = new RicercaSingolaForm("Distribuzione");
            frmRicercaSingola.ShowDialog();
        }

        private void perTitoloToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Creiamo la form passando "Marca" come etichetta e "Marca" come nome colonna DB
            Forms.StampaForm f = new Forms.StampaForm("Titolo", "Titolo");
            f.ShowDialog(); // ShowDialog la apre come finestra "sopra" le altre
        }

        private void marcaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Creiamo la form passando "Marca" come etichetta e "Marca" come nome colonna DB
            Forms.StampaForm f = new Forms.StampaForm("Marca", "Marca");
            f.ShowDialog(); // ShowDialog la apre come finestra "sopra" le altre
        }

        private void autoreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Creiamo la form passando "Marca" come etichetta e "Marca" come nome colonna DB
            Forms.StampaForm f = new Forms.StampaForm("Autore", "Autore");
            f.ShowDialog(); // ShowDialog la apre come finestra "sopra" le altre
        }

        private void esecutoreToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            // Creiamo la form passando "Marca" come etichetta e "Marca" come nome colonna DB
            Forms.StampaForm f = new Forms.StampaForm("Esecutore", "Esecutore");
            f.ShowDialog(); // ShowDialog la apre come finestra "sopra" le altre
        }
    }
}
