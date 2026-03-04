using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows.Forms;
using Discotec2.Data;


namespace Discotec2
{
    public partial class Form1 : Form
    {
        private Database _db;
        // 1) Metti qui il path del DB: poi lo spostiamo in config.
        private readonly string _databasePath = @"C:\Discotec\Discotec_converted.mdb";

        public Form1()
        {
            InitializeComponent();

            _db = new Database(_databasePath);

            SetupGrid();
            LoadArticoli(filterMarca: null);
            textBox1.KeyDown += TextBox1_KeyDown;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            // opzionale: ricerca mentre scrivi
            // LoadArticoli(textBox1.Text);
        }

        private void SetupGrid()
        {
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Clic su "cerca"
            LoadArticoli(textBox1.Text);
        }

        private void TextBox1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true; // evita beep
                LoadArticoli(textBox1.Text);
            }
        }

        /// <summary>
        /// Carica la lista Articoli nel DataGridView, filtrando per Marca (LIKE) se presente.
        /// </summary>
        private void LoadArticoli(string? filterMarca)
        {
            if (!File.Exists(_databasePath))
            {
                MessageBox.Show($"Database non trovato:\n{_databasePath}", "Errore",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string sql = "SELECT Codice, Marca, Sigla, Esistenza, PrezzoVendita FROM Articoli";

            try
            {
                DataTable dt;

                if (!string.IsNullOrWhiteSpace(filterMarca))
                {
                    sql += " WHERE Marca LIKE ?";
                    dt = _db.ExecuteQuery(sql, new OleDbParameter("@p1", $"%{filterMarca.Trim()}%"));
                }
                else
                {
                    dt = _db.ExecuteQuery(sql);
                }

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Errore DB:\n" + ex.Message, "Errore",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}