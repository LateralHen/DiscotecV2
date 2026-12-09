using System.Globalization;
using System.Text;

namespace Discotec2.Data.Importazione
{
    /// <summary>
    /// Come trasformare il valore letto dalla sorgente prima di scriverlo in Discotec.db.
    /// </summary>
    public enum TipoTrasformazione
    {
        Nessuna,
        Testo,
        TestoMaiuscolo,
        Intero,
        Decimale,
        Prezzo,
        Data,
        DataIso,
        CodiceABarre
    }

    /// <summary>
    /// Conversioni usate dall'importazione. Pensate per dati "sporchi" dei vecchi archivi:
    /// numeri con la virgola, prezzi con il simbolo dell'euro, date in formati diversi,
    /// codici a barre salvati come numeri (anche in notazione scientifica, tipico di Excel).
    /// </summary>
    public static class Trasformazioni
    {
        public static readonly CultureInfo Italiano = CultureInfo.GetCultureInfo("it-IT");

        private static readonly string[] FormatiData =
        {
            "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yy", "d/M/yy",
            "dd-MM-yyyy", "d-M-yyyy", "dd-MM-yy",
            "dd.MM.yyyy", "d.M.yyyy", "dd.MM.yy",
            "yyyy-MM-dd", "yyyy/MM/dd", "yyyyMMdd", "ddMMyyyy",
            "dd/MM/yyyy HH:mm:ss", "d/M/yyyy H:mm:ss", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-ddTHH:mm:ss",
            "MM/yyyy", "yyyy"
        };

        public static IReadOnlyList<TipoTrasformazione> Tutte { get; } =
            Enum.GetValues<TipoTrasformazione>();

        public static string Descrizione(TipoTrasformazione t) => t switch
        {
            TipoTrasformazione.Nessuna => "Nessuna (così com'è)",
            TipoTrasformazione.Testo => "Testo (toglie spazi)",
            TipoTrasformazione.TestoMaiuscolo => "Testo MAIUSCOLO",
            TipoTrasformazione.Intero => "Numero intero",
            TipoTrasformazione.Decimale => "Numero decimale",
            TipoTrasformazione.Prezzo => "Prezzo (0.00)",
            TipoTrasformazione.Data => "Data gg/mm/aaaa",
            TipoTrasformazione.DataIso => "Data aaaa-mm-gg",
            TipoTrasformazione.CodiceABarre => "Codice a barre",
            _ => t.ToString()
        };

        public static TipoTrasformazione DaDescrizione(string? testo)
        {
            foreach (var t in Tutte)
            {
                if (Descrizione(t) == testo) return t;
            }
            return TipoTrasformazione.Nessuna;
        }

        /// <summary>
        /// Applica la trasformazione. Lancia FormatException se il valore non è convertibile.
        /// Restituisce null per valori vuoti (tranne che per il testo, che resta "").
        /// </summary>
        public static object? Applica(object? valore, TipoTrasformazione tipo)
        {
            if (valore is null || valore is DBNull) return null;

            switch (tipo)
            {
                case TipoTrasformazione.Nessuna:
                    return valore;

                case TipoTrasformazione.Testo:
                    return ComeTesto(valore);

                case TipoTrasformazione.TestoMaiuscolo:
                    return ComeTesto(valore).ToUpper(Italiano);

                case TipoTrasformazione.Intero:
                    {
                        decimal? d = ComeDecimale(valore);
                        return d.HasValue ? (long)Math.Round(d.Value, MidpointRounding.AwayFromZero) : null;
                    }

                case TipoTrasformazione.Decimale:
                    {
                        decimal? d = ComeDecimale(valore);
                        return d.HasValue ? (double)d.Value : null;
                    }

                case TipoTrasformazione.Prezzo:
                    {
                        // Stesso formato usato dalla scheda articolo: testo con il punto, due decimali
                        decimal? d = ComeDecimale(valore);
                        return d.HasValue ? Math.Round(d.Value, 2, MidpointRounding.AwayFromZero).ToString("0.00", CultureInfo.InvariantCulture) : null;
                    }

                case TipoTrasformazione.Data:
                    {
                        DateTime? dt = ComeData(valore);
                        return dt?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture);
                    }

                case TipoTrasformazione.DataIso:
                    {
                        DateTime? dt = ComeData(valore);
                        return dt?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                    }

                case TipoTrasformazione.CodiceABarre:
                    return ComeCodice(valore);

                default:
                    return valore;
            }
        }

        public static string ComeTesto(object valore)
        {
            string s = valore switch
            {
                string str => str,
                DateTime dt => dt.TimeOfDay == TimeSpan.Zero
                    ? dt.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture)
                    : dt.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture),
                double d => d.ToString("R", CultureInfo.InvariantCulture),
                float f => f.ToString("R", CultureInfo.InvariantCulture),
                IFormattable fmt => fmt.ToString(null, CultureInfo.InvariantCulture),
                _ => valore.ToString() ?? string.Empty
            };
            // I vecchi archivi a volte contengono caratteri NUL o spazi di riempimento
            return s.Replace("\0", string.Empty).Trim();
        }

        public static decimal? ComeDecimale(object valore)
        {
            switch (valore)
            {
                case decimal m: return m;
                case double d: return (decimal)d;
                case float f: return (decimal)f;
                case long l: return l;
                case int i: return i;
                case short sh: return sh;
                case byte b: return b;
                case bool bo: return bo ? 1 : 0;
            }

            string s = ComeTesto(valore)
                .Replace("€", string.Empty)
                .Replace("EUR", string.Empty, StringComparison.OrdinalIgnoreCase)
                .Replace("L.", string.Empty)
                .Replace(" ", string.Empty)
                .Replace(" ", string.Empty)
                .Replace("'", string.Empty);

            if (s.Length == 0) return null;

            int ultimoPunto = s.LastIndexOf('.');
            int ultimaVirgola = s.LastIndexOf(',');
            if (ultimoPunto >= 0 && ultimaVirgola >= 0)
            {
                // Il separatore che viene per ultimo è quello dei decimali: 1.234,56 oppure 1,234.56
                s = ultimaVirgola > ultimoPunto
                    ? s.Replace(".", string.Empty).Replace(',', '.')
                    : s.Replace(",", string.Empty);
            }
            else if (ultimaVirgola >= 0)
            {
                s = s.Count(c => c == ',') > 1 ? s.Replace(",", string.Empty) : s.Replace(',', '.');
            }
            else if (s.Count(c => c == '.') > 1)
            {
                s = s.Replace(".", string.Empty);
            }

            if (decimal.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal risultato))
            {
                return risultato;
            }
            throw new FormatException($"\"{ComeTesto(valore)}\" non è un numero");
        }

        public static DateTime? ComeData(object valore)
        {
            switch (valore)
            {
                case DateTime dt: return dt;
                case DateTimeOffset dto: return dto.DateTime;
                case double d when d > 0 && d < 2958466: return DateTime.FromOADate(d); // data seriale di Excel
            }

            string s = ComeTesto(valore);
            if (s.Length == 0) return null;

            if (DateTime.TryParseExact(s, FormatiData, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces, out DateTime esatta))
            {
                return esatta;
            }
            if (DateTime.TryParse(s, Italiano, DateTimeStyles.AllowWhiteSpaces, out DateTime generica))
            {
                return generica;
            }
            throw new FormatException($"\"{s}\" non è una data riconoscibile");
        }

        /// <summary>
        /// Normalizza un codice a barre: i numeri (anche 8.01234567891E+12 o 8012345678912.0)
        /// diventano solo cifre; spazi e trattini vengono tolti. I codici alfanumerici restano testo.
        /// </summary>
        public static string? ComeCodice(object valore)
        {
            switch (valore)
            {
                case double d: return ((decimal)d).ToString("0", CultureInfo.InvariantCulture);
                case float f: return ((decimal)f).ToString("0", CultureInfo.InvariantCulture);
                case decimal m: return m.ToString("0", CultureInfo.InvariantCulture);
                case long or int or short: return Convert.ToString(valore, CultureInfo.InvariantCulture);
            }

            string s = ComeTesto(valore).Replace(" ", string.Empty).Replace("-", string.Empty);
            if (s.Length == 0) return null;
            if (s.All(char.IsAsciiDigit)) return s;

            // "8012345678912.0", "8,01234567891E+12" ...
            string sp = s.Replace(',', '.');
            if (decimal.TryParse(sp, NumberStyles.Float, CultureInfo.InvariantCulture, out decimal num) && num == Math.Truncate(num))
            {
                return num.ToString("0", CultureInfo.InvariantCulture);
            }
            return s;
        }

        /// <summary>Nome "pulito" per confrontare colonne: minuscolo, senza accenti, spazi e simboli.</summary>
        public static string NormalizzaNome(string nome)
        {
            string decomposto = nome.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(decomposto.Length);
            foreach (char c in decomposto)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) == UnicodeCategory.NonSpacingMark) continue;
                if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            }
            return sb.ToString();
        }
    }
}
