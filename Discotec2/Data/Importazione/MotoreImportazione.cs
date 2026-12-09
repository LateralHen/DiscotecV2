using System.Data;
using System.Diagnostics;
using Microsoft.Data.Sqlite;

namespace Discotec2.Data.Importazione
{
    public class RisultatoImportazione
    {
        public long Lette { get; set; }
        public long Inserite { get; set; }
        public long Aggiornate { get; set; }
        public long Saltate { get; set; }
        public long Errori { get; set; }
        public long Eliminate { get; set; }
        public bool Simulazione { get; set; }
        public bool Annullata { get; set; }
        public bool Fallita { get; set; }
        public string? FileBackup { get; set; }
        public TimeSpan Durata { get; set; }
        public List<string> Messaggi { get; } = new();

        public string Riepilogo()
        {
            string stato = Fallita ? "NON COMPLETATA (nessuna modifica salvata)"
                : Annullata ? "ANNULLATA (nessuna modifica salvata)"
                : Simulazione ? "SIMULAZIONE (nessuna modifica salvata)"
                : "COMPLETATA";
            var righe = new List<string>
            {
                $"Importazione {stato}",
                $"Righe lette: {Lette}",
                $"Inserite: {Inserite}",
                $"Aggiornate: {Aggiornate}",
                $"Saltate: {Saltate}",
                $"Con errori: {Errori}"
            };
            if (Eliminate > 0) righe.Add($"Righe eliminate prima dell'import: {Eliminate}");
            if (FileBackup != null) righe.Add($"Copia di sicurezza: {FileBackup}");
            righe.Add($"Durata: {Durata:mm\\:ss}");
            return string.Join(Environment.NewLine, righe);
        }
    }

    /// <summary>
    /// Esegue l'importazione: legge le righe dalla sorgente, applica la mappatura e le trasformazioni
    /// e scrive in Discotec.db dentro un'unica transazione. Se qualcosa va storto (o è una simulazione)
    /// non viene salvato nulla. Prima di scrivere fa sempre una copia di sicurezza del database.
    /// </summary>
    public static class MotoreImportazione
    {
        private const int MassimoMessaggi = 500;

        /// <summary>Anteprima dei dati come verranno scritti (prime righe), con gli errori di conversione evidenziati.</summary>
        public static DataTable Anteprima(ISorgenteDati sorgente, Mappatura m, int massimoRighe = 100)
        {
            var colonneUsate = m.Colonne.Where(c => c.Usata).ToList();
            var colonneSorgente = sorgente.ElencoColonne(m.TabellaSorgente);
            var indici = IndiciSorgente(colonneUsate, colonneSorgente);

            var dt = new DataTable();
            foreach (var c in colonneUsate)
            {
                dt.Columns.Add(NomeColonnaUnico(dt, c.Destinazione), typeof(string));
            }

            int n = 0;
            foreach (var riga in sorgente.LeggiRighe(m.TabellaSorgente))
            {
                if (n++ >= massimoRighe) break;
                var r = dt.NewRow();
                for (int i = 0; i < colonneUsate.Count; i++)
                {
                    try
                    {
                        object? v = CalcolaValore(colonneUsate[i], indici[i], riga);
                        r[i] = v == null ? "(vuoto)" : Trasformazioni.ComeTesto(v);
                    }
                    catch (Exception ex) when (ex is FormatException or OverflowException)
                    {
                        r[i] = "⚠ " + ex.Message;
                    }
                }
                dt.Rows.Add(r);
            }
            return dt;
        }

        private static string NomeColonnaUnico(DataTable dt, string nome)
        {
            string candidato = nome;
            int n = 2;
            while (dt.Columns.Contains(candidato)) candidato = $"{nome} ({n++})";
            return candidato;
        }

        /// <summary>Controlla la mappatura prima di partire. Restituisce l'elenco dei problemi (vuoto = tutto ok).</summary>
        public static List<string> Verifica(Mappatura m, IReadOnlyList<string> colonneSorgente, IReadOnlyList<string>? tabelleDestinazione)
        {
            var problemi = new List<string>();
            var usate = m.Colonne.Where(c => c.Usata).ToList();

            if (string.IsNullOrWhiteSpace(m.TabellaDestinazione)) problemi.Add("Manca la tabella di destinazione.");
            if (usate.Count == 0) problemi.Add("Nessuna colonna da importare: abbina almeno una colonna o indica un valore fisso.");

            foreach (var c in usate.Where(c => !string.IsNullOrEmpty(c.Sorgente)))
            {
                if (!colonneSorgente.Contains(c.Sorgente!)) problemi.Add($"La colonna \"{c.Sorgente}\" non esiste nella sorgente.");
            }

            var doppie = usate.GroupBy(c => c.Destinazione, StringComparer.OrdinalIgnoreCase).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            foreach (string d in doppie) problemi.Add($"La colonna di destinazione \"{d}\" compare più volte.");
            if (usate.Any(c => string.IsNullOrWhiteSpace(c.Destinazione))) problemi.Add("C'è una colonna di destinazione senza nome.");

            if (m.CreaNuovaTabella)
            {
                if (tabelleDestinazione != null && tabelleDestinazione.Contains(m.TabellaDestinazione, StringComparer.OrdinalIgnoreCase))
                {
                    problemi.Add($"La tabella \"{m.TabellaDestinazione}\" esiste già: scegli un altro nome oppure selezionala come destinazione esistente.");
                }
                if (m.Modalita != ModalitaImportazione.Aggiungi)
                {
                    problemi.Add("Per una tabella nuova la modalità deve essere \"Aggiungi\".");
                }
            }

            if (m.RichiedeChiave && string.IsNullOrEmpty(m.ColonnaChiave))
            {
                problemi.Add("Questa modalità richiede una colonna chiave (per esempio Codice) per riconoscere le righe già presenti.");
            }
            if (!string.IsNullOrEmpty(m.ColonnaChiave) && !usate.Any(c => c.Destinazione == m.ColonnaChiave))
            {
                problemi.Add($"La colonna chiave \"{m.ColonnaChiave}\" non è abbinata a nessuna colonna della sorgente.");
            }

            return problemi;
        }

        public static RisultatoImportazione Esegui(ISorgenteDati sorgente, Mappatura m, string percorsoDb,
            bool simulazione, bool fermatiAlPrimoErrore, IProgress<long>? avanzamento, CancellationToken annulla)
        {
            var cronometro = Stopwatch.StartNew();
            var ris = new RisultatoImportazione { Simulazione = simulazione };

            var colonneUsate = m.Colonne.Where(c => c.Usata).ToList();
            var colonneSorgente = sorgente.ElencoColonne(m.TabellaSorgente);
            int[] indici = IndiciSorgente(colonneUsate, colonneSorgente);
            int indiceChiave = string.IsNullOrEmpty(m.ColonnaChiave) ? -1 : colonneUsate.FindIndex(c => c.Destinazione == m.ColonnaChiave);

            if (!simulazione)
            {
                ris.FileBackup = DatabaseDestinazione.CreaBackup(percorsoDb);
                Aggiungi(ris, $"Copia di sicurezza creata: {ris.FileBackup}");
            }

            using var cn = DatabaseDestinazione.Apri(percorsoDb);
            using var tx = cn.BeginTransaction();

            try
            {
                string tabella = DatabaseDestinazione.Quota(m.TabellaDestinazione);

                if (m.CreaNuovaTabella)
                {
                    string definizione = string.Join(", ", colonneUsate.Select(c => $"{DatabaseDestinazione.Quota(c.Destinazione)} {TipoSicuro(c.TipoNuovaColonna)}"));
                    Esegui(cn, tx, $"CREATE TABLE {tabella} ({definizione})");
                    Aggiungi(ris, $"Creata la tabella {m.TabellaDestinazione}.");
                }
                else if (m.Modalita == ModalitaImportazione.SostituisciTutto)
                {
                    ris.Eliminate = Esegui(cn, tx, $"DELETE FROM {tabella}");
                    Aggiungi(ris, $"Eliminate {ris.Eliminate} righe esistenti da {m.TabellaDestinazione}.");
                }

                // Comandi preparati una volta e riusati per ogni riga
                string elencoColonne = string.Join(", ", colonneUsate.Select(c => DatabaseDestinazione.Quota(c.Destinazione)));
                string elencoParametri = string.Join(", ", colonneUsate.Select((c, i) => $"@p{i}"));
                using var cmdInserisci = Comando(cn, tx, $"INSERT INTO {tabella} ({elencoColonne}) VALUES ({elencoParametri})", colonneUsate.Count);

                SqliteCommand? cmdEsiste = null;
                SqliteCommand? cmdAggiorna = null;
                if (indiceChiave >= 0)
                {
                    string chiave = DatabaseDestinazione.Quota(m.ColonnaChiave!);
                    cmdEsiste = new SqliteCommand($"SELECT 1 FROM {tabella} WHERE {chiave} = @k LIMIT 1", cn, tx);
                    cmdEsiste.Parameters.Add(new SqliteParameter("@k", DBNull.Value));

                    var daAggiornare = colonneUsate.Select((c, i) => (c, i)).Where(x => x.i != indiceChiave).ToList();
                    if (daAggiornare.Count > 0)
                    {
                        string set = string.Join(", ", daAggiornare.Select(x => $"{DatabaseDestinazione.Quota(x.c.Destinazione)} = @p{x.i}"));
                        cmdAggiorna = Comando(cn, tx, $"UPDATE {tabella} SET {set} WHERE {chiave} = @p{indiceChiave}", colonneUsate.Count);
                    }
                }

                try
                {
                    var valori = new object?[colonneUsate.Count];

                    foreach (var riga in sorgente.LeggiRighe(m.TabellaSorgente))
                    {
                        annulla.ThrowIfCancellationRequested();
                        ris.Lette++;
                        if (ris.Lette % 200 == 0) avanzamento?.Report(ris.Lette);

                        if (m.SaltaRigheVuote && riga.All(v => v == null || (v is string s && string.IsNullOrWhiteSpace(s))))
                        {
                            ris.Saltate++;
                            continue;
                        }

                        try
                        {
                            for (int i = 0; i < colonneUsate.Count; i++)
                            {
                                try
                                {
                                    valori[i] = CalcolaValore(colonneUsate[i], indici[i], riga);
                                }
                                catch (Exception ex) when (ex is FormatException or OverflowException)
                                {
                                    throw new FormatException($"colonna {colonneUsate[i].Destinazione}: {ex.Message}", ex);
                                }
                            }

                            bool esiste = false;
                            if (indiceChiave >= 0)
                            {
                                object? chiave = valori[indiceChiave];
                                if (chiave == null || (chiave is string ks && ks.Length == 0))
                                {
                                    throw new FormatException($"la chiave {m.ColonnaChiave} è vuota");
                                }
                                cmdEsiste!.Parameters[0].Value = chiave;
                                esiste = cmdEsiste.ExecuteScalar() != null;
                            }

                            switch (m.Modalita)
                            {
                                case ModalitaImportazione.Aggiungi:
                                case ModalitaImportazione.SostituisciTutto:
                                    if (esiste)
                                    {
                                        ris.Saltate++;
                                        Aggiungi(ris, $"Riga {ris.Lette}: {m.ColonnaChiave} {valori[indiceChiave]} già presente, saltata.");
                                    }
                                    else
                                    {
                                        ImpostaParametri(cmdInserisci, valori);
                                        cmdInserisci.ExecuteNonQuery();
                                        ris.Inserite++;
                                    }
                                    break;

                                case ModalitaImportazione.AggiungiEAggiorna:
                                    if (esiste)
                                    {
                                        if (cmdAggiorna != null)
                                        {
                                            ImpostaParametri(cmdAggiorna, valori);
                                            cmdAggiorna.ExecuteNonQuery();
                                        }
                                        ris.Aggiornate++;
                                    }
                                    else
                                    {
                                        ImpostaParametri(cmdInserisci, valori);
                                        cmdInserisci.ExecuteNonQuery();
                                        ris.Inserite++;
                                    }
                                    break;

                                case ModalitaImportazione.SoloAggiorna:
                                    if (esiste && cmdAggiorna != null)
                                    {
                                        ImpostaParametri(cmdAggiorna, valori);
                                        cmdAggiorna.ExecuteNonQuery();
                                        ris.Aggiornate++;
                                    }
                                    else
                                    {
                                        ris.Saltate++;
                                    }
                                    break;
                            }
                        }
                        catch (Exception ex) when (ex is FormatException or OverflowException or SqliteException)
                        {
                            ris.Errori++;
                            Aggiungi(ris, $"Riga {ris.Lette}: ERRORE {ex.Message}");
                            if (fermatiAlPrimoErrore)
                            {
                                throw new InvalidOperationException($"Interrotta alla riga {ris.Lette}: {ex.Message}", ex);
                            }
                        }
                    }
                }
                finally
                {
                    cmdEsiste?.Dispose();
                    cmdAggiorna?.Dispose();
                }

                avanzamento?.Report(ris.Lette);

                if (simulazione)
                {
                    tx.Rollback();
                }
                else
                {
                    tx.Commit();
                }
            }
            catch (OperationCanceledException)
            {
                tx.Rollback();
                ris.Annullata = true;
                Aggiungi(ris, "Importazione annullata: nessuna modifica è stata salvata.");
            }
            catch (Exception ex)
            {
                tx.Rollback();
                ris.Fallita = true;
                Aggiungi(ris, "ERRORE: " + ex.Message);
                Aggiungi(ris, "Nessuna modifica è stata salvata nel database.");
            }

            ris.Durata = cronometro.Elapsed;
            return ris;
        }

        private static int[] IndiciSorgente(List<ColonnaMappata> colonne, IReadOnlyList<string> colonneSorgente)
        {
            var indici = new int[colonne.Count];
            for (int i = 0; i < colonne.Count; i++)
            {
                indici[i] = string.IsNullOrEmpty(colonne[i].Sorgente) ? -1 : IndexOf(colonneSorgente, colonne[i].Sorgente!);
            }
            return indici;
        }

        private static int IndexOf(IReadOnlyList<string> lista, string valore)
        {
            for (int i = 0; i < lista.Count; i++)
            {
                if (string.Equals(lista[i], valore, StringComparison.OrdinalIgnoreCase)) return i;
            }
            return -1;
        }

        private static object? CalcolaValore(ColonnaMappata c, int indice, object?[] riga)
        {
            object? grezzo = indice >= 0 && indice < riga.Length ? riga[indice] : null;
            bool vuoto = grezzo == null || (grezzo is string s && string.IsNullOrWhiteSpace(s));
            if (vuoto && !string.IsNullOrEmpty(c.ValoreFisso))
            {
                grezzo = c.ValoreFisso;
            }
            return Trasformazioni.Applica(grezzo, c.Trasformazione);
        }

        private static string TipoSicuro(string tipo) => tipo.ToUpperInvariant() switch
        {
            "INTEGER" => "INTEGER",
            "REAL" => "REAL",
            _ => "TEXT"
        };

        private static SqliteCommand Comando(SqliteConnection cn, SqliteTransaction tx, string sql, int numeroParametri)
        {
            var cmd = new SqliteCommand(sql, cn, tx);
            for (int i = 0; i < numeroParametri; i++)
            {
                cmd.Parameters.Add(new SqliteParameter($"@p{i}", DBNull.Value));
            }
            return cmd;
        }

        private static void ImpostaParametri(SqliteCommand cmd, object?[] valori)
        {
            foreach (SqliteParameter p in cmd.Parameters)
            {
                int i = int.Parse(p.ParameterName.AsSpan(2));
                p.Value = valori[i] ?? DBNull.Value;
            }
        }

        private static long Esegui(SqliteConnection cn, SqliteTransaction tx, string sql)
        {
            using var cmd = new SqliteCommand(sql, cn, tx);
            return cmd.ExecuteNonQuery();
        }

        private static void Aggiungi(RisultatoImportazione ris, string messaggio)
        {
            if (ris.Messaggi.Count < MassimoMessaggi)
            {
                ris.Messaggi.Add(messaggio);
            }
            else if (ris.Messaggi.Count == MassimoMessaggi)
            {
                ris.Messaggi.Add("... altri messaggi omessi.");
            }
        }
    }
}
