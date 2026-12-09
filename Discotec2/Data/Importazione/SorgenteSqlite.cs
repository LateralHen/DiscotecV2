using Microsoft.Data.Sqlite;

namespace Discotec2.Data.Importazione
{
    /// <summary>Un altro database SQLite (per esempio una vecchia copia di Discotec.db), aperto in sola lettura.</summary>
    public sealed class SorgenteSqlite : ISorgenteDati
    {
        private readonly SqliteConnection _cn;

        public string Descrizione { get; }

        public SorgenteSqlite(string percorso)
        {
            var b = new SqliteConnectionStringBuilder
            {
                DataSource = percorso,
                Mode = SqliteOpenMode.ReadOnly,
                Pooling = false
            };
            _cn = new SqliteConnection(b.ConnectionString);
            _cn.Open();

            // Verifica che sia davvero un database SQLite
            using var cmd = new SqliteCommand("SELECT COUNT(*) FROM sqlite_master", _cn);
            cmd.ExecuteScalar();

            Descrizione = $"SQLite: {Path.GetFileName(percorso)}";
        }

        private static string Quota(string nome) => "\"" + nome.Replace("\"", "\"\"") + "\"";

        public IReadOnlyList<string> ElencoTabelle()
        {
            var tabelle = new List<string>();
            using var cmd = new SqliteCommand(
                "SELECT name FROM sqlite_master WHERE type IN ('table','view') AND name NOT LIKE 'sqlite_%' ORDER BY name COLLATE NOCASE", _cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) tabelle.Add(dr.GetString(0));
            return tabelle;
        }

        public IReadOnlyList<string> ElencoColonne(string tabella)
        {
            using var cmd = new SqliteCommand($"SELECT * FROM {Quota(tabella)} LIMIT 0", _cn);
            using var dr = cmd.ExecuteReader();
            var colonne = new List<string>();
            for (int i = 0; i < dr.FieldCount; i++) colonne.Add(dr.GetName(i));
            return colonne;
        }

        public IEnumerable<object?[]> LeggiRighe(string tabella)
        {
            using var cmd = new SqliteCommand($"SELECT * FROM {Quota(tabella)}", _cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                var valori = new object[dr.FieldCount];
                dr.GetValues(valori);
                yield return valori.Select(v => v is DBNull ? null : v).ToArray();
            }
        }

        public long? ContaRighe(string tabella)
        {
            try
            {
                using var cmd = new SqliteCommand($"SELECT COUNT(*) FROM {Quota(tabella)}", _cn);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
            catch (SqliteException)
            {
                return null;
            }
        }

        public void Dispose() => _cn.Dispose();
    }
}
