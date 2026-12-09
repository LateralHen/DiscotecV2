using System;
using System.IO;
using System.Windows.Forms;

namespace Discotec2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Su un PC nuovo il database del gestionale non c'è e senza di esso le finestre
            // vanno in errore: lo creo vuoto (cartella, tabella Articoli e indice su Codice).
            // Poi lo si riempie con Servizio > Importa da database esterno.
            string percorsoDb = Data.Importazione.DatabaseDestinazione.PercorsoPredefinito;
            if (!File.Exists(percorsoDb))
            {
                try
                {
                    Data.Importazione.DatabaseDestinazione.CreaDatabaseVuoto(percorsoDb);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Impossibile creare il database del gestionale:\n{percorsoDb}\n\n{ex.Message}",
                        "Discotec", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }

            Application.Run(new Forms.MainForm());
        }
    }
}