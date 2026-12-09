# Discotec V2

Gestionale per negozio di dischi (Discotec), riscrittura in **C# / WinForms (.NET 10)** del vecchio programma VB6.
Gestisce l'archivio articoli (dischi), la ricerca, la scheda articolo, la vendita da codice a barre con aggiornamento della giacenza e le stampe di elenchi.

## In breve

| Voce | Valore |
|---|---|
| Linguaggio / UI | C# (default di .NET 10), Windows Forms |
| Framework | `net10.0-windows` |
| Database | SQLite, file fisso `C:\Discotec\Discotec.db` |
| Accesso dati | `Microsoft.Data.Sqlite` (query SQL dirette nelle form) |
| Soluzione | `Discotec2.slnx` → progetto `Discotec2/Discotec2.csproj` |
| Avvio | `Program.Main` → `Forms.MainForm` |

## Avvio rapido

1. Installa **Visual Studio 2026** (o l'SDK .NET 10) con il carico di lavoro *Sviluppo desktop .NET*.
2. Copia il database in `C:\Discotec\Discotec.db` (il percorso è scritto nel codice, vedi [docs/installazione.md](docs/installazione.md)).
3. Apri `Discotec2.slnx`, scegli la configurazione `Debug` e premi **F5**.

Da riga di comando:

```powershell
dotnet build Discotec2/Discotec2.csproj
dotnet run --project Discotec2/Discotec2.csproj
```

## Documentazione

| Documento | Contenuto |
|---|---|
| [docs/installazione.md](docs/installazione.md) | Requisiti, configurazioni di build, database, distribuzione |
| [docs/architettura.md](docs/architettura.md) | Struttura del progetto, classi, navigazione tra le finestre |
| [docs/database.md](docs/database.md) | Tabella `Articoli`, campi, tipi, query usate dal programma |
| [docs/funzionalita.md](docs/funzionalita.md) | Manuale d'uso: ogni menu e finestra, tasti rapidi, flussi tipici |
| [docs/problemi-noti.md](docs/problemi-noti.md) | Bug, funzioni non ancora implementate e miglioramenti consigliati |

## Stato del progetto

Funzionano: ricerca per codice, ricerca globale e per singolo campo, elenco articoli, scheda articolo (visualizza/modifica), vendita/reso da barcode, stampe per Titolo/Marca/Autore/Esecutore.

Non ancora implementati (voci di menu presenti ma senza effetto): menu **Fornitori**, **Servizio** (backup, ripristino, riorganizzazione, import ASCII, azzeramenti), stampe **Fornitori / Venduti / Venduti distribuzione**, e nell'elenco articoli **Elimina / Cerca / Successivi / Precedenti**. L'inserimento di un **nuovo articolo** non salva ancora nulla. Dettagli in [docs/problemi-noti.md](docs/problemi-noti.md).
