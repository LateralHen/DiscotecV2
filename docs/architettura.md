# Architettura e struttura del progetto

## Albero dei file

```
DiscotecV2/
├── Discotec2.slnx                 Soluzione (configurazioni Debug / Release / lancio)
└── Discotec2/
    ├── Discotec2.csproj           Progetto WinForms net10.0-windows
    ├── Program.cs                 Punto di ingresso: avvia MainForm
    ├── Articolo.cs                Classe "filtro di ricerca"
    ├── Form1.cs / .Designer.cs    VECCHIO prototipo Access/OleDb, escluso dalla compilazione
    ├── Properties/Resources.*     Risorse (vuote)
    ├── Data/Importazione/         Importazione da archivi esterni (vedi importazione.md)
    └── Forms/
        ├── MainForm               Finestra principale, menu, pannelli Articoli e Vendita
        ├── RicercaGlobale         Ricerca su più campi
        ├── RicercaSingolaForm     Ricerca su un solo campo
        ├── Elenco1Form            Griglia risultati + stampa elenco
        ├── RecArticoloForm        Scheda articolo (dettaglio / modifica)
        ├── StampaForm             Stampa elenco filtrato per un campo
        ├── FornitoriElencoForm    Elenco fornitori (costruita da codice)
        └── ImportazioneForm       Procedura guidata di importazione (costruita da codice)
```

Ogni form è composta da tre file: `.cs` (logica), `.Designer.cs` (generato dal designer di Visual Studio) e `.resx` (risorse).

Il csproj dichiara una cartella `Data\` vuota e rimuove dalla compilazione `Form1.cs`, `Form1.Designer.cs` e `Form1.resx`. `Form1` usava una classe `Discotec2.Data.Database` (OleDb verso Access) che non esiste più: è codice morto.

## Stile architetturale

Non ci sono livelli separati: ogni form apre direttamente la connessione SQLite, costruisce la query e riempie i controlli (pattern "form + SQL"). L'unica classe di dominio è `Articolo`.

### Classe `Articolo`

Usata solo come **contenitore dei criteri di ricerca** passato a `Elenco1Form`:

| Proprietà | Uso |
|---|---|
| `Codice` | ricerca per codice (`Codice >= valore`) |
| `Marca`, `Sigla`, `Autore`, `Esecutore`, `Titolo`, `Genere`, `Distribuzione` | ricerca parziale `LIKE %valore%` |
| `IsVuoto()` | `true` se nessun campo è compilato |

## Navigazione tra le finestre

```
Program.Main
└── MainForm (massimizzata)
    ├── Articoli ─────────► pannello "Richiesta codice" ──► Elenco1Form (Show)
    ├── Ricerca
    │   ├── Globale ──────► RicercaGlobale (Show) ──► Elenco1Form (Show)
    │   └── Marca/Sigla/Autore/Esecutore/Genere/Distribuzione
    │                     ► RicercaSingolaForm (ShowDialog) ──► Elenco1Form (ShowDialog)
    ├── Fornitori ────────► (non implementato)
    ├── Vendita ──────────► pannello "Vendita per codice a barre"
    ├── Stampa
    │   └── Per titolo/Marca/Autore/Esecutore ► StampaForm (ShowDialog) ► Anteprima di stampa
    ├── Servizio
    │   ├── Caricamento archivio ASCII ► ImportazioneForm (file di testo)
    │   └── Importa da database esterno (Ctrl+I) ► ImportazioneForm (ShowDialog)
    └── Uscita

Elenco1Form
├── doppio clic / Spazio / Dettaglio ► RecArticoloForm(codice, sola lettura)
├── M / Modifica ─────────────────────► RecArticoloForm(codice, modifica)
├── Nuovo ────────────────────────────► RecArticoloForm("", modifica)
└── Stampa ───────────────────────────► Anteprima di stampa dell'elenco
```

Dopo la chiusura di una scheda `RecArticoloForm`, l'elenco ricarica i dati dal database.

## Dipendenze

- `Microsoft.Data.Sqlite`.
- `System.Data.OleDb`: solo per leggere Access ed Excel durante l'importazione (servono i driver ACE o Jet di Windows).
- Stampa: `System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog`, disegno manuale con font Courier New, pagina orizzontale.
