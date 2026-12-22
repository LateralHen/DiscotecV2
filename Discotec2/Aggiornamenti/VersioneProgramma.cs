using System.Reflection;

namespace Discotec2.Aggiornamenti
{
    /// <summary>Numero di versione tipo 2.1.0 oppure 2.1.0-beta1 (versione di prova).</summary>
    public sealed record VersioneProgramma(Version Numero, string Prova)
    {
        /// <summary>Versione del programma in esecuzione (la imposta la release su GitHub, dal tag).</summary>
        public static VersioneProgramma Attuale { get; } = Leggi(
            typeof(VersioneProgramma).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion)
            ?? new VersioneProgramma(new Version(0, 0, 0), "");

        /// <summary>Legge "v2.1.0", "2.1", "2.1.0-beta1+abc123"... Restituisce null se non è una versione.</summary>
        public static VersioneProgramma? Leggi(string? testo)
        {
            if (string.IsNullOrWhiteSpace(testo)) return null;
            string pulito = testo.Trim().TrimStart('v', 'V').Split('+')[0];
            string[] parti = pulito.Split('-', 2);
            if (!Version.TryParse(parti[0], out Version? v)) return null;
            return new VersioneProgramma(new Version(v.Major, v.Minor, Math.Max(v.Build, 0)), parti.Length > 1 ? parti[1] : "");
        }

        /// <summary>A parità di numero, la versione definitiva è più nuova di quella di prova.</summary>
        public bool PiuNuovaDi(VersioneProgramma altra)
        {
            int confronto = Numero.CompareTo(altra.Numero);
            return confronto != 0 ? confronto > 0 : Prova == "" && altra.Prova != "";
        }

        public override string ToString() => Prova == "" ? Numero.ToString() : $"{Numero}-{Prova}";
    }
}
