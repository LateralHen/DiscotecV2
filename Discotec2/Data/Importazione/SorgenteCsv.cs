using System.Text;

namespace Discotec2.Data.Importazione
{
    /// <summary>
    /// File di testo delimitato (CSV, TXT, esportazioni "ASCII" dei vecchi programmi).
    /// Il file è una sola "tabella" che prende il nome del file.
    /// Riconosce da solo separatore (; , tab |) e codifica (UTF-8 oppure Windows-1252/ANSI).
    /// </summary>
    public sealed class SorgenteCsv : ISorgenteDati
    {
        private static readonly char[] SeparatoriCandidati = { ';', '\t', ',', '|' };

        private readonly string _nomeTabella;
        private readonly List<string> _colonne = new();
        private readonly List<string?[]> _righe = new();

        public string Descrizione { get; }

        public char Separatore { get; }
        public Encoding Codifica { get; }

        static SorgenteCsv()
        {
            // Necessario per leggere i file ANSI (Windows-1252) in .NET
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        public SorgenteCsv(string percorso, OpzioniSorgente opzioni)
        {
            _nomeTabella = Path.GetFileNameWithoutExtension(percorso);

            byte[] byteFile = File.ReadAllBytes(percorso);
            Codifica = opzioni.Codifica ?? RiconosciCodifica(byteFile);
            string testo = Codifica.GetString(byteFile);
            if (testo.Length > 0 && testo[0] == '﻿') testo = testo[1..];

            Separatore = opzioni.Separatore ?? RiconosciSeparatore(testo);

            List<string[]> tutte = Analizza(testo, Separatore);
            // Righe completamente vuote (tipico a fine file) non servono
            tutte.RemoveAll(r => r.All(string.IsNullOrWhiteSpace));

            int numeroColonne = tutte.Count == 0 ? 0 : tutte.Max(r => r.Length);
            int inizio = 0;

            if (opzioni.PrimaRigaIntestazione && tutte.Count > 0)
            {
                string[] intestazione = tutte[0];
                for (int i = 0; i < numeroColonne; i++)
                {
                    string nome = i < intestazione.Length ? intestazione[i].Trim() : string.Empty;
                    _colonne.Add(NomeUnico(nome.Length == 0 ? $"Colonna{i + 1}" : nome));
                }
                inizio = 1;
            }
            else
            {
                for (int i = 0; i < numeroColonne; i++) _colonne.Add($"Colonna{i + 1}");
            }

            for (int r = inizio; r < tutte.Count; r++)
            {
                var riga = new string?[numeroColonne];
                for (int c = 0; c < numeroColonne; c++)
                {
                    riga[c] = c < tutte[r].Length ? tutte[r][c] : null;
                }
                _righe.Add(riga);
            }

            string sep = Separatore == '\t' ? "Tab" : Separatore.ToString();
            Descrizione = $"Testo: {Path.GetFileName(percorso)} (separatore {sep}, {Codifica.WebName})";
        }

        private string NomeUnico(string nome)
        {
            string candidato = nome;
            int n = 2;
            while (_colonne.Contains(candidato, StringComparer.OrdinalIgnoreCase))
            {
                candidato = $"{nome}_{n++}";
            }
            return candidato;
        }

        private static Encoding RiconosciCodifica(byte[] dati)
        {
            if (dati.Length >= 3 && dati[0] == 0xEF && dati[1] == 0xBB && dati[2] == 0xBF) return new UTF8Encoding(false);
            if (dati.Length >= 2 && dati[0] == 0xFF && dati[1] == 0xFE) return Encoding.Unicode;
            if (dati.Length >= 2 && dati[0] == 0xFE && dati[1] == 0xFF) return Encoding.BigEndianUnicode;

            try
            {
                // Se è UTF-8 valido lo usiamo, altrimenti è quasi sicuramente un vecchio file ANSI
                new UTF8Encoding(false, true).GetString(dati);
                return new UTF8Encoding(false);
            }
            catch (DecoderFallbackException)
            {
                return Encoding.GetEncoding(1252);
            }
        }

        private static char RiconosciSeparatore(string testo)
        {
            // Si guarda la prima riga non vuota: vince il separatore che compare più volte
            string primaRiga = testo.Split('\n').Select(r => r.TrimEnd('\r')).FirstOrDefault(r => r.Trim().Length > 0) ?? string.Empty;
            char migliore = ';';
            int massimo = 0;
            foreach (char c in SeparatoriCandidati)
            {
                int conta = primaRiga.Count(x => x == c);
                if (conta > massimo)
                {
                    massimo = conta;
                    migliore = c;
                }
            }
            return migliore;
        }

        /// <summary>Parser CSV: gestisce campi tra virgolette, virgolette raddoppiate e a capo dentro le virgolette.</summary>
        private static List<string[]> Analizza(string testo, char separatore)
        {
            var righe = new List<string[]>();
            var campi = new List<string>();
            var campo = new StringBuilder();
            bool traVirgolette = false;

            for (int i = 0; i < testo.Length; i++)
            {
                char c = testo[i];

                if (traVirgolette)
                {
                    if (c == '"')
                    {
                        if (i + 1 < testo.Length && testo[i + 1] == '"')
                        {
                            campo.Append('"');
                            i++;
                        }
                        else
                        {
                            traVirgolette = false;
                        }
                    }
                    else
                    {
                        campo.Append(c);
                    }
                    continue;
                }

                if (c == '"' && campo.ToString().Trim().Length == 0)
                {
                    campo.Clear();
                    traVirgolette = true;
                }
                else if (c == separatore)
                {
                    campi.Add(campo.ToString());
                    campo.Clear();
                }
                else if (c == '\r' || c == '\n')
                {
                    if (c == '\r' && i + 1 < testo.Length && testo[i + 1] == '\n') i++;
                    campi.Add(campo.ToString());
                    campo.Clear();
                    righe.Add(campi.ToArray());
                    campi.Clear();
                }
                else
                {
                    campo.Append(c);
                }
            }

            if (campo.Length > 0 || campi.Count > 0)
            {
                campi.Add(campo.ToString());
                righe.Add(campi.ToArray());
            }

            return righe;
        }

        public IReadOnlyList<string> ElencoTabelle() => new[] { _nomeTabella };

        public IReadOnlyList<string> ElencoColonne(string tabella) => _colonne;

        public IEnumerable<object?[]> LeggiRighe(string tabella)
        {
            foreach (var riga in _righe)
            {
                yield return riga.Select(v => string.IsNullOrEmpty(v) ? null : (object?)v).ToArray();
            }
        }

        public long? ContaRighe(string tabella) => _righe.Count;

        public void Dispose()
        {
        }
    }
}
