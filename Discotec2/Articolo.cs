using System;

namespace Discotec2
{
    public class Articolo
    {
        // Elenchiamo tutte le proprietà che possiamo usare per cercare
        public string Codice { get; set; } = string.Empty;
        public string Marca { get; set; } = string.Empty;
        public string Sigla { get; set; } = string.Empty;
        public string Autore { get; set; } = string.Empty;
        public string Esecutore { get; set; } = string.Empty;
        public string Titolo { get; set; } = string.Empty;
        public string Genere { get; set; } = string.Empty;
        public string Distribuzione { get; set; } = string.Empty;

        // Metodo comodissimo per sapere se l'utente non ha scritto niente da nessuna parte
        public bool IsVuoto()
        {
            return string.IsNullOrWhiteSpace(Codice) &&
                   string.IsNullOrWhiteSpace(Marca) &&
                   string.IsNullOrWhiteSpace(Sigla) &&
                   string.IsNullOrWhiteSpace(Autore) &&
                   string.IsNullOrWhiteSpace(Esecutore) &&
                   string.IsNullOrWhiteSpace(Titolo) &&
                   string.IsNullOrWhiteSpace(Genere) &&
                   string.IsNullOrWhiteSpace(Distribuzione);
        }
    }
}