using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class Elenco1Form : Form
    {
        private const string ConnectionString = @"Data Source=C:\Discotec\Discotec.db;";
        private Articolo _articoloricercato;
        private int rigaStampata = 0;
        private int numeroPagina = 0;

        // Paginazione dell'elenco (Successivi / Precedenti)
        private const int RighePerPagina = 200;
        private int _offset = 0;          // Quante righe saltare dall'inizio
        private bool _ciSonoAltri = false; // true se dopo questa pagina ci sono altri articoli

        // UN SOLO COSTRUTTORE
        public Elenco1Form(Articolo articoloCercato)
        {
            InitializeComponent();
            _articoloricercato = articoloCercato;

            // Così ESC arriva alla form anche quando il focus è sulla griglia
            KeyPreview = true;

            successiviToolStripMenuItem.Click += successiviToolStripMenuItem_Click;
            precedentiToolStripMenuItem.Click += precedentiToolStripMenuItem_Click;
        }

        private void successiviToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (!_ciSonoAltri) return;
            _offset += RighePerPagina;
            CaricaArticoliDinamico();
        }

        private void precedentiToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            if (_offset == 0) return;
            _offset = Math.Max(0, _offset - RighePerPagina);
            CaricaArticoliDinamico();
        }

        private void AggiornaPaginazione(int righeMostrate)
        {
            successiviToolStripMenuItem.Enabled = _ciSonoAltri;
            precedentiToolStripMenuItem.Enabled = _offset > 0;

            int da = righeMostrate == 0 ? 0 : _offset + 1;
            Text = $"Elenco articoli ({da}-{_offset + righeMostrate})";
        }

        private void Elenco1Form_Load(object sender, EventArgs e)
        {
            CaricaArticoliDinamico();
        }

        private void CaricaArticoliDinamico()
        {
            List<string> condizioni = new List<string>();
            using SqliteConnection cn = new SqliteConnection(ConnectionString);

            try
            {
                cn.Open();
                using (SqliteCommand cmd = new SqliteCommand("SELECT Codice FROM Articoli LIMIT 1", cn))
                {
                    cmd.ExecuteScalar(); // Prova ad eseguire una query semplice per testare la connessione
                }
            }
            catch (Exception ex)
            {
                // Mostriamo il file del database che il programma sta cercando, poi usciamo
                string path = new SqliteConnectionStringBuilder(ConnectionString).DataSource;
                MessageBox.Show($"ERRORE DATABASE!\n\n" +
                                $"Messaggio: {ex.Message}\n" +
                                $"Database cercato: {path}",
                                "Errore tecnico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            {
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

                    string sqlWhere = condizioni.Count > 0 ? " WHERE " + string.Join(" AND ", condizioni) : "";

                    // --- CORREZIONE SQLITE: Usiamo LIMIT invece di TOP ---
                    // Autore, Titolo ed Esecutore servono alla stampa: vengono caricati ma nascosti in griglia.
                    // Chiediamo una riga in più del necessario per sapere se esiste una pagina successiva.
                    string sql = "SELECT Codice, Marca, Sigla, Esistenza, PrezzoVendita, Autore, Titolo, Esecutore FROM Articoli"
                                 + sqlWhere + " ORDER BY Codice LIMIT @Limite OFFSET @Offset";
                    cmd.Parameters.AddWithValue("@Limite", RighePerPagina + 1);
                    cmd.Parameters.AddWithValue("@Offset", _offset);
                    cmd.CommandText = sql;

                    try
                    {
                        // --- SOLUZIONE ERRORE: Microsoft.Data.Sqlite non ha DataAdapter ---
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader); // Questo carica i dati senza bisogno del DataAdapter

                            // Se è arrivata la riga in più, c'è una pagina successiva: la togliamo dalla vista
                            _ciSonoAltri = dt.Rows.Count > RighePerPagina;
                            if (_ciSonoAltri) dt.Rows.RemoveAt(dt.Rows.Count - 1);

                            dgvArticoli.DataSource = dt;
                            foreach (string colonna in new[] { "Autore", "Titolo", "Esecutore" })
                            {
                                if (dgvArticoli.Columns.Contains(colonna))
                                    dgvArticoli.Columns[colonna]!.Visible = false;
                            }
                            AggiornaPaginazione(dt.Rows.Count);

                            if (dt.Rows.Count == 0 && _offset == 0)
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
                string codiceSelezionato = dgvArticoli.CurrentRow.Cells["Codice"].Value?.ToString() ?? "";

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
            if (e.KeyCode == Keys.M)
            {
                ModificaArticoloSelezionato();
            }

        }

        private void nuovoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Passiamo stringa vuota e 'true' per abilitare la modifica (Nuovo Articolo)
            RecArticoloForm scheda = new RecArticoloForm("", true);
            scheda.ShowDialog();

            // Al ritorno, rinfreschiamo la griglia per vedere il nuovo inserimento
            CaricaArticoliDinamico();
        }

        private void modificaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ModificaArticoloSelezionato();
        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            Graphics? g = e.Graphics;
            if (g == null) return;
            numeroPagina++;

            Font fTitolo = new Font("Courier New", 12, FontStyle.Bold);
            Font fIntest = new Font("Courier New", 8, FontStyle.Bold);
            Font fCorpo = new Font("Courier New", 8, FontStyle.Regular);

            float x = 40;
            float y = 40;

            // --- INTESTAZIONE E CONTEGGI ---
            g.DrawString($"DISCOTEC - Elenco Articoli (Trovati: {dgvArticoli.Rows.Count})", fTitolo, Brushes.Black, x, y);
            g.DrawString($"Pagina: {numeroPagina}", fIntest, Brushes.Black, e.MarginBounds.Right - 80, y);
            y += 40;

            // Definiamo le larghezze delle colonne (Totale circa 1050 per Landscape)
            float[] w = { 100, 100, 80, 150, 250, 200, 70 }; // Cod, Mar, Sig, Aut, Tit, Ese, Esist
            string[] tit = { "CODICE", "MARCA", "SIGLA", "AUTORE", "TITOLO", "ESECUTORE", "ESIST." };

            // Disegna Titoli Colonne
            float currentX = x;
            for (int i = 0; i < tit.Length; i++)
            {
                g.DrawString(tit[i], fIntest, Brushes.Black, currentX, y);
                currentX += w[i];
            }
            y += 15;
            g.DrawLine(Pens.Black, x, y, e.MarginBounds.Right, y);
            y += 10;

            // --- CICLO RIGHE ---
            while (rigaStampata < dgvArticoli.Rows.Count)
            {
                var row = dgvArticoli.Rows[rigaStampata];
                if (!row.IsNewRow)
                {
                    float rigaInizialeY = y;
                    float maxAltezzaRiga = 0;

                    // Dati reali dalla griglia (assicurati che gli indici corrispondano alla SELECT)
                    string[] dati = {
                row.Cells["Codice"].Value?.ToString() ?? "",
                row.Cells["Marca"].Value?.ToString() ?? "",
                row.Cells["Sigla"].Value?.ToString() ?? "",
                row.Cells["Autore"].Value?.ToString() ?? "",
                row.Cells["Titolo"].Value?.ToString() ?? "",
                row.Cells["Esecutore"].Value?.ToString() ?? "",
                row.Cells["Esistenza"].Value?.ToString() ?? ""
            };

                    currentX = x;
                    for (int i = 0; i < dati.Length; i++)
                    {
                        // Rettangolo di disegno per la cella (permette il testo a capo)
                        RectangleF rect = new RectangleF(currentX, y, w[i] - 5, 60);
                        g.DrawString(dati[i], fCorpo, Brushes.Black, rect);

                        // Calcoliamo quanto spazio ha preso il testo per decidere l'altezza della riga
                        var size = g.MeasureString(dati[i], fCorpo, (int)w[i]);
                        if (size.Height > maxAltezzaRiga) maxAltezzaRiga = size.Height;

                        currentX += w[i];
                    }

                    y += maxAltezzaRiga + 5; // Spazio per la prossima riga
                }

                rigaStampata++;

                // Controllo fine pagina
                if (y > e.MarginBounds.Bottom - 20)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // Fine stampa
            e.HasMorePages = false;
            rigaStampata = 0;
            numeroPagina = 0;
        }

        private void stampaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rigaStampata = 0;
            // Imposta l'orientamento orizzontale
            printDocument1.DefaultPageSettings.Landscape = true;

            PrintPreviewDialog anteprima = new PrintPreviewDialog();
            anteprima.Document = printDocument1;
            anteprima.WindowState = FormWindowState.Maximized;
            anteprima.ShowDialog();
        }

        private void DettaglioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ApriDettaglioSelezionato();
        }

        private void ModificaArticoloSelezionato()
        {
            if (dgvArticoli.CurrentRow != null)
            {
                // Recuperiamo il codice dalla riga selezionata
                string codiceSelezionato = dgvArticoli.CurrentRow.Cells["Codice"].Value?.ToString() ?? "";
                if (string.IsNullOrEmpty(codiceSelezionato))
                {
                    MessageBox.Show("Codice articolo non valido.", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Passiamo il codice e 'true' per aprire direttamente in modalità modifica
                RecArticoloForm scheda = new RecArticoloForm(codiceSelezionato, true);
                scheda.ShowDialog();

                // Al ritorno, rinfreschiamo la griglia per vedere le modifiche fatte
                CaricaArticoliDinamico();
            }
            else
            {
                MessageBox.Show("Seleziona un articolo dalla lista per modificarlo.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvArticoli_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Sostituisci "Codice" con l'indice esatto della tua colonna (probabilmente lo 0)
            if (dgvArticoli.Columns[e.ColumnIndex].Name == "Codice" && e.Value != null && e.Value is not DBNull)
            {
                string valoreGrezzo = e.Value.ToString() ?? "";

                // 1. Togliamo il ".0" se presente (causato dal tipo REAL nel DB)
                string pulito = valoreGrezzo.Split('.')[0];

                // 2. Formattiamo a 13 cifre aggiungendo gli zeri a sinistra
                // Questo trasforma "2894..." in "002894..."
                e.Value = pulito.PadLeft(13, '0');
                e.FormattingApplied = true;

            }
            if (dgvArticoli.Columns[e.ColumnIndex].Name == "PrezzoVendita" && e.Value != null)
            {
                // Convertiamo il valore del DB (punto) in un numero e lo mostriamo in formato locale (virgola)
                if (double.TryParse(e.Value.ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out double prezzo))
                {
                    e.Value = prezzo.ToString("N2"); // Risultato: 1.188,00
                    e.FormattingApplied = true;
                }

            }


            // FormattingApplied va messo a true SOLO dove abbiamo trasformato il valore in testo:
            // per le altre celle (es. Esistenza numerica o valori vuoti) ci pensa la griglia,
            // altrimenti compare l'errore "Il valore formattato della cella ha un tipo non corretto".
        }
    }
}