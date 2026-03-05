using System;
using System.Data;
using Microsoft.Data.Sqlite;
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
            List<string> condizioni = new List<string>();

            using (SqliteConnection cn = new SqliteConnection(@"Data Source=C:\Discotec\Discotec.db;"))
            {
                cn.Open(); // Apriamo la connessione
                using (SqliteCommand cmd = new SqliteCommand())
                {
                    cmd.Connection = cn;

                    // --- COSTRUZIONE DINAMICA DELLA QUERY ---
                    if (!string.IsNullOrWhiteSpace(_articoloricercato.Codice))
                    {
                        condizioni.Add("Codice >= @Codice");
                        cmd.Parameters.AddWithValue("@Codice", _articoloricercato.Codice);
                    }
                    if (!string.IsNullOrWhiteSpace(_articoloricercato.Marca))
                    {
                        condizioni.Add("Marca LIKE @Marca");
                        cmd.Parameters.AddWithValue("@Marca", "%" + _articoloricercato.Marca + "%");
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

                    string sqlWhere = condizioni.Count > 0 ? " WHERE " + string.Join(" AND ", condizioni) : "";

                    // --- CORREZIONE SQLITE: Usiamo LIMIT invece di TOP ---
                    string sql = "SELECT Codice, Marca, Sigla, Esistenza, PrezzoVendita FROM Articoli" + sqlWhere + " ORDER BY Codice LIMIT 200";
                    cmd.CommandText = sql;

                    try
                    {
                        // --- SOLUZIONE ERRORE: Microsoft.Data.Sqlite non ha DataAdapter ---
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader); // Questo carica i dati senza bisogno del DataAdapter

                            dgvArticoli.DataSource = dt;

                            if (dt.Rows.Count == 0)
                                MessageBox.Show("Nessun articolo trovato.", "Ricerca Vuota", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Errore Database: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void fineToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void Elenco1Form_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                this.Close(); // Chiude la finestra corrente e torna a quella sotto
            }
        }

        private void dgvArticoli_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                ApriDettaglioSelezionato();
            }
        }

        private void ApriDettaglioSelezionato()
        {
            if (dgvArticoli.CurrentRow != null)
            {
                // 1. Recuperiamo il codice dell'articolo selezionato
                string codiceSelezionato = dgvArticoli.CurrentRow.Cells["Codice"].Value.ToString();

                if (string.IsNullOrEmpty(codiceSelezionato))
                {
                    MessageBox.Show("Codice articolo non valido.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 2. Creiamo la scheda passandogli il codice (grazie al nuovo costruttore che abbiamo aggiunto)
                RecArticoloForm scheda = new RecArticoloForm(codiceSelezionato, false);

                // 3. La mostriamo come finestra modale (blocca l'elenco finché non la chiudi)
                scheda.ShowDialog();

                // 4. (Opzionale) Se pensi di fare modifiche nella scheda, 
                // dopo la chiusura potresti voler rinfrescare la griglia
                CaricaArticoliDinamico();
            }
        }


        private void dgvArticoli_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                // Evitiamo che lo spazio faccia scorrere la griglia verso il basso
                e.SuppressKeyPress = true;

                ApriDettaglioSelezionato();
            }

        }

        private void nuovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RecArticoloForm scheda = new RecArticoloForm("", true);
            scheda.ShowDialog();
        }

        private void modificaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //TODO devo prendere il codice dell'articolo selezionato e passarlo alla scheda, così da aprire la scheda in modalità modifica
            RecArticoloForm scheda = new RecArticoloForm("", true);
            scheda.ShowDialog();
        }
    }
}