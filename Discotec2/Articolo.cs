using System;

namespace Discotec2
{
    public class Articolo
    {
        // Elenchiamo tutte le proprietà che possiamo usare per cercare
        public string Codice { get; set; }
        public string Marca { get; set; }
        public string Sigla { get; set; }
        public string Autore { get; set; }
        public string Esecutore { get; set; }
        public string Titolo { get; set; }
        public string Genere { get; set; }
        public string Distribuzione { get; set; }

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