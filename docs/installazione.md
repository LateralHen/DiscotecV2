# Installazione e avvio

## Requisiti

- **Windows** (applicazione WinForms, `net10.0-windows`).
- **.NET 10 SDK** per compilare; **.NET 10 Desktop Runtime** per eseguire una build non self-contained.
- **Visual Studio 2026** (formato soluzione `.slnx`) oppure `dotnet` CLI.
- Pacchetto NuGet: `Microsoft.Data.Sqlite` (porta con sé `SQLitePCLRaw` e la libreria nativa `e_sqlite3` per le varie piattaforme, cartella `runtimes/`). Le versioni sono in `Discotec2.csproj`.

## Database

Il programma apre **sempre** il file:

```
C:\Discotec\Discotec.db
```

La stringa di connessione `Data Source=C:\Discotec\Discotec.db;` è ripetuta come costante `ConnectionString` in quattro file: `MainForm.cs`, `Elenco1Form.cs`, `RecArticoloForm.cs`, `StampaForm.cs`. Per spostare il database bisogna cambiarla in tutti e quattro (vedi [problemi-noti.md](problemi-noti.md), si consiglia di centralizzarla).

Se il file non esiste, SQLite lo **crea vuoto** all'apertura e le query falliscono con *no such table: Articoli*.

Il database non è nel repository Git: va copiato a mano sul PC. Il file deriva dalla conversione del vecchio archivio Access (`Discotec_converted.mdb`, citato nel vecchio `Form1.cs`).

## Configurazioni di build

| Configurazione | Note |
|---|---|
| `Debug` | Sviluppo |
| `Release` | Build ottimizzata |
| `lancio` | Configurazione personalizzata definita nella soluzione e nel csproj (nessuna impostazione specifica: si comporta come una configurazione standard) |

Piattaforme: `Any CPU`, `x86`, `x64`.

## Compilare e avviare

```powershell
cd C:\Users\<utente>\Documents\GitHub\DiscotecV2
dotnet restore
dotnet build Discotec2/Discotec2.csproj -c Release
dotnet run --project Discotec2/Discotec2.csproj
```

L'eseguibile finisce in `Discotec2/bin/<Configurazione>/net10.0-windows/Discotec2.exe`.

## Distribuire su un altro PC

```powershell
dotnet publish Discotec2/Discotec2.csproj -c Release -r win-x64 --self-contained true
```

Poi copia la cartella `publish` sul PC del negozio e il database in `C:\Discotec\Discotec.db`. Con `--self-contained false` serve installare il .NET 10 Desktop Runtime.

## Backup

Il menu *Servizio → Copie di sicurezza* non è ancora implementato. Per ora fai il backup copiando `C:\Discotec\Discotec.db` a programma chiuso.
