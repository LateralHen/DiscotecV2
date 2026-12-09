using Microsoft.Data.Sqlite;
using System.Data;
using System.Drawing.Printing;
using System.Reflection.Emit;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Discotec2.Forms
{
    public partial class StampaForm : Form
    {
        private const string ConnectionString = @"Data Source=C:\Discotec\Discotec.db;";
        // Queste variabili mantengono lo stato tra una pagina e l'altra
        private string _colonnaDB;      // Salva il nome della colonna SQL (es. "Marca")
        private DataTable _dtDati = new DataTable();      // Contiene tutti i risultati estratti dal DB
        private int _rigaStampata = 0;  // Funge da segnalibro: "a che riga della lista sono arrivato?"
        private int _numeroPagina = 0;  // Conta le pagine per l'intestazione

        // Costruttore dinamico
        public StampaForm(string etichetta, string colonnaDB)
        {
            InitializeComponent();
            _colonnaDB = colonnaDB; // Memorizza la colonna su cui faremo la WHERE
            this.Text = "Stampa per " + etichetta;
            CampoLabel.Text = etichetta + ":"; // Cambia il testo a video (es. da "label1" a "Marca:")
        }

        private void ConfermaStampaButton_Click(object sender, EventArgs e)
        {
            _dtDati = new DataTable(); // Svuota i vecchi dati se presenti
            using (var cn = new SqliteConnection(ConnectionString))
            {
                cn.Open();
                // Usiamo la stringa interpolata $ per inserire il nome della colonna in modo dinamico
                string sql = $"SELECT * FROM Articoli WHERE {_colonnaDB} LIKE @valore ORDER BY Codice";
                using (var cmd = new SqliteCommand(sql, cn))
                {
                    // LIKE + % permette ricerche parziali (es. "DEC" trova "DECCA")
                    cmd.Parameters.AddWithValue("@valore", "%" + CampoBox.Text.Trim() + "%");
                    using (var reader = cmd.ExecuteReader()) _dtDati.Load(reader);
                }
            }

            if (_dtDati.Rows.Count > 0)
            {
                _rigaStampata = 0; // Reset segnalibro
                _numeroPagina = 0; // Reset pagine
                printDocument1.DefaultPageSettings.Landscape = true; // Forza la stampa orizzontale

                PrintPreviewDialog ppd = new PrintPreviewDialog();
                ppd.Document = printDocument1; // Collega i dati al motore di stampa
                ppd.WindowState = FormWindowState.Maximized;
                ppd.ShowDialog(); // Apre l'anteprima che scatenerà l'evento PrintPage
            }
            else { MessageBox.Show("Nessun articolo trovato."); }
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics? g = e.Graphics; // Il nostro pennello virtuale
            if (g == null) return;
            _numeroPagina++;         // Incremento ad ogni nuovo foglio

            // Definiamo i font (Courier New garantisce che ogni lettera occupi lo stesso spazio)
            Font fTit = new Font("Courier New", 12, FontStyle.Bold);
            Font fHead = new Font("Courier New", 8, FontStyle.Bold);
            Font fBody = new Font("Courier New", 8, FontStyle.Regular);

            float x = 40, y = 40; // Coordinate di partenza (margini)

            // Scrive il Titolo e le info globali in alto
            g.DrawString($"DISCOTEC - Ricerca per {_colonnaDB}: {CampoBox.Text}", fTit, Brushes.Black, x, y);
            g.DrawString($"Articoli: {_dtDati.Rows.Count} - Pagina: {_numeroPagina}", fHead, Brushes.Black, e.MarginBounds.Right - 150, y);
            y += 40; // Scende sotto l'intestazione

            // Array delle larghezze: servono a creare le "colonne virtuali"
            float[] w = { 110, 60, 100, 180, 320, 250 };
            string[] h = { "SIGLA", "ESIST.", "CLIENTE", "AUTORE", "TITOLO", "ESECUTORE" };

            float curX = x;
            for (int i = 0; i < h.Length; i++)
            {
                g.DrawString(h[i], fHead, Brushes.Black, curX, y); // Disegna i nomi delle colonne
                curX += w[i];
            }
            y += 15;
            g.DrawLine(Pens.Black, x, y, e.PageBounds.Width - 40, y); // Disegna la linea orizzontale separatrice
            y += 10;

            // --- CICLO RIGHE ---
            while (_rigaStampata < _dtDati.Rows.Count)
            {
                DataRow r = _dtDati.Rows[_rigaStampata];
                float maxH = 0; // Qui calcoleremo l'altezza della riga se il testo va a capo

                string[] celle = {
                r["Sigla"]?.ToString() ?? "",
                r["Esistenza"]?.ToString() ?? "0",
                r["Cliente"]?.ToString() ?? "",
                r["Autore"]?.ToString() ?? "",
                r["Titolo"]?.ToString() ?? "",
                r["Esecutore"]?.ToString() ?? ""
                };

                curX = x;
                for (int i = 0; i < celle.Length; i++)
                {
                    // RectangleF crea un "box" invisibile. Se il testo supera la larghezza (w[i]),
                    // DrawString lo manda a capo automaticamente.
                    RectangleF rect = new RectangleF(curX, y, w[i] - 5, 100);
                    g.DrawString(celle[i], fBody, Brushes.Black, rect);

                    // misura quanto è diventato alto il testo in questo box
                    SizeF s = g.MeasureString(celle[i], fBody, (int)w[i]);
                    if (s.Height > maxH) maxH = s.Height; // Memorizza l'altezza della cella più alta

                    curX += w[i];
                }

                y += maxH + 4; // La prossima riga partirà esattamente sotto quella appena scritta
                _rigaStampata++; // Segna che questo disco è stato fatto

                // Se Y supera il limite basso del foglio, interrompi e chiedi una nuova pagina
                if (y > e.MarginBounds.Bottom - 20) { e.HasMorePages = true; return; }
            }

            // Se arriviamo qui, i dati sono finiti
            e.HasMorePages = false;
            _rigaStampata = 0; // Reset totale per la prossima volta che si aprirà la finestra
            _numeroPagina = 0; // Così stampando dall'anteprima la numerazione riparte da 1
        }

        private void CampoBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { ConfermaStampaButton_Click(sender, e); }
        }

        private void AnnullaStampaButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
