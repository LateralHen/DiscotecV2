using System.Data;
using System.Data.OleDb;

namespace Discotec2.Data.Importazione
{
    /// <summary>
    /// Legge database Access (.mdb Access 97/2000/2003, .accdb) e fogli Excel tramite i driver OLE DB di Windows.
    /// Il file viene prima copiato in una cartella temporanea: l'originale non viene mai toccato
    /// (nemmeno il file di blocco .ldb/.laccdb).
    /// </summary>
    public sealed class SorgenteOleDb : ISorgenteDati
    {
        // In ordine di preferenza. Jet 4.0 esiste solo a 32 bit ed è già incluso in Windows;
        // ACE (Access Database Engine) va installato ed esiste a 32 o 64 bit.
        private static readonly string[] ProviderAccess = { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0", "Microsoft.Jet.OLEDB.4.0" };
        private static readonly string[] ProviderExcel = { "Microsoft.ACE.OLEDB.16.0", "Microsoft.ACE.OLEDB.12.0" };

        private readonly OleDbConnection _cn;
        private readonly string _copiaTemporanea;
        private readonly bool _excel;

        public string Descrizione { get; }

        private SorgenteOleDb(OleDbConnection cn, string copiaTemporanea, bool excel, string descrizione)
        {
            _cn = cn;
            _copiaTemporanea = copiaTemporanea;
            _excel = excel;
            Descrizione = descrizione;
        }

        public static SorgenteOleDb ApriAccess(string percorso, string? password)
        {
            string copia = CopiaTemporanea(percorso);
            var provider = Environment.Is64BitProcess ? ProviderAccess.Where(p => !p.StartsWith("Microsoft.Jet")).ToArray() : ProviderAccess;

            var cn = Connetti(copia, provider, (b, p) =>
            {
                if (!string.IsNullOrEmpty(password))
                {
                    b["Jet OLEDB:Database Password"] = password;
                }
            }, "Access");

            return new SorgenteOleDb(cn, copia, false, $"Access: {Path.GetFileName(percorso)} ({cn.Provider})");
        }

        public static SorgenteOleDb ApriExcel(string percorso, bool primaRigaIntestazione)
        {
            string copia = CopiaTemporanea(percorso);
            string estensione = Path.GetExtension(percorso).ToLowerInvariant();
            string formato = estensione switch
            {
                ".xls" => "Excel 8.0",
                ".xlsm" => "Excel 12.0 Macro",
                _ => "Excel 12.0 Xml"
            };
            // IMEX=1: le colonne con valori misti (numeri e testo) vengono lette come testo
            string proprieta = $"{formato};HDR={(primaRigaIntestazione ? "YES" : "NO")};IMEX=1";

            // I vecchi .xls si leggono anche con Jet 4.0 (incluso in Windows, solo a 32 bit)
            var provider = estensione == ".xls" && !Environment.Is64BitProcess
                ? ProviderExcel.Append("Microsoft.Jet.OLEDB.4.0").ToArray()
                : ProviderExcel;
            var cn = Connetti(copia, provider, (b, p) => b["Extended Properties"] = proprieta, "Excel");
            return new SorgenteOleDb(cn, copia, true, $"Excel: {Path.GetFileName(percorso)}");
        }

        private static string CopiaTemporanea(string percorso)
        {
            string cartella = Path.Combine(Path.GetTempPath(), "Discotec2Import");
            Directory.CreateDirectory(cartella);
            string copia = Path.Combine(cartella, $"{Guid.NewGuid():N}{Path.GetExtension(percorso)}");
            File.Copy(percorso, copia, overwrite: true);
            File.SetAttributes(copia, FileAttributes.Normal);
            return copia;
        }

        private static OleDbConnection Connetti(string file, IEnumerable<string> provider,
            Action<OleDbConnectionStringBuilder, string> configura, string cosa)
        {
            var mancanti = new List<string>();

            foreach (string p in provider)
            {
                var b = new OleDbConnectionStringBuilder { Provider = p, DataSource = file };
                b["OLE DB Services"] = -4; // niente pool: il file temporaneo si libera alla chiusura
                configura(b, p);

                var cn = new OleDbConnection(b.ConnectionString);
                try
                {
                    cn.Open();
                    return cn;
                }
                catch (InvalidOperationException)
                {
                    // "Il provider ... non è registrato nel computer locale": proviamo il successivo
                    cn.Dispose();
                    mancanti.Add(p);
                }
                catch (OleDbException ex)
                {
                    // Il driver c'è ma il file non si apre: password errata, file danneggiato, formato non valido...
                    cn.Dispose();
                    TryDelete(file);
                    throw new InvalidOperationException($"Impossibile aprire il file {cosa}:\n{ex.Message}", ex);
                }
            }

            TryDelete(file);
            string messaggio = $"Su questo PC non è installato un driver per leggere i file {cosa}.\r\n\r\n";
            if (Environment.Is64BitProcess)
            {
                messaggio += "Il programma sta girando a 64 bit: i file .mdb di Access si leggono con il driver Jet 4.0 " +
                             "già incluso in Windows solo se il programma è compilato a 32 bit (PlatformTarget x86 nel progetto).\r\n\r\n";
            }
            else if (cosa == "Access")
            {
                messaggio += "Il driver Jet 4.0 di Windows legge i file .mdb (Access 97-2003). " +
                             "Per i file .accdb (Access 2007 e successivi) serve il driver ACE, installato insieme a Microsoft Office o Access.\r\n" +
                             "In alternativa apri il file con Access e salvalo come .mdb (Access 2002-2003).\r\n\r\n";
            }
            else
            {
                messaggio += "Il driver Jet 4.0 di Windows legge solo i vecchi .xls. Per i file .xlsx serve il driver ACE (installato con Office): " +
                             "in alternativa apri il foglio con Excel e salvalo come CSV, poi importa il CSV.\r\n\r\n";
            }
            throw new InvalidOperationException(messaggio +
                $"Driver provati: {string.Join(", ", mancanti)}");
        }

        public IReadOnlyList<string> ElencoTabelle()
        {
            DataTable? schema = _cn.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
            var tabelle = new List<string>();
            if (schema == null) return tabelle;

            foreach (DataRow r in schema.Rows)
            {
                string tipo = r["TABLE_TYPE"]?.ToString() ?? string.Empty;
                string nome = PulisciNome(r["TABLE_NAME"]?.ToString() ?? string.Empty);
                if (nome.Length == 0) continue;

                // TABLE = tabelle utente e fogli Excel; VIEW = query salvate in Access
                if (tipo != "TABLE" && tipo != "VIEW") continue;
                if (nome.StartsWith("MSys", StringComparison.OrdinalIgnoreCase) || nome.StartsWith("~")) continue;
                if (_excel && nome.Contains("_xlnm", StringComparison.OrdinalIgnoreCase)) continue;

                if (!tabelle.Contains(nome)) tabelle.Add(nome);
            }

            tabelle.Sort(StringComparer.CurrentCultureIgnoreCase);
            return tabelle;
        }

        private static string PulisciNome(string nome)
        {
            // Excel restituisce i fogli con spazi tra apici: 'Foglio 1$'
            if (nome.Length >= 2 && nome.StartsWith('\'') && nome.EndsWith('\''))
            {
                nome = nome[1..^1];
            }
            return nome;
        }

        private static string Quota(string tabella) => "[" + tabella.Replace("]", "]]") + "]";

        public IReadOnlyList<string> ElencoColonne(string tabella)
        {
            using var cmd = new OleDbCommand($"SELECT * FROM {Quota(tabella)}", _cn);
            using var dr = cmd.ExecuteReader(CommandBehavior.SchemaOnly);
            var colonne = new List<string>();
            for (int i = 0; i < dr.FieldCount; i++)
            {
                colonne.Add(dr.GetName(i));
            }
            return colonne;
        }

        public IEnumerable<object?[]> LeggiRighe(string tabella)
        {
            using var cmd = new OleDbCommand($"SELECT * FROM {Quota(tabella)}", _cn);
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
                using var cmd = new OleDbCommand($"SELECT COUNT(*) FROM {Quota(tabella)}", _cn);
                return Convert.ToInt64(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
                return null;
            }
        }

        public void Dispose()
        {
            _cn.Dispose();
            TryDelete(_copiaTemporanea);
        }

        private static void TryDelete(string file)
        {
            try
            {
                if (File.Exists(file)) File.Delete(file);
            }
            catch (IOException)
            {
                // resta nella cartella temporanea di Windows: verrà pulito dal sistema
            }
            catch (UnauthorizedAccessException)
            {
            }
        }
    }
}
