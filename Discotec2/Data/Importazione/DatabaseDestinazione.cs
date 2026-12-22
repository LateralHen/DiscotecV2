using Microsoft.Data.Sqlite;

namespace Discotec2.Data.Importazione
{
    /// <summary>Descrizione di una colonna della tabella di destinazione (da PRAGMA table_info).</summary>
    public class InfoColonna
    {
        public string Nome { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty;
        public bool ChiavePrimaria { get; set; }
        public bool NonNullo { get; set; }
    }

    /// <summary>Lettura dello schema del database del gestionale (Discotec.db).</summary>
    public static class DatabaseDestinazione
    {
        public const string PercorsoPredefinito = @"C:\Discotec\Discotec.db";

        public static string Quota(string nome) => "\"" + nome.Replace("\"", "\"\"") + "\"";

        public static SqliteConnection Apri(string percorso)
        {
            if (!File.Exists(percorso))
            {
                throw new FileNotFoundException($"Database del gestionale non trovato:\n{percorso}", percorso);
            }
            var b = new SqliteConnectionStringBuilder { DataSource = percorso, Mode = SqliteOpenMode.ReadWrite, Pooling = false };
            var cn = new SqliteConnection(b.ConnectionString);
            cn.Open();
            return cn;
        }

        public static List<string> ElencoTabelle(string percorso)
        {
            using var cn = Apri(percorso);
            var tabelle = new List<string>();
            using var cmd = new SqliteCommand(
                "SELECT name FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%' ORDER BY name COLLATE NOCASE", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read()) tabelle.Add(dr.GetString(0));
            return tabelle;
        }

        public static List<InfoColonna> ElencoColonne(string percorso, string tabella)
        {
            using var cn = Apri(percorso);
            return ElencoColonne(cn, tabella);
        }

        public static List<InfoColonna> ElencoColonne(SqliteConnection cn, string tabella)
        {
            var colonne = new List<InfoColonna>();
            using var cmd = new SqliteCommand($"PRAGMA table_info({Quota(tabella)})", cn);
            using var dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                colonne.Add(new InfoColonna
                {
                    Nome = dr.GetString(1),
                    Tipo = dr.IsDBNull(2) ? string.Empty : dr.GetString(2),
                    NonNullo = dr.GetInt64(3) != 0,
                    ChiavePrimaria = dr.GetInt64(5) != 0
                });
            }
            return colonne;
        }

        /// <summary>
        /// Crea un Discotec.db nuovo e vuoto con la tabella Articoli usata dal gestionale
        /// (stesse colonne lette e scritte dalle finestre del programma, vedi docs/database.md).
        /// Codice ha affinità NUMERIC come nel database originale convertito da Access,
        /// così i confronti con il codice letto dal lettore barcode continuano a funzionare.
        /// </summary>
        public static void CreaDatabaseVuoto(string percorso)
        {
            if (File.Exists(percorso))
            {
                throw new IOException($"Il file esiste già:\n{percorso}");
            }
            string? cartella = Path.GetDirectoryName(percorso);
            if (!string.IsNullOrEmpty(cartella)) Directory.CreateDirectory(cartella);

            var b = new SqliteConnectionStringBuilder { DataSource = percorso, Mode = SqliteOpenMode.ReadWriteCreate, Pooling = false };
            using var cn = new SqliteConnection(b.ConnectionString);
            cn.Open();
            using var cmd = new SqliteCommand(@"
                CREATE TABLE Articoli (
                    Codice        NUMERIC,
                    Marca         TEXT,
                    Sigla         TEXT,
                    Autore        TEXT,
                    Esecutore     TEXT,
                    Titolo        TEXT,
                    Tipo          TEXT,
                    ""Quantità""    INTEGER,
                    Distribuzione TEXT,
                    Collocazione  TEXT,
                    DataFC        TEXT,
                    DataUscita    TEXT,
                    Genere        TEXT,
                    Esistenza     INTEGER DEFAULT 0,
                    Scorta        INTEGER DEFAULT 0,
                    Cliente       TEXT,
                    PrezzoVendita TEXT,
                    PrezzoListino TEXT,
                    Iva           TEXT,
                    DataCarico    TEXT,
                    Riordina      TEXT
                );
                CREATE INDEX IX_Articoli_Codice ON Articoli (Codice);", cn);
            cmd.ExecuteNonQuery();
        }

        /// <summary>
        /// Copia di sicurezza completa del database (API di backup di SQLite, sicura anche se il file è in uso).
        /// Restituisce il percorso della copia, nella sottocartella "Backup" accanto al database.
        /// </summary>
        public static string CreaBackup(string percorso, string motivo = "prima_import")
        {
            string cartella = Path.Combine(Path.GetDirectoryName(percorso) ?? ".", "Backup");
            Directory.CreateDirectory(cartella);
            string copia = Path.Combine(cartella,
                $"{Path.GetFileNameWithoutExtension(percorso)}_{motivo}_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(percorso)}");

            // Si scrive su un nome provvisorio: una copia interrotta a metà non deve sembrare buona
            string provvisorio = copia + ".tmp";
            using (var origine = Apri(percorso))
            using (var destinazione = new SqliteConnection(new SqliteConnectionStringBuilder { DataSource = provvisorio, Pooling = false }.ConnectionString))
            {
                destinazione.Open();
                origine.BackupDatabase(destinazione);
            }
            File.Move(provvisorio, copia, overwrite: true);
            return copia;
        }
    }
}
