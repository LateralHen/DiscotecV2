using Microsoft.Data.Sqlite;
using System.Data;

namespace Discotec2.Forms
{
    /// <summary>
    /// Elenco dei fornitori (menu Fornitori -> Elenco).
    /// Legge la tabella "Fornitori" e mostra tutte le sue colonne in una griglia
    /// in sola lettura, con un filtro rapido. ESC chiude la finestra.
    /// </summary>
    public class FornitoriElencoForm : Form
    {
        private const string ConnectionString = @"Data Source=C:\Discotec\Discotec.db;";
        private const string NomeTabella = "Fornitori";

        private readonly DataGridView dgvFornitori = new DataGridView();
        private readonly TextBox FiltroBox = new TextBox();
        private readonly Label FiltroLabel = new Label();
        private readonly Label ConteggioLabel = new Label();
        private readonly Panel BarraPanel = new Panel();

        private DataTable _dtFornitori = new DataTable();

        public FornitoriElencoForm()
        {
            Text = "Fornitori - Elenco";
            Size = new Size(1000, 600);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;

            FiltroLabel.Text = "Cerca:";
            FiltroLabel.AutoSize = true;
            FiltroLabel.Location = new Point(10, 12);

            FiltroBox.Location = new Point(60, 8);
            FiltroBox.Width = 300;
            FiltroBox.TextChanged += FiltroBox_TextChanged;

            ConteggioLabel.AutoSize = true;
            ConteggioLabel.Location = new Point(380, 12);

            BarraPanel.Dock = DockStyle.Top;
            BarraPanel.Height = 40;
            BarraPanel.Controls.AddRange(new Control[] { FiltroLabel, FiltroBox, ConteggioLabel });

            dgvFornitori.Dock = DockStyle.Fill;
            dgvFornitori.ReadOnly = true;
            dgvFornitori.AllowUserToAddRows = false;
            dgvFornitori.AllowUserToDeleteRows = false;
            dgvFornitori.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFornitori.MultiSelect = false;
            dgvFornitori.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;

            // L'ordine conta: prima il Fill, poi la barra in alto
            Controls.Add(dgvFornitori);
            Controls.Add(BarraPanel);

            Load += FornitoriElencoForm_Load;
            KeyDown += FornitoriElencoForm_KeyDown;
        }

        private void FornitoriElencoForm_Load(object? sender, EventArgs e)
        {
            CaricaFornitori();
            FiltroBox.Focus();
        }

        private void CaricaFornitori()
        {
            try
            {
                using (var cn = new SqliteConnection(ConnectionString))
                {
                    cn.Open();

                    // Verifica che la tabella esista nel database
                    using (var check = new SqliteCommand(
                        "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = @nome COLLATE NOCASE", cn))
                    {
                        check.Parameters.AddWithValue("@nome", NomeTabella);
                        if (Convert.ToInt64(check.ExecuteScalar()) == 0)
                        {
                            MessageBox.Show($"Nel database non esiste la tabella \"{NomeTabella}\".",
                                "Fornitori", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new SqliteCommand($"SELECT * FROM {NomeTabella} ORDER BY 1", cn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        _dtFornitori = new DataTable();
                        _dtFornitori.Load(reader);
                    }
                }

                dgvFornitori.DataSource = _dtFornitori;
                AggiornaConteggio();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore Database: " + ex.Message, "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FiltroBox_TextChanged(object? sender, EventArgs e)
        {
            string testo = FiltroBox.Text.Trim().Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]").Replace("*", "[*]");

            if (string.IsNullOrEmpty(testo))
            {
                _dtFornitori.DefaultView.RowFilter = "";
            }
            else
            {
                // Cerca il testo in tutte le colonne
                var condizioni = _dtFornitori.Columns.Cast<DataColumn>()
                    .Select(c => $"CONVERT([{c.ColumnName.Replace("]", "\\]")}], 'System.String') LIKE '%{testo}%'");
                _dtFornitori.DefaultView.RowFilter = string.Join(" OR ", condizioni);
            }

            AggiornaConteggio();
        }

        private void AggiornaConteggio()
        {
            ConteggioLabel.Text = $"Fornitori: {_dtFornitori.DefaultView.Count}";
        }

        private void FornitoriElencoForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        }
    }
}
