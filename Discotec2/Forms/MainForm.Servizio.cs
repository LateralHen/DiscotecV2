using Discotec2.Aggiornamenti;
using Discotec2.Data;
using Discotec2.Data.Importazione;

namespace Discotec2.Forms
{
    // Menu Servizio: copie di sicurezza, ripristino e aggiornamento del programma
    public partial class MainForm
    {
        private bool _controlloInCorso;

        private void AggiungiVociServizio()
        {
            Text = $"Discotec {VersioneProgramma.Attuale}";

            copieDiSicurenzaToolStripMenuItem.Click += (s, e) => FaiCopiaDiSicurezza();
            ripristinoDatiToolStripMenuItem.Click += (s, e) => RipristinaCopia();

            var aggiorna = new ToolStripMenuItem("Controlla aggiornamenti...") { Name = "controllaAggiornamentiToolStripMenuItem" };
            aggiorna.Click += async (s, e) => await ControllaAggiornamentiAsync(richiestoDallUtente: true);
            servizioToolStripMenuItem.DropDownItems.Add(aggiorna);

            // All'avvio il controllo parte da solo, ma solo sul programma installato
            if (ServizioAggiornamenti.Installato)
            {
                Shown += async (s, e) => await ControllaAggiornamentiAsync(richiestoDallUtente: false);
            }
        }

        private void FaiCopiaDiSicurezza()
        {
            try
            {
                string copia = DatabaseDestinazione.CreaBackup(DatabaseDestinazione.PercorsoPredefinito, "manuale");
                long articoli = CopieSicurezza.Verifica(copia);

                DialogResult altrove = MessageBox.Show(this,
                    $"Copia fatta e controllata: {articoli} articoli.\n{copia}\n\nVuoi salvarne una anche altrove, per esempio su una chiavetta USB?",
                    "Copie di sicurezza", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (altrove != DialogResult.Yes) return;

                using var dlg = new SaveFileDialog
                {
                    Title = "Dove salvo la copia?",
                    FileName = Path.GetFileName(copia),
                    Filter = "Archivio Discotec (*.db)|*.db"
                };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                if (string.Equals(Path.GetFullPath(dlg.FileName), DatabaseDestinazione.PercorsoPredefinito, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidOperationException("Non puoi salvare la copia sopra al database in uso.");
                }
                File.Copy(copia, dlg.FileName, overwrite: true);
                MessageBox.Show(this, "Copia salvata in:\n" + dlg.FileName, "Copie di sicurezza", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Copia non riuscita.\n\n" + ex.Message, "Copie di sicurezza", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RipristinaCopia()
        {
            try
            {
                using var dlg = new OpenFileDialog
                {
                    Title = "Quale copia vuoi ripristinare?",
                    InitialDirectory = CopieSicurezza.Cartella(DatabaseDestinazione.PercorsoPredefinito),
                    Filter = "Archivio Discotec (*.db)|*.db"
                };
                if (dlg.ShowDialog(this) != DialogResult.OK) return;

                long articoli = CopieSicurezza.Verifica(dlg.FileName);
                DialogResult conferma = MessageBox.Show(this,
                    $"La copia contiene {articoli} articoli ed è del {File.GetLastWriteTime(dlg.FileName):dd/MM/yyyy HH:mm}.\n\n" +
                    "I dati attuali verranno sostituiti con quelli della copia: le vendite e le modifiche fatte dopo non ci saranno più.\n" +
                    "Prima salvo comunque una copia dei dati attuali.\n\nVuoi continuare?",
                    "Ripristino dati", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (conferma != DialogResult.Yes) return;

                string precedente = CopieSicurezza.Ripristina(dlg.FileName, DatabaseDestinazione.PercorsoPredefinito);
                MessageBox.Show(this, "Dati ripristinati. Chiudi e riapri le finestre degli elenchi per vederli.\n\nI dati di prima sono in:\n" + precedente,
                    "Ripristino dati", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Ripristino non riuscito.\n\n" + ex.Message, "Ripristino dati", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task ControllaAggiornamentiAsync(bool richiestoDallUtente)
        {
            if (_controlloInCorso) return;
            _controlloInCorso = true;
            try
            {
                NuovaVersione? nuova = await ServizioAggiornamenti.CercaAsync();
                if (IsDisposed) return;
                if (nuova == null)
                {
                    if (richiestoDallUtente)
                    {
                        MessageBox.Show(this, $"Hai già l'ultima versione ({VersioneProgramma.Attuale}).", "Aggiornamenti", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    return;
                }

                // Il pulsante predefinito è No: il lettore di codici a barre manda Invio e non deve far partire l'aggiornamento
                DialogResult risposta = MessageBox.Show(this,
                    $"È uscita la versione {nuova.Versione} di Discotec (ora hai la {VersioneProgramma.Attuale}).\n\n" +
                    "Vuoi aggiornare adesso? Il programma si chiude, si aggiorna e si riapre da solo. I dati restano dove sono.\n\n" +
                    "Se stai modificando una scheda, salvala prima.",
                    "Nuova versione", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2);
                if (risposta != DialogResult.Yes) return;
                richiestoDallUtente = true; // da qui in poi gli errori si mostrano

                using var finestra = new AggiornamentoForm(nuova);
                finestra.ShowDialog(this);
                if (finestra.Installer == null) return;

                DatabaseDestinazione.CreaBackup(DatabaseDestinazione.PercorsoPredefinito, "prima_aggiornamento");
                ServizioAggiornamenti.AvviaInstaller(finestra.Installer);
                Application.Exit();
            }
            catch (Exception ex)
            {
                // All'avvio, senza Internet, il programma deve aprirsi e basta
                if (richiestoDallUtente && !IsDisposed)
                {
                    MessageBox.Show(this, "Non riesco a completare l'aggiornamento.\n\n" + ex.Message, "Aggiornamenti", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                _controlloInCorso = false;
            }
        }
    }
}
