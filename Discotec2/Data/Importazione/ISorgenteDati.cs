using System.Text;

namespace Discotec2.Data.Importazione
{
    /// <summary>Tipi di archivio esterno da cui si può importare.</summary>
    public enum TipoSorgente
    {
        Access,
        Excel,
        Csv,
        Sqlite
    }

    /// <summary>Opzioni facoltative per aprire una sorgente.</summary>
    public class OpzioniSorgente
    {
        /// <summary>Password del database Access (se protetto).</summary>
        public string? Password { get; set; }

        /// <summary>CSV: separatore di campo; null = riconoscimento automatico.</summary>
        public char? Separatore { get; set; }

        /// <summary>CSV: codifica del file; null = riconoscimento automatico (UTF-8 o Windows-1252).</summary>
        public Encoding? Codifica { get; set; }

        /// <summary>CSV/Excel: la prima riga contiene i nomi delle colonne.</summary>
        public bool PrimaRigaIntestazione { get; set; } = true;
    }

    /// <summary>
    /// Un archivio esterno letto "a tabelle": ogni tabella ha un elenco di colonne e delle righe.
    /// Le sorgenti si aprono sempre in sola lettura (Access ed Excel su una copia temporanea),
    /// quindi il file originale non viene mai modificato.
    /// </summary>
    public interface ISorgenteDati : IDisposable
    {
        string Descrizione { get; }

        IReadOnlyList<string> ElencoTabelle();

        IReadOnlyList<string> ElencoColonne(string tabella);

        /// <summary>Righe della tabella; i valori sono nello stesso ordine di ElencoColonne. DBNull diventa null.</summary>
        IEnumerable<object?[]> LeggiRighe(string tabella);

        /// <summary>Numero di righe, se si può sapere in modo economico; altrimenti null.</summary>
        long? ContaRighe(string tabella);
    }

    public static class FabbricaSorgenti
    {
        public static ISorgenteDati Apri(TipoSorgente tipo, string percorso, OpzioniSorgente? opzioni = null)
        {
            opzioni ??= new OpzioniSorgente();

            if (!File.Exists(percorso))
            {
                throw new FileNotFoundException($"File non trovato:\n{percorso}", percorso);
            }

            return tipo switch
            {
                TipoSorgente.Access => SorgenteOleDb.ApriAccess(percorso, opzioni.Password),
                TipoSorgente.Excel => SorgenteOleDb.ApriExcel(percorso, opzioni.PrimaRigaIntestazione),
                TipoSorgente.Csv => new SorgenteCsv(percorso, opzioni),
                TipoSorgente.Sqlite => new SorgenteSqlite(percorso),
                _ => throw new NotSupportedException(tipo.ToString())
            };
        }

        /// <summary>Filtro per la finestra "Apri file".</summary>
        public static string FiltroFile(TipoSorgente tipo) => tipo switch
        {
            TipoSorgente.Access => "Database Access (*.mdb;*.accdb)|*.mdb;*.accdb|Tutti i file (*.*)|*.*",
            TipoSorgente.Excel => "Fogli Excel (*.xls;*.xlsx;*.xlsm)|*.xls;*.xlsx;*.xlsm|Tutti i file (*.*)|*.*",
            TipoSorgente.Csv => "File di testo (*.csv;*.txt;*.tsv)|*.csv;*.txt;*.tsv;*.asc|Tutti i file (*.*)|*.*",
            TipoSorgente.Sqlite => "Database SQLite (*.db;*.sqlite;*.sqlite3)|*.db;*.sqlite;*.sqlite3|Tutti i file (*.*)|*.*",
            _ => "Tutti i file (*.*)|*.*"
        };
    }
}
