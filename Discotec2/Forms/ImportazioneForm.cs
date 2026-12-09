using System.Data;
using System.Text;
using Discotec2.Data.Importazione;

namespace Discotec2.Forms
{
    /// <summary>
    /// Procedura guidata "Servizio -> Importa da database esterno".
    /// 1. Sorgente: Access (.mdb/.accdb), Excel, file di testo CSV/TXT o un altro database SQLite.
    /// 2. Tabella: quale tabella della sorgente importare e in quale tabella di Discotec.db (o in una nuova).
    /// 3. Mappatura: colonna per colonna, da dove prendere il dato e come convertirlo.
    /// 4. Esecuzione: prova senza salvare oppure importazione vera (con copia di sicurezza automatica).
    /// La finestra è costruita interamente da codice (niente Designer), come FornitoriElencoForm.
    /// </summary>
    public class ImportazioneForm : Form
    {
        private const string VoceNuovaTabella = "(nuova tabella...)";
        private const string VoceNessuna = "(nessuna)";

        private int _passo;
        private ISorgenteDati? _sorgente;
        private IReadOnlyList<string> _colonneSorgente = Array.Empty<string>();
        private List<string> _tabelleDestinazione = new();
        private List<InfoColonna> _colonneDestinazione = new();
        private Dictionary<string, string> _esempi = new(StringComparer.OrdinalIgnoreCase);
        private CancellationTokenSource? _annulla;
        private bool _inEsecuzione;

        // ---- struttura generale
        private readonly Label TitoloLabel = new();
        private readonly Panel[] Passi = { new Panel(), new Panel(), new Panel(), new Panel() };
        private readonly Button IndietroButton = new();
        private readonly Button AvantiButton = new();
        private readonly Button ChiudiButton = new();

        // ---- passo 1: sorgente
        private readonly RadioButton AccessRadio = new();
        private readonly RadioButton ExcelRadio = new();
        private readonly RadioButton CsvRadio = new();
        private readonly RadioButton SqliteRadio = new();
        private readonly TextBox FileBox = new();
        private readonly TextBox PasswordBox = new();
        private readonly ComboBox SeparatoreCombo = new();
        private readonly ComboBox CodificaCombo = new();
        private readonly CheckBox IntestazioneCheck = new();
        private readonly TextBox DatabaseBox = new();
        private readonly GroupBox OpzioniTestoGroup = new();

        // ---- passo 2: tabelle
        private readonly ListBox TabelleList = new();
        private readonly DataGridView AnteprimaSorgenteGrid = new();
        private readonly ComboBox DestinazioneCombo = new();
        private readonly TextBox NuovaTabellaBox = new();
        private readonly Label NuovaTabellaLabel = new();
        private readonly Label InfoTabellaLabel = new();

        // ---- passo 3: mappatura
        private readonly DataGridView MappaturaGrid = new();
        private readonly ComboBox ModalitaCombo = new();
        private readonly ComboBox ChiaveCombo = new();
        private readonly CheckBox SaltaVuoteCheck = new();
        private readonly DataGridView AnteprimaRisultatoGrid = new();
        private bool _nuovaTabella;

        // ---- passo 4: esecuzione
        private readonly Label RiepilogoLabel = new();
        private readonly CheckBox FermatiCheck = new();
        private readonly Button ProvaButton = new();
        private readonly Button ImportaButton = new();
        private readonly Button AnnullaImportButton = new();
        private readonly Button SalvaRegistroButton = new();
        private readonly ProgressBar Avanzamento = new();
        private readonly Label AvanzamentoLabel = new();
        private readonly TextBox RegistroBox = new();

        public ImportazioneForm(TipoSorgente? tipoIniziale = null)
        {
            Text = "Importazione da database esterno";
            Size = new Size(1150, 760);
            MinimumSize = new Size(950, 620);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            CostruisciStruttura();
            CostruisciPassoSorgente();
            CostruisciPassoTabelle();
            CostruisciPassoMappatura();
            CostruisciPassoEsecuzione();

            switch (tipoIniziale)
            {
                case TipoSorgente.Excel: ExcelRadio.Checked = true; break;
                case TipoSorgente.Csv: CsvRadio.Checked = true; break;
                case TipoSorgente.Sqlite: SqliteRadio.Checked = true; break;
                default: AccessRadio.Checked = true; break;
            }

            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape && !_inEsecuzione) Close();
            };
            FormClosing += ImportazioneForm_FormClosing;

            MostraPasso(0);
        }

        // =====================================================================
        //  STRUTTURA
        // =====================================================================

        private void CostruisciStruttura()
        {
            TitoloLabel.Dock = DockStyle.Top;
            TitoloLabel.Height = 44;
            TitoloLabel.Font = new Font(Font.FontFamily, 13f, FontStyle.Bold);
            TitoloLabel.Padding = new Padding(12, 10, 0, 0);

            var barra = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };
            ImpostaBottone(ChiudiButton, "Chiudi", (s, e) => Close());
            ImpostaBottone(AvantiButton, "Avanti >", AvantiButton_Click);
            ImpostaBottone(IndietroButton, "< Indietro", (s, e) => MostraPasso(_passo - 1));
            barra.Controls.AddRange(new Control[] { ChiudiButton, AvantiButton, IndietroButton });

            foreach (var p in Passi)
            {
                p.Dock = DockStyle.Fill;
                p.Padding = new Padding(12);
                p.Visible = false;
                Controls.Add(p);
            }
            Controls.Add(barra);
            Controls.Add(TitoloLabel);
        }

        private static void ImpostaBottone(Button b, string testo, EventHandler click)
        {
            b.Text = testo;
            b.AutoSize = true;
            b.MinimumSize = new Size(110, 30);
            b.Click += click;
        }

        private void MostraPasso(int passo)
        {
            if (passo < 0 || passo >= Passi.Length) return;
            _passo = passo;
            for (int i = 0; i < Passi.Length; i++) Passi[i].Visible = i == passo;

            string[] titoli =
            {
                "1 di 4 – Scegli l'archivio da cui importare",
                "2 di 4 – Scegli la tabella da importare e dove metterla",
                "3 di 4 – Abbina le colonne",
                "4 di 4 – Esegui l'importazione"
            };
            TitoloLabel.Text = titoli[passo];
            IndietroButton.Enabled = passo > 0 && !_inEsecuzione;
            AvantiButton.Visible = passo < Passi.Length - 1;
            AcceptButton = passo == 0 ? AvantiButton : null;
        }

        private void AvantiButton_Click(object? sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                switch (_passo)
                {
                    case 0:
                        if (ApriSorgente()) MostraPasso(1);
                        break;
                    case 1:
                        if (PreparaMappatura()) MostraPasso(2);
                        break;
                    case 2:
                        if (ControllaMappatura()) { PreparaEsecuzione(); MostraPasso(3); }
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        // =====================================================================
        //  PASSO 1 – SORGENTE
        // =====================================================================

        private void CostruisciPassoSorgente()
        {
            var p = Passi[0];

            var tipoGroup = new GroupBox { Text = "Tipo di archivio", Location = new Point(12, 10), Size = new Size(620, 150) };
            AccessRadio.Text = "Database Access (.mdb, .accdb) – compresi i vecchi Access 2000/2003";
            ExcelRadio.Text = "Foglio Excel (.xls, .xlsx)";
            CsvRadio.Text = "File di testo CSV / TXT (archivio ASCII esportato da altri programmi)";
            SqliteRadio.Text = "Altro database SQLite (.db) – per esempio una vecchia copia di Discotec.db";
            int y = 25;
            foreach (var r in new[] { AccessRadio, ExcelRadio, CsvRadio, SqliteRadio })
            {
                r.AutoSize = true;
                r.Location = new Point(15, y);
                r.CheckedChanged += (s, e) => AggiornaOpzioniSorgente();
                tipoGroup.Controls.Add(r);
                y += 29;
            }
            p.Controls.Add(tipoGroup);

            AggiungiEtichetta(p, "File da importare:", 12, 178);
            FileBox.Location = new Point(12, 198);
            FileBox.Width = 520;
            var sfoglia = new Button { Text = "Sfoglia...", Location = new Point(540, 196), Size = new Size(92, 28) };
            sfoglia.Click += SfogliaSorgente_Click;
            p.Controls.Add(FileBox);
            p.Controls.Add(sfoglia);

            AggiungiEtichetta(p, "Password (solo per database Access protetti):", 12, 236);
            PasswordBox.Location = new Point(12, 256);
            PasswordBox.Width = 250;
            PasswordBox.UseSystemPasswordChar = true;
            p.Controls.Add(PasswordBox);

            OpzioniTestoGroup.Text = "Opzioni per file di testo ed Excel";
            OpzioniTestoGroup.Location = new Point(12, 294);
            OpzioniTestoGroup.Size = new Size(620, 110);
            AggiungiEtichetta(OpzioniTestoGroup, "Separatore:", 15, 28);
            SeparatoreCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            SeparatoreCombo.Items.AddRange(new object[] { "Automatico", "Punto e virgola ;", "Virgola ,", "Tabulazione", "Barra verticale |" });
            SeparatoreCombo.SelectedIndex = 0;
            SeparatoreCombo.Location = new Point(110, 24);
            SeparatoreCombo.Width = 170;
            AggiungiEtichetta(OpzioniTestoGroup, "Codifica:", 300, 28);
            CodificaCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            CodificaCombo.Items.AddRange(new object[] { "Automatica", "UTF-8", "Windows-1252 (ANSI)", "DOS (OEM 850)" });
            CodificaCombo.SelectedIndex = 0;
            CodificaCombo.Location = new Point(380, 24);
            CodificaCombo.Width = 200;
            IntestazioneCheck.Text = "La prima riga contiene i nomi delle colonne";
            IntestazioneCheck.Checked = true;
            IntestazioneCheck.AutoSize = true;
            IntestazioneCheck.Location = new Point(15, 66);
            OpzioniTestoGroup.Controls.AddRange(new Control[] { SeparatoreCombo, CodificaCombo, IntestazioneCheck });
            p.Controls.Add(OpzioniTestoGroup);

            AggiungiEtichetta(p, "Database del gestionale (destinazione):", 12, 422);
            DatabaseBox.Location = new Point(12, 442);
            DatabaseBox.Width = 520;
            DatabaseBox.Text = DatabaseDestinazione.PercorsoPredefinito;
            var sfogliaDb = new Button { Text = "Sfoglia...", Location = new Point(540, 440), Size = new Size(92, 28) };
            sfogliaDb.Click += (s, e) =>
            {
                using var dlg = new OpenFileDialog { Filter = FabbricaSorgenti.FiltroFile(TipoSorgente.Sqlite), Title = "Database del gestionale" };
                if (dlg.ShowDialog(this) == DialogResult.OK) DatabaseBox.Text = dlg.FileName;
            };
            p.Controls.Add(DatabaseBox);
            p.Controls.Add(sfogliaDb);

            var nota = new Label
            {
                Text = "Il file da importare non viene mai modificato: Access ed Excel vengono letti da una copia temporanea.\n" +
                       "Prima di scrivere, il programma salva una copia di sicurezza del database nella cartella \"Backup\" accanto a Discotec.db.\n" +
                       "Puoi sempre fare prima una prova senza salvare.",
                Location = new Point(12, 485),
                Size = new Size(900, 60),
                ForeColor = Color.DimGray
            };
            p.Controls.Add(nota);
        }

        private static void AggiungiEtichetta(Control contenitore, string testo, int x, int y)
        {
            contenitore.Controls.Add(new Label { Text = testo, AutoSize = true, Location = new Point(x, y) });
        }

        private TipoSorgente TipoSelezionato =>
            ExcelRadio.Checked ? TipoSorgente.Excel :
            CsvRadio.Checked ? TipoSorgente.Csv :
            SqliteRadio.Checked ? TipoSorgente.Sqlite :
            TipoSorgente.Access;

        private void AggiornaOpzioniSorgente()
        {
            PasswordBox.Enabled = AccessRadio.Checked;
            OpzioniTestoGroup.Enabled = CsvRadio.Checked || ExcelRadio.Checked;
            SeparatoreCombo.Enabled = CodificaCombo.Enabled = CsvRadio.Checked;
        }

        private void SfogliaSorgente_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = FabbricaSorgenti.FiltroFile(TipoSelezionato),
                Title = "Scegli il file da importare"
            };
            if (File.Exists(FileBox.Text)) dlg.InitialDirectory = Path.GetDirectoryName(FileBox.Text);
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                FileBox.Text = dlg.FileName;
                // Se il tipo di file è evidente dall'estensione, selezioniamo il tipo giusto
                switch (Path.GetExtension(dlg.FileName).ToLowerInvariant())
                {
                    case ".mdb": case ".accdb": AccessRadio.Checked = true; break;
                    case ".xls": case ".xlsx": case ".xlsm": ExcelRadio.Checked = true; break;
                    case ".csv": case ".txt": case ".tsv": case ".asc": CsvRadio.Checked = true; break;
                    case ".db": case ".sqlite": case ".sqlite3": SqliteRadio.Checked = true; break;
                }
            }
        }

        private bool ApriSorgente()
        {
            string file = FileBox.Text.Trim().Trim('"');
            string db = DatabaseBox.Text.Trim().Trim('"');

            if (file.Length == 0)
            {
                MessageBox.Show("Scegli il file da importare.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!File.Exists(db) && !ProponiCreazioneDatabase(db))
            {
                return false;
            }
            if (string.Equals(Path.GetFullPath(file), Path.GetFullPath(db), StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Il file da importare è lo stesso database del gestionale.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            var opzioni = new OpzioniSorgente
            {
                Password = PasswordBox.Text.Length > 0 ? PasswordBox.Text : null,
                PrimaRigaIntestazione = IntestazioneCheck.Checked,
                Separatore = SeparatoreCombo.SelectedIndex switch { 1 => ';', 2 => ',', 3 => '\t', 4 => '|', _ => null },
                Codifica = CodificaCombo.SelectedIndex switch
                {
                    1 => new UTF8Encoding(false),
                    2 => CodificaAnsi(1252),
                    3 => CodificaAnsi(850),
                    _ => null
                }
            };

            _sorgente?.Dispose();
            _sorgente = null;
            _sorgente = FabbricaSorgenti.Apri(TipoSelezionato, file, opzioni);

            var tabelle = _sorgente.ElencoTabelle();
            if (tabelle.Count == 0)
            {
                MessageBox.Show("Nel file non è stata trovata nessuna tabella da importare.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            TabelleList.Items.Clear();
            foreach (string t in tabelle) TabelleList.Items.Add(t);

            _tabelleDestinazione = DatabaseDestinazione.ElencoTabelle(db);
            DestinazioneCombo.Items.Clear();
            foreach (string t in _tabelleDestinazione) DestinazioneCombo.Items.Add(t);
            DestinazioneCombo.Items.Add(VoceNuovaTabella);

            InfoTabellaLabel.Text = _sorgente.Descrizione;
            TabelleList.SelectedIndex = 0;
            return true;
        }

        /// <summary>
        /// Il database del gestionale non c'è (per esempio su un PC nuovo): proponiamo di crearlo vuoto,
        /// con la tabella Articoli, così l'importazione può riempirlo. Restituisce true se ora esiste.
        /// </summary>
        private bool ProponiCreazioneDatabase(string db)
        {
            var risposta = MessageBox.Show(
                $"Il database del gestionale non esiste ancora:\n{db}\n\n" +
                "Vuoi crearlo adesso, vuoto, con la tabella Articoli del gestionale?\n" +
                "Poi potrai riempirlo con i dati del file da importare.\n\n" +
                "Sì = crea il database nuovo\n" +
                "No = indica un altro file con \"Sfoglia...\" accanto a \"Database del gestionale\"",
                "Database del gestionale non trovato", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (risposta != DialogResult.Yes)
            {
                DatabaseBox.Focus();
                return false;
            }

            DatabaseDestinazione.CreaDatabaseVuoto(db);
            MessageBox.Show($"Database creato:\n{db}", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private static Encoding CodificaAnsi(int codePage)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(codePage);
        }

        // =====================================================================
        //  PASSO 2 – TABELLE
        // =====================================================================

        private void CostruisciPassoTabelle()
        {
            var p = Passi[1];

            var sinistra = new Panel { Dock = DockStyle.Left, Width = 290, Padding = new Padding(0, 0, 10, 0) };
            var etichettaTabelle = new Label { Text = "Tabelle nel file:", Dock = DockStyle.Top, Height = 22 };
            TabelleList.Dock = DockStyle.Fill;
            TabelleList.IntegralHeight = false;
            TabelleList.SelectedIndexChanged += TabelleList_SelectedIndexChanged;
            sinistra.Controls.Add(TabelleList);
            sinistra.Controls.Add(etichettaTabelle);

            var sotto = new Panel { Dock = DockStyle.Bottom, Height = 80 };
            AggiungiEtichetta(sotto, "Importa nella tabella del gestionale:", 0, 14);
            DestinazioneCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            DestinazioneCombo.Location = new Point(240, 10);
            DestinazioneCombo.Width = 260;
            DestinazioneCombo.SelectedIndexChanged += (s, e) =>
            {
                bool nuova = (DestinazioneCombo.SelectedItem as string) == VoceNuovaTabella;
                NuovaTabellaBox.Visible = NuovaTabellaLabel.Visible = nuova;
                if (nuova && NuovaTabellaBox.Text.Length == 0) NuovaTabellaBox.Text = TabelleList.SelectedItem as string ?? string.Empty;
            };
            NuovaTabellaLabel.Text = "Nome nuova tabella:";
            NuovaTabellaLabel.AutoSize = true;
            NuovaTabellaLabel.Location = new Point(520, 14);
            NuovaTabellaBox.Location = new Point(650, 10);
            NuovaTabellaBox.Width = 220;
            NuovaTabellaBox.Visible = NuovaTabellaLabel.Visible = false;
            InfoTabellaLabel.AutoSize = true;
            InfoTabellaLabel.ForeColor = Color.DimGray;
            InfoTabellaLabel.Location = new Point(0, 48);
            sotto.Controls.AddRange(new Control[] { DestinazioneCombo, NuovaTabellaLabel, NuovaTabellaBox, InfoTabellaLabel });

            var etichettaAnteprima = new Label { Text = "Anteprima dei dati (prime 100 righe):", Dock = DockStyle.Top, Height = 22 };
            ImpostaGrigliaSolaLettura(AnteprimaSorgenteGrid);

            var destra = new Panel { Dock = DockStyle.Fill };
            destra.Controls.Add(AnteprimaSorgenteGrid);
            destra.Controls.Add(etichettaAnteprima);

            p.Controls.Add(destra);
            p.Controls.Add(sinistra);
            p.Controls.Add(sotto);
        }

        private static void ImpostaGrigliaSolaLettura(DataGridView g)
        {
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        }

        private string TabellaSorgenteSelezionata => TabelleList.SelectedItem as string ?? string.Empty;

        private void TabelleList_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_sorgente == null || TabelleList.SelectedItem == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                string tabella = TabellaSorgenteSelezionata;
                _colonneSorgente = _sorgente.ElencoColonne(tabella);

                var dt = new DataTable();
                foreach (string c in _colonneSorgente)
                {
                    string nome = c;
                    int n = 2;
                    while (dt.Columns.Contains(nome)) nome = $"{c} ({n++})";
                    dt.Columns.Add(nome, typeof(string));
                }

                _esempi = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                int righe = 0;
                foreach (var riga in _sorgente.LeggiRighe(tabella))
                {
                    if (righe++ >= 100) break;
                    var r = dt.NewRow();
                    for (int i = 0; i < riga.Length && i < dt.Columns.Count; i++)
                    {
                        string testo = riga[i] == null ? string.Empty : Trasformazioni.ComeTesto(riga[i]!);
                        r[i] = testo;
                        if (testo.Length > 0 && !_esempi.ContainsKey(_colonneSorgente[i])) _esempi[_colonneSorgente[i]] = testo;
                    }
                    dt.Rows.Add(r);
                }
                AnteprimaSorgenteGrid.DataSource = dt;

                long? totale = _sorgente.ContaRighe(tabella);
                InfoTabellaLabel.Text = $"{_sorgente.Descrizione} – tabella \"{tabella}\": {_colonneSorgente.Count} colonne" +
                                        (totale.HasValue ? $", {totale} righe" : string.Empty);

                // Proposta di destinazione: tabella con lo stesso nome, altrimenti Articoli se esiste
                string? proposta = _tabelleDestinazione.FirstOrDefault(t => string.Equals(t, tabella, StringComparison.OrdinalIgnoreCase))
                                   ?? _tabelleDestinazione.FirstOrDefault(t => t.Equals("Articoli", StringComparison.OrdinalIgnoreCase));
                if (DestinazioneCombo.SelectedIndex < 0 || proposta != null && string.Equals(proposta, tabella, StringComparison.OrdinalIgnoreCase))
                {
                    DestinazioneCombo.SelectedItem = proposta ?? VoceNuovaTabella;
                }
                if (NuovaTabellaBox.Visible) NuovaTabellaBox.Text = tabella;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Impossibile leggere la tabella:\n{ex.Message}", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private bool PreparaMappatura()
        {
            if (_sorgente == null || TabelleList.SelectedItem == null)
            {
                MessageBox.Show("Scegli una tabella da importare.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (DestinazioneCombo.SelectedItem is not string destinazione)
            {
                MessageBox.Show("Scegli la tabella del gestionale in cui importare.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            Mappatura m;
            if (destinazione == VoceNuovaTabella)
            {
                string nome = NuovaTabellaBox.Text.Trim();
                if (nome.Length == 0)
                {
                    MessageBox.Show("Scrivi il nome della nuova tabella.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                if (_tabelleDestinazione.Contains(nome, StringComparer.OrdinalIgnoreCase))
                {
                    MessageBox.Show($"La tabella \"{nome}\" esiste già: selezionala dall'elenco.", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
                _colonneDestinazione = new List<InfoColonna>();
                m = Mappatura.PerNuovaTabella(TabellaSorgenteSelezionata, _colonneSorgente, nome);
            }
            else
            {
                _colonneDestinazione = DatabaseDestinazione.ElencoColonne(DatabaseBox.Text.Trim().Trim('"'), destinazione);
                m = Mappatura.Automatica(TabellaSorgenteSelezionata, _colonneSorgente, destinazione, _colonneDestinazione);
            }

            MostraMappatura(m);
            return true;
        }

        // =====================================================================
        //  PASSO 3 – MAPPATURA
        // =====================================================================

        private void CostruisciPassoMappatura()
        {
            var p = Passi[2];

            var opzioni = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 76, WrapContents = true };
            opzioni.Controls.Add(new Label { Text = "Modalità:", AutoSize = true, Margin = new Padding(0, 8, 0, 0) });
            ModalitaCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            ModalitaCombo.Width = 320;
            foreach (var mod in Enum.GetValues<ModalitaImportazione>()) ModalitaCombo.Items.Add(Mappatura.Descrizione(mod));
            opzioni.Controls.Add(ModalitaCombo);

            opzioni.Controls.Add(new Label { Text = "Colonna chiave:", AutoSize = true, Margin = new Padding(12, 8, 0, 0) });
            ChiaveCombo.DropDownStyle = ComboBoxStyle.DropDownList;
            ChiaveCombo.Width = 170;
            opzioni.Controls.Add(ChiaveCombo);

            SaltaVuoteCheck.Text = "Salta le righe vuote";
            SaltaVuoteCheck.AutoSize = true;
            SaltaVuoteCheck.Margin = new Padding(12, 6, 0, 0);
            opzioni.Controls.Add(SaltaVuoteCheck);
            opzioni.SetFlowBreak(SaltaVuoteCheck, true);

            var abbina = new Button { Text = "Abbina automaticamente", AutoSize = true };
            abbina.Click += (s, e) =>
            {
                try
                {
                    PreparaMappatura();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };
            var anteprima = new Button { Text = "Anteprima risultato", AutoSize = true };
            anteprima.Click += AnteprimaRisultato_Click;
            var salva = new Button { Text = "Salva mappatura...", AutoSize = true };
            salva.Click += SalvaMappatura_Click;
            var carica = new Button { Text = "Carica mappatura...", AutoSize = true };
            carica.Click += CaricaMappatura_Click;
            opzioni.Controls.AddRange(new Control[] { abbina, anteprima, salva, carica });

            ConfiguraGrigliaMappatura();

            var divisore = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
            divisore.Panel1.Controls.Add(MappaturaGrid);
            var etichetta = new Label { Text = "Anteprima di come verranno scritti i dati (premi \"Anteprima risultato\"; ⚠ = valore non convertibile):", Dock = DockStyle.Top, Height = 22 };
            ImpostaGrigliaSolaLettura(AnteprimaRisultatoGrid);
            divisore.Panel2.Controls.Add(AnteprimaRisultatoGrid);
            divisore.Panel2.Controls.Add(etichetta);

            p.Controls.Add(divisore);
            p.Controls.Add(opzioni);
            p.Resize += (s, e) =>
            {
                if (divisore.Height > 200) divisore.SplitterDistance = (int)(divisore.Height * 0.6);
            };
        }

        private void ConfiguraGrigliaMappatura()
        {
            var g = MappaturaGrid;
            g.Dock = DockStyle.Fill;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.RowHeadersVisible = false;
            g.EditMode = DataGridViewEditMode.EditOnEnter;
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            g.Columns.Add(new DataGridViewTextBoxColumn { Name = "colDest", HeaderText = "Colonna del gestionale", FillWeight = 20 });
            g.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTipo", HeaderText = "Tipo", ReadOnly = true, FillWeight = 9 });
            var tipoNuova = new DataGridViewComboBoxColumn { Name = "colTipoNuova", HeaderText = "Tipo", FillWeight = 9, FlatStyle = FlatStyle.Flat };
            tipoNuova.Items.AddRange("TEXT", "INTEGER", "REAL");
            g.Columns.Add(tipoNuova);
            g.Columns.Add(new DataGridViewComboBoxColumn { Name = "colSorg", HeaderText = "Prendi dalla colonna", FillWeight = 22, FlatStyle = FlatStyle.Flat });
            g.Columns.Add(new DataGridViewTextBoxColumn { Name = "colEsempio", HeaderText = "Esempio dal file", ReadOnly = true, FillWeight = 20 });
            g.Columns.Add(new DataGridViewTextBoxColumn { Name = "colFisso", HeaderText = "Valore fisso (se vuoto)", FillWeight = 13 });
            var trasf = new DataGridViewComboBoxColumn { Name = "colTrasf", HeaderText = "Conversione", FillWeight = 16, FlatStyle = FlatStyle.Flat };
            foreach (var t in Trasformazioni.Tutte) trasf.Items.Add(Trasformazioni.Descrizione(t));
            g.Columns.Add(trasf);

            g.Columns["colEsempio"]!.DefaultCellStyle.ForeColor = Color.DimGray;

            // I valori dei combo vengono confermati subito, così l'esempio si aggiorna
            g.CurrentCellDirtyStateChanged += (s, e) =>
            {
                if (g.IsCurrentCellDirty && g.CurrentCell is DataGridViewComboBoxCell) g.CommitEdit(DataGridViewDataErrorContexts.Commit);
            };
            g.CellValueChanged += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex == g.Columns["colSorg"]!.Index)
                {
                    string? sorg = g.Rows[e.RowIndex].Cells["colSorg"].Value as string;
                    g.Rows[e.RowIndex].Cells["colEsempio"].Value = EsempioPer(sorg);
                }
            };
            g.DataError += (s, e) => e.ThrowException = false;
        }

        private string EsempioPer(string? colonnaSorgente) =>
            !string.IsNullOrEmpty(colonnaSorgente) && _esempi.TryGetValue(colonnaSorgente, out var v) ? v : string.Empty;

        private void MostraMappatura(Mappatura m)
        {
            _nuovaTabella = m.CreaNuovaTabella;
            var g = MappaturaGrid;
            g.Rows.Clear();

            var colSorg = (DataGridViewComboBoxColumn)g.Columns["colSorg"]!;
            colSorg.Items.Clear();
            colSorg.Items.Add(string.Empty);
            foreach (string c in _colonneSorgente) colSorg.Items.Add(c);

            g.Columns["colDest"]!.ReadOnly = !_nuovaTabella;
            g.Columns["colTipo"]!.Visible = !_nuovaTabella;
            g.Columns["colTipoNuova"]!.Visible = _nuovaTabella;

            foreach (var c in m.Colonne)
            {
                string tipo = _colonneDestinazione.FirstOrDefault(d => d.Nome == c.Destinazione)?.Tipo ?? string.Empty;
                string sorgente = c.Sorgente != null && _colonneSorgente.Contains(c.Sorgente) ? c.Sorgente : string.Empty;
                int i = g.Rows.Add();
                var r = g.Rows[i];
                r.Cells["colDest"].Value = c.Destinazione;
                r.Cells["colTipo"].Value = tipo;
                r.Cells["colTipoNuova"].Value = c.TipoNuovaColonna is "INTEGER" or "REAL" ? c.TipoNuovaColonna : "TEXT";
                r.Cells["colSorg"].Value = sorgente;
                r.Cells["colEsempio"].Value = EsempioPer(sorgente);
                r.Cells["colFisso"].Value = c.ValoreFisso ?? string.Empty;
                r.Cells["colTrasf"].Value = Trasformazioni.Descrizione(c.Trasformazione);
            }

            ChiaveCombo.Items.Clear();
            ChiaveCombo.Items.Add(VoceNessuna);
            foreach (var c in m.Colonne) ChiaveCombo.Items.Add(c.Destinazione);
            ChiaveCombo.SelectedItem = !string.IsNullOrEmpty(m.ColonnaChiave) && ChiaveCombo.Items.Contains(m.ColonnaChiave) ? m.ColonnaChiave : VoceNessuna;

            ModalitaCombo.SelectedIndex = (int)(_nuovaTabella ? ModalitaImportazione.Aggiungi : m.Modalita);
            ModalitaCombo.Enabled = !_nuovaTabella;
            SaltaVuoteCheck.Checked = m.SaltaRigheVuote;
            AnteprimaRisultatoGrid.DataSource = null;
        }

        private Mappatura LeggiMappatura()
        {
            MappaturaGrid.EndEdit();
            var m = new Mappatura
            {
                TabellaSorgente = TabellaSorgenteSelezionata,
                TabellaDestinazione = _nuovaTabella ? NuovaTabellaBox.Text.Trim() : DestinazioneCombo.SelectedItem as string ?? string.Empty,
                CreaNuovaTabella = _nuovaTabella,
                Modalita = (ModalitaImportazione)Math.Max(0, ModalitaCombo.SelectedIndex),
                ColonnaChiave = ChiaveCombo.SelectedItem as string is string k && k != VoceNessuna ? k : null,
                SaltaRigheVuote = SaltaVuoteCheck.Checked
            };

            foreach (DataGridViewRow r in MappaturaGrid.Rows)
            {
                string sorg = r.Cells["colSorg"].Value as string ?? string.Empty;
                string fisso = r.Cells["colFisso"].Value?.ToString() ?? string.Empty;
                m.Colonne.Add(new ColonnaMappata
                {
                    Destinazione = (r.Cells["colDest"].Value?.ToString() ?? string.Empty).Trim(),
                    Sorgente = sorg.Length > 0 ? sorg : null,
                    ValoreFisso = fisso.Length > 0 ? fisso : null,
                    Trasformazione = Trasformazioni.DaDescrizione(r.Cells["colTrasf"].Value as string),
                    TipoNuovaColonna = r.Cells["colTipoNuova"].Value as string ?? "TEXT"
                });
            }

            // Nelle tabelle nuove la chiave segue il nome (eventualmente modificato) della colonna
            if (m.ColonnaChiave != null && !m.Colonne.Any(c => c.Destinazione == m.ColonnaChiave)) m.ColonnaChiave = null;
            return m;
        }

        private bool ControllaMappatura()
        {
            var m = LeggiMappatura();
            var problemi = MotoreImportazione.Verifica(m, _colonneSorgente, _tabelleDestinazione);
            if (problemi.Count > 0)
            {
                MessageBox.Show("Prima di continuare correggi:\n\n• " + string.Join("\n• ", problemi), "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Colonne obbligatorie del gestionale lasciate vuote
            var obbligatorie = _colonneDestinazione
                .Where(c => c.NonNullo && !m.Colonne.Any(x => x.Destinazione == c.Nome && x.Usata))
                .Select(c => c.Nome).ToList();
            if (obbligatorie.Count > 0 && m.Modalita != ModalitaImportazione.SoloAggiorna)
            {
                var r = MessageBox.Show(
                    $"Queste colonne sono obbligatorie ma non hanno un valore: {string.Join(", ", obbligatorie)}.\nLe righe nuove potrebbero essere rifiutate. Continuare?",
                    "Importazione", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes) return false;
            }
            return true;
        }

        private void AnteprimaRisultato_Click(object? sender, EventArgs e)
        {
            if (_sorgente == null) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                AnteprimaRisultatoGrid.DataSource = MotoreImportazione.Anteprima(_sorgente, LeggiMappatura());
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Anteprima", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void SalvaMappatura_Click(object? sender, EventArgs e)
        {
            var m = LeggiMappatura();
            using var dlg = new SaveFileDialog
            {
                Filter = "Mappatura importazione (*.json)|*.json",
                InitialDirectory = Mappatura.CartellaMappature,
                FileName = $"{m.TabellaSorgente} - {m.TabellaDestinazione}.json"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;
            try
            {
                m.Salva(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossibile salvare la mappatura:\n" + ex.Message, "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CaricaMappatura_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Mappatura importazione (*.json)|*.json",
                InitialDirectory = Mappatura.CartellaMappature
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var salvata = Mappatura.Carica(dlg.FileName);
                var attuale = LeggiMappatura();

                if (salvata.CreaNuovaTabella != attuale.CreaNuovaTabella ||
                    !string.Equals(salvata.TabellaDestinazione, attuale.TabellaDestinazione, StringComparison.OrdinalIgnoreCase))
                {
                    var r = MessageBox.Show(
                        $"La mappatura è stata salvata per la tabella \"{salvata.TabellaDestinazione}\", ora stai importando in \"{attuale.TabellaDestinazione}\".\n" +
                        "Applico comunque le colonne con lo stesso nome?",
                        "Carica mappatura", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes) return;
                }

                if (attuale.CreaNuovaTabella)
                {
                    salvata.CreaNuovaTabella = true;
                    salvata.TabellaDestinazione = attuale.TabellaDestinazione;
                    MostraMappatura(salvata);
                }
                else
                {
                    // Applichiamo la mappatura salvata solo alle colonne che esistono davvero
                    foreach (var c in attuale.Colonne)
                    {
                        var s = salvata.Colonne.FirstOrDefault(x => string.Equals(x.Destinazione, c.Destinazione, StringComparison.OrdinalIgnoreCase));
                        if (s == null) continue;
                        c.Sorgente = s.Sorgente;
                        c.ValoreFisso = s.ValoreFisso;
                        c.Trasformazione = s.Trasformazione;
                    }
                    attuale.Modalita = salvata.Modalita;
                    attuale.ColonnaChiave = salvata.ColonnaChiave;
                    attuale.SaltaRigheVuote = salvata.SaltaRigheVuote;
                    MostraMappatura(attuale);
                }

                var mancanti = salvata.Colonne.Where(c => !string.IsNullOrEmpty(c.Sorgente) && !_colonneSorgente.Contains(c.Sorgente!)).Select(c => c.Sorgente!).ToList();
                if (mancanti.Count > 0)
                {
                    MessageBox.Show("Queste colonne della mappatura non esistono in questo file e sono state lasciate vuote:\n" + string.Join(", ", mancanti),
                        "Carica mappatura", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Impossibile caricare la mappatura:\n" + ex.Message, "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =====================================================================
        //  PASSO 4 – ESECUZIONE
        // =====================================================================

        private void CostruisciPassoEsecuzione()
        {
            var p = Passi[3];

            var alto = new Panel { Dock = DockStyle.Top, Height = 150 };
            RiepilogoLabel.Location = new Point(0, 0);
            RiepilogoLabel.Size = new Size(1050, 60);

            FermatiCheck.Text = "Fermati al primo errore (altrimenti le righe con errori vengono saltate e segnalate)";
            FermatiCheck.AutoSize = true;
            FermatiCheck.Location = new Point(0, 64);

            ImpostaBottone(ProvaButton, "Prova senza salvare", async (s, e) => await AvviaAsync(simulazione: true));
            ProvaButton.Location = new Point(0, 94);
            ImpostaBottone(ImportaButton, "Importa", async (s, e) => await AvviaAsync(simulazione: false));
            ImportaButton.Location = new Point(170, 94);
            ImportaButton.Font = new Font(Font, FontStyle.Bold);
            ImpostaBottone(AnnullaImportButton, "Interrompi", (s, e) => _annulla?.Cancel());
            AnnullaImportButton.Location = new Point(340, 94);
            AnnullaImportButton.Enabled = false;
            ImpostaBottone(SalvaRegistroButton, "Salva registro...", SalvaRegistro_Click);
            SalvaRegistroButton.Location = new Point(510, 94);

            alto.Controls.AddRange(new Control[] { RiepilogoLabel, FermatiCheck, ProvaButton, ImportaButton, AnnullaImportButton, SalvaRegistroButton });

            var mezzo = new Panel { Dock = DockStyle.Top, Height = 50 };
            Avanzamento.Location = new Point(0, 6);
            Avanzamento.Size = new Size(700, 22);
            AvanzamentoLabel.AutoSize = true;
            AvanzamentoLabel.Location = new Point(710, 8);
            mezzo.Controls.AddRange(new Control[] { Avanzamento, AvanzamentoLabel });

            RegistroBox.Dock = DockStyle.Fill;
            RegistroBox.Multiline = true;
            RegistroBox.ReadOnly = true;
            RegistroBox.ScrollBars = ScrollBars.Both;
            RegistroBox.WordWrap = false;
            RegistroBox.Font = new Font("Consolas", 9.5f);

            p.Controls.Add(RegistroBox);
            p.Controls.Add(mezzo);
            p.Controls.Add(alto);
        }

        private void PreparaEsecuzione()
        {
            var m = LeggiMappatura();
            RiepilogoLabel.Text =
                $"Da: {_sorgente?.Descrizione} – tabella \"{m.TabellaSorgente}\"\n" +
                $"A: {DatabaseBox.Text} – tabella \"{m.TabellaDestinazione}\"{(m.CreaNuovaTabella ? " (nuova)" : string.Empty)}\n" +
                $"Modalità: {Mappatura.Descrizione(m.Modalita)}" + (m.ColonnaChiave != null ? $" – chiave: {m.ColonnaChiave}" : string.Empty) +
                $" – colonne importate: {m.Colonne.Count(c => c.Usata)}";
            Avanzamento.Value = 0;
            AvanzamentoLabel.Text = string.Empty;
        }

        private async Task AvviaAsync(bool simulazione)
        {
            if (_sorgente == null || _inEsecuzione) return;

            var m = LeggiMappatura();
            string db = DatabaseBox.Text.Trim().Trim('"');

            if (!simulazione)
            {
                string avviso = m.Modalita == ModalitaImportazione.SostituisciTutto
                    ? $"ATTENZIONE: tutte le righe attuali della tabella \"{m.TabellaDestinazione}\" verranno eliminate e sostituite con quelle importate.\n\n"
                    : string.Empty;
                var r = MessageBox.Show(
                    avviso + $"Confermi l'importazione in \"{m.TabellaDestinazione}\"?\nPrima verrà creata una copia di sicurezza del database.",
                    "Importazione", MessageBoxButtons.YesNo,
                    m.Modalita == ModalitaImportazione.SostituisciTutto ? MessageBoxIcon.Warning : MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2);
                if (r != DialogResult.Yes) return;
            }

            long? totale = _sorgente.ContaRighe(m.TabellaSorgente);
            Avanzamento.Style = totale.HasValue ? ProgressBarStyle.Continuous : ProgressBarStyle.Marquee;
            Avanzamento.Maximum = (int)Math.Max(1, Math.Min(int.MaxValue, totale ?? 1));
            Avanzamento.Value = 0;

            ImpostaInEsecuzione(true);
            RegistroBox.AppendText($"--- {(simulazione ? "Prova" : "Importazione")} avviata alle {DateTime.Now:HH:mm:ss} ---{Environment.NewLine}");

            var progresso = new Progress<long>(n =>
            {
                if (totale.HasValue) Avanzamento.Value = (int)Math.Min(Avanzamento.Maximum, n);
                AvanzamentoLabel.Text = totale.HasValue ? $"{n} di {totale} righe" : $"{n} righe";
            });

            _annulla = new CancellationTokenSource();
            var sorgente = _sorgente;
            bool fermati = FermatiCheck.Checked;
            RisultatoImportazione ris;
            try
            {
                ris = await Task.Run(() => MotoreImportazione.Esegui(sorgente, m, db, simulazione, fermati, progresso, _annulla.Token));
            }
            catch (Exception ex)
            {
                // Errori prima della transazione (es. copia di sicurezza non riuscita)
                RegistroBox.AppendText("ERRORE: " + ex.Message + Environment.NewLine);
                MessageBox.Show(ex.Message, "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            finally
            {
                ImpostaInEsecuzione(false);
                _annulla.Dispose();
                _annulla = null;
            }

            foreach (string msg in ris.Messaggi) RegistroBox.AppendText(msg + Environment.NewLine);
            RegistroBox.AppendText(ris.Riepilogo() + Environment.NewLine + Environment.NewLine);

            if (!simulazione && !ris.Fallita && !ris.Annullata)
            {
                // Una tabella appena creata ora esiste: non va ricreata a un secondo tentativo
                if (m.CreaNuovaTabella) _tabelleDestinazione.Add(m.TabellaDestinazione);
                MessageBox.Show(ris.Riepilogo(), "Importazione completata", MessageBoxButtons.OK,
                    ris.Errori > 0 ? MessageBoxIcon.Warning : MessageBoxIcon.Information);
            }
            else if (ris.Fallita)
            {
                MessageBox.Show(ris.Riepilogo(), "Importazione non riuscita", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ImpostaInEsecuzione(bool attivo)
        {
            _inEsecuzione = attivo;
            ProvaButton.Enabled = ImportaButton.Enabled = !attivo;
            AnnullaImportButton.Enabled = attivo;
            IndietroButton.Enabled = !attivo;
            ChiudiButton.Enabled = !attivo;
            UseWaitCursor = attivo;
            if (!attivo) Avanzamento.Style = ProgressBarStyle.Continuous;
        }

        private void SalvaRegistro_Click(object? sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Filter = "File di testo (*.txt)|*.txt",
                FileName = $"Importazione_{DateTime.Now:yyyyMMdd_HHmm}.txt"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                File.WriteAllText(dlg.FileName, RegistroBox.Text, Encoding.UTF8);
            }
        }

        private void ImportazioneForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_inEsecuzione)
            {
                MessageBox.Show("Attendi la fine dell'importazione oppure premi \"Interrompi\".", "Importazione", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
                return;
            }
            _sorgente?.Dispose();
            _sorgente = null;
        }
    }
}
