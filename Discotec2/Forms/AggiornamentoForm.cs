using Discotec2.Aggiornamenti;

namespace Discotec2.Forms
{
    /// <summary>Finestra con la barra di avanzamento mentre si scarica la nuova versione.</summary>
    public class AggiornamentoForm : Form
    {
        private readonly NuovaVersione _nuova;
        private readonly CancellationTokenSource _annulla = new();
        private readonly ProgressBar _barra = new() { Location = new Point(20, 55), Size = new Size(380, 25) };

        /// <summary>Installer scaricato e verificato; null se annullato o non riuscito.</summary>
        public string? Installer { get; private set; }

        public AggiornamentoForm(NuovaVersione nuova)
        {
            _nuova = nuova;
            Text = "Aggiornamento Discotec";
            Font = new Font("Segoe UI", 11F);
            AutoScaleMode = AutoScaleMode.None;
            ClientSize = new Size(420, 140);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            var testo = new Label { Text = $"Scarico la versione {nuova.Versione}...", Location = new Point(20, 20), AutoSize = true };
            var annullaButton = new Button { Text = "Annulla", Location = new Point(300, 95), Size = new Size(100, 32) };
            annullaButton.Click += (s, e) => Close();
            Controls.AddRange(new Control[] { testo, _barra, annullaButton });

            Shown += async (s, e) => await ScaricaAsync();
            FormClosing += (s, e) => _annulla.Cancel();
        }

        private async Task ScaricaAsync()
        {
            try
            {
                var avanzamento = new Progress<int>(p => { if (!IsDisposed) _barra.Value = Math.Clamp(p, 0, 100); });
                Installer = await ServizioAggiornamenti.ScaricaAsync(_nuova, avanzamento, _annulla.Token);
            }
            catch (OperationCanceledException) when (_annulla.IsCancellationRequested)
            {
                return; // finestra già chiusa dall'utente
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Aggiornamento non riuscito. Puoi continuare a usare il programma.\n\n" + ex.Message,
                    "Aggiornamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (!IsDisposed) Close();
        }
    }
}
