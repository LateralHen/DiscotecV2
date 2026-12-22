using Discotec2.Data.Importazione;
using Microsoft.Data.Sqlite;

namespace Discotec2.Data
{
    /// <summary>
    /// Copie di sicurezza del database: automatica (una al giorno, all'avvio), a richiesta e ripristino.
    /// Le copie stanno nella sottocartella "Backup" accanto a Discotec.db.
    /// </summary>
    public static class CopieSicurezza
    {
        private const string MotivoAutomatico = "automatico";
        private const int CopieAutomaticheDaTenere = 30;

        public static string Cartella(string percorsoDb) =>
            Path.Combine(Path.GetDirectoryName(percorsoDb) ?? ".", "Backup");

        /// <summary>
        /// Fa la copia del giorno, se manca, ed elimina le automatiche più vecchie.
        /// Le copie fatte a mano, prima di un'importazione o di un aggiornamento non si cancellano mai.
        /// </summary>
        public static void CopiaGiornaliera(string percorsoDb)
        {
            string prefisso = $"{Path.GetFileNameWithoutExtension(percorsoDb)}_{MotivoAutomatico}_";
            string cartella = Cartella(percorsoDb);

            bool giaFatta = Directory.Exists(cartella) &&
                Directory.EnumerateFiles(cartella, $"{prefisso}{DateTime.Now:yyyyMMdd}_*.db").Any();
            if (giaFatta) return;

            DatabaseDestinazione.CreaBackup(percorsoDb, MotivoAutomatico);

            // Nel nome c'è la data: l'ordine alfabetico è anche quello cronologico
            var vecchie = Directory.GetFiles(cartella, $"{prefisso}*.db")
                .OrderByDescending(f => f, StringComparer.OrdinalIgnoreCase)
                .Skip(CopieAutomaticheDaTenere);
            foreach (string f in vecchie) File.Delete(f);
        }

        /// <summary>Controlla che il file sia un archivio Discotec integro. Restituisce il numero di articoli.</summary>
        public static long Verifica(string file)
        {
            var b = new SqliteConnectionStringBuilder { DataSource = file, Mode = SqliteOpenMode.ReadOnly, Pooling = false };
            using var cn = new SqliteConnection(b.ConnectionString);
            cn.Open();

            using (var controllo = new SqliteCommand("PRAGMA quick_check", cn))
            {
                string esito = controllo.ExecuteScalar()?.ToString() ?? "";
                if (esito != "ok") throw new InvalidDataException("Il file è danneggiato: " + esito);
            }

            using var tabella = new SqliteCommand(
                "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Articoli'", cn);
            if (Convert.ToInt64(tabella.ExecuteScalar()) == 0)
            {
                throw new InvalidDataException("Il file non è un archivio Discotec: manca la tabella Articoli.");
            }

            using var conta = new SqliteCommand("SELECT COUNT(*) FROM Articoli", cn);
            return Convert.ToInt64(conta.ExecuteScalar());
        }

        /// <summary>
        /// Sostituisce il contenuto del database con quello della copia scelta.
        /// Prima salva lo stato attuale, così anche il ripristino si può annullare.
        /// Restituisce il percorso di quella copia.
        /// </summary>
        public static string Ripristina(string copia, string percorsoDb)
        {
            if (string.Equals(Path.GetFullPath(copia), Path.GetFullPath(percorsoDb), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Hai scelto il database in uso, non una copia.");
            }
            Verifica(copia);
            string precedente = DatabaseDestinazione.CreaBackup(percorsoDb, "prima_ripristino");

            var b = new SqliteConnectionStringBuilder { DataSource = copia, Mode = SqliteOpenMode.ReadOnly, Pooling = false };
            using var origine = new SqliteConnection(b.ConnectionString);
            origine.Open();
            using var destinazione = DatabaseDestinazione.Apri(percorsoDb);
            origine.BackupDatabase(destinazione);
            return precedente;
        }
    }
}
