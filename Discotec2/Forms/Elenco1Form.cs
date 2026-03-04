using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class Elenco1Form : Form
    {
        // Un solo dizionario per comandarli tutti!
        private Articolo _articoloricercato;

        // UN SOLO COSTRUTTORE
        public Elenco1Form(Articolo articoloCercato)
        {
            InitializeComponent();
            _articoloricercato = articoloCercato;
        }

        private void Elenco1Form_Load(object sender, EventArgs e)
        {
            CaricaArticoliDinamico();
        }

        private void CaricaArticoliDinamico()
        {
            string dbPath = @"C:\Discotec\Discotec.db";
            string connString = $@"Data Source={dbPath};version=3;";

            List<string> condizioni = new List<string>();

            using (SQLiteConnection cn = new SQLiteConnection(connString))
            using (SQLiteCommand cmd = new SQLiteCommand())
            {
                cmd.Connection = cn;

                // --- INIZIO COSTRUZIONE DINAMICA DELLA QUERY ---
                // Controlliamo una per una le proprietà del nostro oggetto Articolo

                // Il Codice usa >= (ricerca esatta o successivi)
                if (!string.IsNullOrWhiteSpace(_articoloricercato.Codice))
                {
                    condizioni.Add("Codice >= @Codice");
                    cmd.Parameters.AddWithValue("@Codice", _articoloricercato.Codice);
                }

                // Tutti gli altri usano LIKE (ricerca parziale)
                if (!string.IsNullOrWhiteSpace(_articoloricercato.Marca))
                {
                    condizioni.Add("Marca LIKE @Marca");
                    cmd.Parameters.AddWithValue("@Marca", "%" + _articoloricercato.Marca + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Sigla))
                {
                    condizioni.Add("Sigla LIKE @Sigla");
                    cmd.Parameters.AddWithValue("@Sigla", "%" + _articoloricercato.Sigla + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Autore))
                {
                    condizioni.Add("Autore LIKE @Autore");
                    cmd.Parameters.AddWithValue("@Autore", "%" + _articoloricercato.Autore + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Esecutore))
                {
                    condizioni.Add("Esecutore LIKE @Esecutore");
                    cmd.Parameters.AddWithValue("@Esecutore", "%" + _articoloricercato.Esecutore + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Titolo))
                {
                    condizioni.Add("Titolo LIKE @Titolo");
                    cmd.Parameters.AddWithValue("@Titolo", "%" + _articoloricercato.Titolo + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Genere))
                {
                    condizioni.Add("Genere LIKE @Genere");
                    cmd.Parameters.AddWithValue("@Genere", "%" + _articoloricercato.Genere + "%");
                }

                if (!string.IsNullOrWhiteSpace(_articoloricercato.Distribuzione))
                {
                    condizioni.Add("Distribuzione LIKE @Distribuzione");
                    cmd.Parameters.AddWithValue("@Distribuzione", "%" + _articoloricercato.Distribuzione + "%");
                }
                // --- FINE COSTRUZIONE DINAMICA ---

                // Uniamo i pezzi della query. Se non ci sono filtri, caricherà semplicemente i primi 200.
                string sqlWhere = condizioni.Count > 0 ? " WHERE " + string.Join(" AND ", condizioni) : "";

                // Limitiamo a 200 come nel VB6 originale
                string sql = "SELECT TOP 200 Codice, Marca, Sigla, Esistenza, PrezzoVendita FROM Articoli" + sqlWhere + " ORDER BY Codice";
                cmd.CommandText = sql;

                try
                {
                    using (SQLiteDataAdapter da = new SQLiteDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        dgvArticoli.DataSource = dt;

                        // Opzionale: rimetti qui FormattaGriglia() se avevi tolto le impostazioni dal Designer

                        if (dt.Rows.Count == 0)
                            MessageBox.Show("Nessun articolo trovato con i criteri inseriti.", "Ricerca Vuota", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore Database: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void fineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvArticoli_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 1. Controllo di sicurezza vitale: 
            // Se l'utente fa doppio clic sull'intestazione delle colonne (riga -1), 
            // il programma andrebbe in crash. Con questo lo evitiamo.
            if (e.RowIndex >= 0)
            {
                // 2. Recuperiamo la riga esatta che è stata cliccata
                DataGridViewRow rigaCliccata = dgvArticoli.Rows[e.RowIndex];

                // 3. Estraiamo il valore della colonna "Codice" da quella riga
                // Usiamo il nome della colonna così come arriva dal database
                string codiceSelezionato = rigaCliccata.Cells["Codice"].Value.ToString();
                string descrizione = rigaCliccata.Cells["Marca"].Value.ToString(); // O la colonna che contiene la descrizione

                // Per ora mostriamo un avviso. 
                // Poi qui aprirai la RecArticoloForm passando questi dati!
                MessageBox.Show($"Hai selezionato l'articolo:\nCodice: {codiceSelezionato}\nMarca: {descrizione}", "Dettaglio");
            }
        }

        private void Elenco1Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); // Chiude la finestra corrente e torna a quella sotto
            }
        }
    }
}