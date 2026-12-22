using System.Diagnostics;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text.Json;

namespace Discotec2.Aggiornamenti
{
    /// <summary>Installer di una versione pubblicata su GitHub.</summary>
    public sealed record NuovaVersione(VersioneProgramma Versione, Uri Indirizzo, string Sha256);

    /// <summary>
    /// Cerca una versione nuova tra le release di GitHub, scarica l'installer e lo avvia.
    /// Funziona finché il repository è pubblico: non serve nessuna password sul PC del negozio.
    /// </summary>
    public static class ServizioAggiornamenti
    {
        private const string UltimaRelease = "https://api.github.com/repos/LateralHen/DiscotecV2/releases/latest";

        /// <summary>Vero se il programma è stato installato con l'installer (e non lanciato da Visual Studio o dallo zip).</summary>
        public static bool Installato => File.Exists(Path.Combine(AppContext.BaseDirectory, "unins000.exe"));

        private static HttpClient CreaClient(TimeSpan attesa)
        {
            var client = new HttpClient { Timeout = attesa };
            client.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("Discotec2", VersioneProgramma.Attuale.Numero.ToString()));
            return client;
        }

        /// <summary>Restituisce la versione nuova, oppure null se il programma è già aggiornato.</summary>
        public static async Task<NuovaVersione?> CercaAsync()
        {
            using HttpClient client = CreaClient(TimeSpan.FromSeconds(15));
            return Interpreta(await client.GetStringAsync(UltimaRelease), VersioneProgramma.Attuale);
        }

        public static NuovaVersione? Interpreta(string json, VersioneProgramma attuale)
        {
            using JsonDocument doc = JsonDocument.Parse(json);
            VersioneProgramma? versione = VersioneProgramma.Leggi(doc.RootElement.GetProperty("tag_name").GetString());
            if (versione == null || !versione.PiuNuovaDi(attuale)) return null;

            foreach (JsonElement file in doc.RootElement.GetProperty("assets").EnumerateArray())
            {
                string nome = file.GetProperty("name").GetString() ?? "";
                if (!nome.StartsWith("Discotec2-Setup", StringComparison.OrdinalIgnoreCase) ||
                    !nome.EndsWith(".exe", StringComparison.OrdinalIgnoreCase)) continue;

                string impronta = file.TryGetProperty("digest", out JsonElement d) ? d.GetString() ?? "" : "";
                if (!impronta.StartsWith("sha256:", StringComparison.Ordinal))
                {
                    throw new InvalidDataException("La release non riporta l'impronta SHA-256 dell'installer.");
                }
                return new NuovaVersione(versione, new Uri(file.GetProperty("browser_download_url").GetString()!), impronta[7..]);
            }
            return null; // release senza installer (come la 2.0.0): non c'è niente da proporre
        }

        /// <summary>Scarica l'installer e controlla che sia arrivato intero. Restituisce il percorso del file.</summary>
        public static async Task<string> ScaricaAsync(NuovaVersione nuova, IProgress<int> avanzamento, CancellationToken annulla)
        {
            string cartella = Directory.CreateTempSubdirectory("Discotec2_").FullName;
            string percorso = Path.Combine(cartella, $"Discotec2-Setup-{nuova.Versione}.exe");

            using HttpClient client = CreaClient(TimeSpan.FromMinutes(30));
            using HttpResponseMessage risposta = await client.GetAsync(nuova.Indirizzo, HttpCompletionOption.ResponseHeadersRead, annulla);
            risposta.EnsureSuccessStatusCode();
            long totale = risposta.Content.Headers.ContentLength ?? 0;

            using (Stream origine = await risposta.Content.ReadAsStreamAsync(annulla))
            using (FileStream destinazione = File.Create(percorso))
            {
                byte[] blocco = new byte[81920];
                long scaricati = 0;
                int letti;
                while ((letti = await origine.ReadAsync(blocco, annulla)) > 0)
                {
                    await destinazione.WriteAsync(blocco.AsMemory(0, letti), annulla);
                    scaricati += letti;
                    if (totale > 0) avanzamento.Report((int)(scaricati * 100 / totale));
                }
            }

            string impronta;
            using (FileStream f = File.OpenRead(percorso))
            {
                impronta = Convert.ToHexString(await SHA256.HashDataAsync(f, annulla));
            }
            if (!impronta.Equals(nuova.Sha256, StringComparison.OrdinalIgnoreCase))
            {
                File.Delete(percorso);
                throw new InvalidDataException("Il file scaricato non corrisponde a quello pubblicato. Riprova più tardi.");
            }
            return percorso;
        }

        /// <summary>
        /// Avvia l'installer senza domande. Lui aspetta che il programma si chiuda, sostituisce i file e lo riapre.
        /// </summary>
        public static void AvviaInstaller(string percorso)
        {
            var info = new ProcessStartInfo(percorso) { UseShellExecute = false };
            info.ArgumentList.Add("/SILENT");
            info.ArgumentList.Add("/NORESTART");
            info.ArgumentList.Add("/RIAVVIA=1");
            Process.Start(info);
        }
    }
}
