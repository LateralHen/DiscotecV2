using System.Text.Json;
using System.Text.Json.Serialization;

namespace Discotec2.Data.Importazione
{
    public enum ModalitaImportazione
    {
        /// <summary>Inserisce tutte le righe. Se è indicata una colonna chiave, salta quelle già presenti.</summary>
        Aggiungi,
        /// <summary>Aggiorna le righe con la stessa chiave e inserisce le nuove.</summary>
        AggiungiEAggiorna,
        /// <summary>Aggiorna solo le righe già presenti (per esempio prezzi o giacenze); non inserisce nulla.</summary>
        SoloAggiorna,
        /// <summary>Svuota la tabella di destinazione e la riempie con i dati importati.</summary>
        SostituisciTutto
    }

    /// <summary>Come si riempie una colonna della tabella di destinazione.</summary>
    public class ColonnaMappata
    {
        public string Destinazione { get; set; } = string.Empty;

        /// <summary>Colonna della sorgente da cui leggere; null = non importata (o valore fisso).</summary>
        public string? Sorgente { get; set; }

        /// <summary>Valore da scrivere su tutte le righe quando la sorgente è vuota o non indicata.</summary>
        public string? ValoreFisso { get; set; }

        public TipoTrasformazione Trasformazione { get; set; } = TipoTrasformazione.Nessuna;

        /// <summary>Solo per tabelle nuove: tipo SQLite della colonna (TEXT, INTEGER, REAL).</summary>
        public string TipoNuovaColonna { get; set; } = "TEXT";

        [JsonIgnore]
        public bool Usata => !string.IsNullOrEmpty(Sorgente) || !string.IsNullOrEmpty(ValoreFisso);
    }

    /// <summary>
    /// Regole per importare una tabella della sorgente in una tabella di Discotec.db.
    /// Si può salvare in un file .json e ricaricare per ripetere la stessa importazione.
    /// </summary>
    public class Mappatura
    {
        public string TabellaSorgente { get; set; } = string.Empty;
        public string TabellaDestinazione { get; set; } = string.Empty;
        public bool CreaNuovaTabella { get; set; }
        public ModalitaImportazione Modalita { get; set; } = ModalitaImportazione.Aggiungi;
        public string? ColonnaChiave { get; set; }
        public bool SaltaRigheVuote { get; set; } = true;
        public List<ColonnaMappata> Colonne { get; set; } = new();

        private static readonly JsonSerializerOptions OpzioniJson = new()
        {
            WriteIndented = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static string CartellaMappature
        {
            get
            {
                string cartella = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Discotec2", "Mappature");
                Directory.CreateDirectory(cartella);
                return cartella;
            }
        }

        public void Salva(string percorso) => File.WriteAllText(percorso, JsonSerializer.Serialize(this, OpzioniJson));

        public static Mappatura Carica(string percorso) =>
            JsonSerializer.Deserialize<Mappatura>(File.ReadAllText(percorso), OpzioniJson)
            ?? throw new InvalidDataException("File di mappatura vuoto o non valido.");

        public bool RichiedeChiave => Modalita is ModalitaImportazione.AggiungiEAggiorna or ModalitaImportazione.SoloAggiorna;

        public static string Descrizione(ModalitaImportazione m) => m switch
        {
            ModalitaImportazione.Aggiungi => "Aggiungi (salta i doppioni se c'è una chiave)",
            ModalitaImportazione.AggiungiEAggiorna => "Aggiungi i nuovi e aggiorna gli esistenti",
            ModalitaImportazione.SoloAggiorna => "Aggiorna solo gli esistenti",
            ModalitaImportazione.SostituisciTutto => "Svuota la tabella e reimporta tutto",
            _ => m.ToString()
        };

        // Nomi alternativi frequenti nei vecchi archivi, per l'abbinamento automatico (già normalizzati)
        private static readonly Dictionary<string, string[]> Sinonimi = new()
        {
            ["codice"] = new[] { "codicebarre", "codbarre", "barcode", "ean", "ean13", "codiceean", "cod", "codart", "codicearticolo" },
            ["marca"] = new[] { "etichetta", "label", "casadiscografica", "casa" },
            ["sigla"] = new[] { "catalogo", "numerocatalogo", "numcatalogo", "codcatalogo", "siglacatalogo" },
            ["autore"] = new[] { "compositore", "autori" },
            ["esecutore"] = new[] { "artista", "interprete", "esecutori", "gruppo" },
            ["titolo"] = new[] { "descrizione", "titoloalbum", "album" },
            ["tipo"] = new[] { "supporto", "formato", "tiposupporto" },
            ["quantita"] = new[] { "qtasupporti", "numsupporti", "nsupporti" },
            ["distribuzione"] = new[] { "distributore", "distrib" },
            ["collocazione"] = new[] { "posizione", "scaffale", "ubicazione" },
            ["genere"] = new[] { "categoria", "gen" },
            ["esistenza"] = new[] { "giacenza", "disponibilita", "qta", "quantitamagazzino", "esist" },
            ["scorta"] = new[] { "scortaminima", "minimo" },
            ["prezzovendita"] = new[] { "prezzo", "pvendita", "przvendita", "prezzopubblico", "vendita" },
            ["prezzolistino"] = new[] { "listino", "plistino", "przlistino", "prezzoacquisto" },
            ["iva"] = new[] { "aliquota", "aliquotaiva", "codiva" },
            ["datauscita"] = new[] { "uscita", "datapubblicazione" },
            ["datafc"] = new[] { "datadisco", "data" }
        };

        /// <summary>Crea una mappatura abbinando le colonne per nome (senza accenti, maiuscole, spazi) e per sinonimi.</summary>
        public static Mappatura Automatica(string tabellaSorgente, IReadOnlyList<string> colonneSorgente,
            string tabellaDestinazione, IReadOnlyList<InfoColonna> colonneDestinazione)
        {
            var m = new Mappatura
            {
                TabellaSorgente = tabellaSorgente,
                TabellaDestinazione = tabellaDestinazione
            };

            var usate = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var dest in colonneDestinazione)
            {
                string? sorgente = TrovaSorgente(dest.Nome, colonneSorgente, usate);
                if (sorgente != null) usate.Add(sorgente);

                m.Colonne.Add(new ColonnaMappata
                {
                    Destinazione = dest.Nome,
                    Sorgente = sorgente,
                    Trasformazione = TrasformazioneSuggerita(dest.Nome, dest.Tipo)
                });
            }

            // Chiave proposta: la chiave primaria oppure "Codice"
            var pk = colonneDestinazione.FirstOrDefault(c => c.ChiavePrimaria)
                     ?? colonneDestinazione.FirstOrDefault(c => Trasformazioni.NormalizzaNome(c.Nome) == "codice");
            if (pk != null && m.Colonne.Any(c => c.Destinazione == pk.Nome && c.Usata))
            {
                m.ColonnaChiave = pk.Nome;
            }

            return m;
        }

        /// <summary>Mappatura per una tabella nuova: copia tutte le colonne della sorgente come testo.</summary>
        public static Mappatura PerNuovaTabella(string tabellaSorgente, IReadOnlyList<string> colonneSorgente, string nuovaTabella)
        {
            var m = new Mappatura
            {
                TabellaSorgente = tabellaSorgente,
                TabellaDestinazione = nuovaTabella,
                CreaNuovaTabella = true
            };
            foreach (string c in colonneSorgente)
            {
                m.Colonne.Add(new ColonnaMappata
                {
                    Destinazione = c.Trim(),
                    Sorgente = c,
                    Trasformazione = TipoTrasformazione.Testo,
                    TipoNuovaColonna = "TEXT"
                });
            }
            return m;
        }

        private static string? TrovaSorgente(string destinazione, IReadOnlyList<string> sorgenti, HashSet<string> usate)
        {
            string nd = Trasformazioni.NormalizzaNome(destinazione);
            var libere = sorgenti.Where(s => !usate.Contains(s)).ToList();

            var esatta = libere.FirstOrDefault(s => Trasformazioni.NormalizzaNome(s) == nd);
            if (esatta != null) return esatta;

            if (Sinonimi.TryGetValue(nd, out var alternative))
            {
                foreach (string alt in alternative)
                {
                    var trovata = libere.FirstOrDefault(s => Trasformazioni.NormalizzaNome(s) == alt);
                    if (trovata != null) return trovata;
                }
            }
            return null;
        }

        public static TipoTrasformazione TrasformazioneSuggerita(string nomeColonna, string tipoSqlite)
        {
            string n = Trasformazioni.NormalizzaNome(nomeColonna);
            string t = tipoSqlite.ToUpperInvariant();

            if (n == "codice" || n.Contains("barcode") || n.Contains("ean")) return TipoTrasformazione.CodiceABarre;
            if (n.Contains("prezzo") || n.Contains("listino")) return TipoTrasformazione.Prezzo;
            if (n.StartsWith("data") || t.Contains("DATE")) return TipoTrasformazione.Data;
            if (t.Contains("INT")) return TipoTrasformazione.Intero;
            if (t.Contains("REAL") || t.Contains("FLOA") || t.Contains("DOUB") || t.Contains("NUM") || t.Contains("DEC")) return TipoTrasformazione.Decimale;
            return TipoTrasformazione.Testo;
        }
    }
}
