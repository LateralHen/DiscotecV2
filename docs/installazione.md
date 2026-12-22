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

## Installare sul PC del negozio

1. Scarica `Discotec2-Setup-vX.Y.Z.exe` dalla pagina delle release e aprilo.
2. Se Windows mostra "PC protetto da Windows": **Ulteriori informazioni → Esegui comunque** (l'installer non è firmato).
3. Al primo avvio carica i dati con **Servizio → Importa da database esterno**, usando una *copia* del vecchio `.mdb`.

Non serve la password di amministratore. Il programma va in `%LOCALAPPDATA%\Programs\Discotec2`, i dati restano in `C:\Discotec` e non vengono toccati né aggiornando né disinstallando.

## Pubblicare una versione nuova

```powershell
git tag v2.1.0
git push origin v2.1.0
```

GitHub compila, prova l'installer e pubblica la release; i PC con il programma installato la propongono al prossimo avvio.
Un tag con il trattino (`v2.1.0-beta1`) crea una versione di prova, che non viene proposta a nessuno.

L'aggiornamento automatico funziona solo finché il repository è pubblico.

## Backup

Vedi [funzionalita.md](funzionalita.md), menu Servizio.
