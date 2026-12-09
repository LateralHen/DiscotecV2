using Microsoft.Data.Sqlite;
using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;

namespace Discotec2.Forms
{
    public partial class RecArticoloForm : Form
    {
        // Variabili
        private const string ConnectionString = @"Data Source=C:\Discotec\Discotec.db;";
        private string _codiceArticolo;
        private bool _isEditable; // true = Scrittura (Nuovo/Modifica), false = Sola Lettura

        // Costruttore

        public RecArticoloForm(string codice, bool isEditable)
        {
            InitializeComponent();
            _codiceArticolo = codice;
            _isEditable = isEditable;
        }

        // Eventi

        private void RecArticoloForm_Load(object sender, EventArgs e)
        {
            // 1. Configurazione Interfaccia
            if (_isEditable)
            {
                AttivaCampi(); // Toglie i ReadOnly
                ConfermaButton.Visible = true;
            }
            else
            {
                DisattivaCampi(); // Mette i ReadOnly
                ConfermaButton.Visible = false;
            }

            // 2. Gestione Dati
            if (!string.IsNullOrEmpty(_codiceArticolo))
            {
                CaricaDatiArticolo(); // Carica se il codice esiste (Visualizza o Modifica)
                TitoloForm.Text = _isEditable ? "Modifica Articolo" : "Dettaglio Articolo";
            }
            else
            {
                // Se il codice è vuoto, siamo in modalità "Nuovo"
                TitoloForm.Text = "Nuovo Articolo";
                txtCodiceBarre.Focus();
            }
        }

        private void RecArticoloForm_KeyDown(object sender, KeyEventArgs e)
        {
            // --- TASTO M PER MODIFICA ---
            if (e.KeyCode == Keys.M && !_isEditable)
            {
                // 1. Blocca la scrittura della "m" nel controllo
                e.SuppressKeyPress = true;
                e.Handled = true;

                // 2. Attiva la modalità modifica
                AttivaCampi();
                ConfermaButton.Visible = true;
            }
            if (e.KeyCode == Keys.Escape)
            {
                if (_isEditable && !IsNuovoArticolo)
                {
                    // Se stavo modificando, magari chiedo conferma o semplicemente disattivo
                    DisattivaCampi();
                    ConfermaButton.Visible = false;
                    CaricaDatiArticolo(); // Ricarico i dati originali per annullare le scritte
                }
                else
                {
                    this.Close(); // Sola lettura o nuovo articolo: chiudo il form
                }
            }
        }

        // Metodi

        private void AttivaCampi()
        {
            // attiva tutti i textbox per la modifica
            _isEditable = true;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox txt)
                {
                    txt.ReadOnly = false;
                }
            }
            // Il codice si scrive solo per un articolo nuovo: in modifica identifica il record
            txtCodiceBarre.ReadOnly = !IsNuovoArticolo;
        }

        // Legge un numero intero da un campo: vuoto = 0, accetta anche "5,0" / "5.0"
        private static bool LeggiIntero(TextBox box, string nomeCampo, out int valore)
        {
            valore = 0;
            string testo = box.Text.Trim().Replace(",", ".");
            if (string.IsNullOrEmpty(testo)) return true;

            if (double.TryParse(testo, NumberStyles.Float, CultureInfo.InvariantCulture, out double numero)
                && numero == Math.Floor(numero) && numero >= int.MinValue && numero <= int.MaxValue)
            {
                valore = (int)numero;
                return true;
            }

            MessageBox.Show($"Il campo {nomeCampo} deve contenere un numero intero.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Focus();
            return false;
        }

        // Senza codice di partenza la scheda è stata aperta con "Nuovo"
        private bool IsNuovoArticolo => string.IsNullOrEmpty(_codiceArticolo);

        private void DisattivaCampi()
        {
            // disattiva tutti i textbox per la visualizzazione
            _isEditable = false;
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is TextBox txt)
                {
                    txt.ReadOnly = true;
                }
            }
        }

        private void CaricaDatiArticolo()
        {
            try
            {
                using (var cn = new SqliteConnection(ConnectionString))
                {
                    cn.Open();
                    string sql = "SELECT * FROM Articoli WHERE Codice = @cod";
                    using (var cmd = new SqliteCommand(sql, cn))
                    {
                        cmd.Parameters.AddWithValue("@cod", _codiceArticolo);

                        using (var dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                                // Titolo in alto
                                //TitoloForm.Text = "Dettagli Codice: " + _codiceArticolo;

                                // --- IDENTIFICAZIONE ---

                                // Prendiamo il codice, togliamo eventuali decimali (.0) e portiamolo a 13 cifre
                                string codicePuro = (dr["Codice"].ToString() ?? "").Split('.')[0]; // Toglie il .0 se presente
                                txtCodiceBarre.Text = codicePuro.PadLeft(13, '0'); // Aggiunge zeri fino a 13 caratteri
                                MarcaBox.Text = dr["Marca"]?.ToString();
                                SiglaBox.Text = dr["Sigla"]?.ToString();

                                // --- ARTISTICA ---
                                AutoreBox.Text = dr["Autore"]?.ToString();
                                EsecutoreBox.Text = dr["Esecutore"]?.ToString();
                                TitoloBox.Text = dr["Titolo"]?.ToString();

                                // --- SUPPORTO E LOGISTICA ---
                                txtTipo.Text = dr["Tipo"]?.ToString();
                                txtQuantitaSupporti.Text = dr["Quantità"]?.ToString();
                                DistribuzioneBox.Text = dr["Distribuzione"]?.ToString();
                                txtCollocazione.Text = dr["Collocazione"]?.ToString();

                                // --- DATE E CATEGORIA ---
                                txtDataDisco.Text = dr["DataFC"]?.ToString();
                                txtDataUscita.Text = dr["DataUscita"]?.ToString();
                                txtGenere.Text = dr["Genere"]?.ToString();

                                // --- CONTABILITÀ E MAGAZZINO ---
                                txtEsistenza.Text = dr["Esistenza"]?.ToString();
                                txtScorta.Text = dr["Scorta"]?.ToString();
                                txtCliente.Text = dr["Cliente"]?.ToString();

                                // --- PREZZI E FISCALITÀ ---

                                // Gestione Prezzo Vendita
                                if (dr["PrezzoVendita"] != DBNull.Value)
                                {
                                    // Leggo "19.70" e mostro "19,70"
                                    txtPrezzoVendita.Text = (dr["PrezzoVendita"].ToString() ?? "").Replace(".", ",");
                                }

                                // Gestione Prezzo Listino (Uniformato al precedente)
                                if (dr["PrezzoListino"] != DBNull.Value)
                                {
                                    // Leggo "15.00" e mostro "15,00"
                                    txtPrezzoListino.Text = (dr["PrezzoListino"].ToString() ?? "").Replace(".", ",");
                                }

                                txtIVA.Text = dr["Iva"]?.ToString();
                            }
                            
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore durante il caricamento: " + ex.Message);
            }
        }

        private void AnnullaButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ConfermaButton_Click(object sender, EventArgs e)
        {
            if (_isEditable)
            {
                // --- VALIDAZIONE DEI CAMPI NUMERICI ---
                if (!LeggiIntero(txtEsistenza, "Esistenza", out int esistenza) ||
                    !LeggiIntero(txtScorta, "Scorta", out int scorta) ||
                    !LeggiIntero(txtQuantitaSupporti, "Quantità", out int quantita))
                {
                    return;
                }

                bool nuovo = IsNuovoArticolo;
                object codiceDb;

                if (nuovo)
                {
                    string codiceScritto = txtCodiceBarre.Text.Trim();
                    if (string.IsNullOrEmpty(codiceScritto))
                    {
                        MessageBox.Show("Inserisci il codice dell'articolo.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtCodiceBarre.Focus();
                        return;
                    }
                    // I codici a barre numerici si salvano come numero (senza gli zeri iniziali),
                    // come quelli già presenti in archivio
                    codiceDb = long.TryParse(codiceScritto, NumberStyles.None, CultureInfo.InvariantCulture, out long codiceNum)
                        ? codiceNum
                        : codiceScritto;
                }
                else
                {
                    // Usiamo il codice originale per l'identificazione (senza i 13 zeri aggiunti)
                    codiceDb = _codiceArticolo;
                }

                try
                {
                    using (var cn = new SqliteConnection(ConnectionString))
                    {
                        cn.Open();

                        if (nuovo)
                        {
                            using (var check = new SqliteCommand("SELECT COUNT(*) FROM Articoli WHERE Codice = @cod", cn))
                            {
                                check.Parameters.AddWithValue("@cod", codiceDb);
                                if (Convert.ToInt64(check.ExecuteScalar()) > 0)
                                {
                                    MessageBox.Show("Esiste già un articolo con questo codice.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                    txtCodiceBarre.Focus();
                                    return;
                                }
                            }
                        }

                        // Usiamo una query parametrizzata per la massima sicurezza
                        string sql = nuovo
                            ? @"INSERT INTO Articoli
                                (Codice, Marca, Sigla, Autore, Esecutore, Titolo, Distribuzione, Collocazione,
                                 Genere, Iva, PrezzoVendita, PrezzoListino,
                                 Tipo, ""Quantità"", DataFC, DataUscita, Esistenza, Scorta, Cliente)
                               VALUES
                                (@cod, @marca, @sigla, @autore, @esecutore, @titolo, @dist, @coll,
                                 @gen, @iva, @prezzoV, @prezzoL,
                                 @tipo, @qta, @dataFC, @dataUscita, @esist, @scorta, @cliente)"
                            : @"UPDATE Articoli SET
                                Marca = @marca, Sigla = @sigla, Autore = @autore,
                                Esecutore = @esecutore, Titolo = @titolo,
                                Distribuzione = @dist, Collocazione = @coll,
                                Genere = @gen, Iva = @iva,
                                PrezzoVendita = @prezzoV, PrezzoListino = @prezzoL,
                                Tipo = @tipo, ""Quantità"" = @qta, DataFC = @dataFC, DataUscita = @dataUscita,
                                Esistenza = @esist, Scorta = @scorta, Cliente = @cliente
                               WHERE Codice = @cod";

                        using (var cmd = new SqliteCommand(sql, cn))
                        {
                            cmd.Parameters.AddWithValue("@tipo", txtTipo.Text);
                            cmd.Parameters.AddWithValue("@qta", quantita);
                            cmd.Parameters.AddWithValue("@dataFC", txtDataDisco.Text);
                            cmd.Parameters.AddWithValue("@dataUscita", txtDataUscita.Text);
                            cmd.Parameters.AddWithValue("@esist", esistenza);
                            cmd.Parameters.AddWithValue("@scorta", scorta);
                            cmd.Parameters.AddWithValue("@cliente", txtCliente.Text);
                            // Mappatura parametri dai TextBox
                            cmd.Parameters.AddWithValue("@marca", MarcaBox.Text);
                            cmd.Parameters.AddWithValue("@sigla", SiglaBox.Text);
                            cmd.Parameters.AddWithValue("@autore", AutoreBox.Text);
                            cmd.Parameters.AddWithValue("@esecutore", EsecutoreBox.Text);
                            cmd.Parameters.AddWithValue("@titolo", TitoloBox.Text);
                            cmd.Parameters.AddWithValue("@dist", DistribuzioneBox.Text);
                            cmd.Parameters.AddWithValue("@coll", txtCollocazione.Text);
                            cmd.Parameters.AddWithValue("@gen", txtGenere.Text);
                            cmd.Parameters.AddWithValue("@iva", txtIVA.Text);

                            //---------- PREZZI ----------

                            // 1. Recupero il testo grezzo dai TextBox
                            string pV_grezzo = txtPrezzoVendita.Text.Trim();
                            string pL_grezzo = txtPrezzoListino.Text.Trim();

                            // 2. Normalizzazione: trasformo la virgola in punto. 
                            // Se c'è già il punto, rimane punto. Se c'è la virgola, diventa punto.
                            pV_grezzo = pV_grezzo.Replace(",", ".");
                            pL_grezzo = pL_grezzo.Replace(",", ".");

                            // 3. Validazione opzionale: se l'utente ha lasciato vuoto o scritto testo a caso, salviamo "0.00"
                            if (!double.TryParse(pV_grezzo, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                                pV_grezzo = "0.00";
                            if (!double.TryParse(pL_grezzo, NumberStyles.Any, CultureInfo.InvariantCulture, out _))
                                pL_grezzo = "0.00";

                            // 4. Invio al DB come STRINGA standardizzata
                            cmd.Parameters.AddWithValue("@prezzoV", pV_grezzo);
                            cmd.Parameters.AddWithValue("@prezzoL", pL_grezzo);


                            cmd.Parameters.AddWithValue("@cod", codiceDb);

                            int righe = cmd.ExecuteNonQuery();
                            if (righe == 0)
                            {
                                MessageBox.Show("Nessun articolo è stato salvato: codice non trovato nel database.", "Attenzione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                return;
                            }
                        }
                    }

                    if (nuovo)
                    {
                        // Da qui in poi la scheda lavora sull'articolo appena creato
                        _codiceArticolo = Convert.ToString(codiceDb, CultureInfo.InvariantCulture) ?? "";
                        TitoloForm.Text = "Dettaglio Articolo";
                    }

                    DisattivaCampi();
                    ConfermaButton.Visible = false;
                    MessageBox.Show(nuovo ? "Nuovo articolo salvato nel database!" : "Modifiche salvate correttamente nel database!",
                        "Salvataggio", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Errore durante il salvataggio: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}