# Importazione da database esterni

Menu **Servizio → Importa da database esterno (Access, Excel, CSV, SQLite)...** (oppure **Ctrl+I**).
La voce già esistente **Servizio → Caricamento archivio ASCII** apre la stessa procedura con "File di testo" già selezionato.

## Sorgenti supportate

| Sorgente | File | Note |
|---|---|---|
| Access | `.mdb` (Access 97/2000/2003, il "vecchio Access"), `.accdb` | Anche con password. Si possono importare tabelle e query salvate. |
| Excel | `.xls`, `.xlsx`, `.xlsm` | Ogni foglio è una tabella. Colonne miste numeri/testo lette come testo. |
| Testo | `.csv`, `.txt`, `.tsv`, `.asc` | Separatore (`;` `,` Tab `|`) e codifica (UTF-8 / ANSI Windows-1252 / DOS 850) riconosciuti da soli o scelti a mano. |
| SQLite | `.db`, `.sqlite` | Per esempio una vecchia copia di Discotec.db. |

### Driver per Access ed Excel

Access ed Excel si leggono con i driver OLE DB di Windows (pacchetto NuGet `System.Data.OleDb`):

- **Microsoft Access Database Engine (ACE)**: legge `.mdb`, `.accdb`, `.xls`, `.xlsx`. Se sul PC c'è Office di solito è già presente; altrimenti installare *Microsoft Access Database Engine 2016 Redistributable* **con lo stesso numero di bit del programma** (oggi il programma è AnyCPU, quindi gira a 64 bit su Windows a 64 bit).
- **Jet 4.0**: incluso in Windows, legge solo `.mdb`, ma esiste **solo a 32 bit**: viene usato se il programma è compilato come x86.

Se nessun driver è disponibile il programma lo dice chiaramente, con queste indicazioni.

## La procedura in 4 passi

1. **Sorgente** – tipo di archivio, file, eventuale password, opzioni per i file di testo, percorso di Discotec.db.
   Se Discotec.db non esiste ancora (per esempio su un PC nuovo), il programma propone di **crearlo vuoto** con la tabella *Articoli* del gestionale, pronto per essere riempito dall'importazione.
2. **Tabella** – elenco delle tabelle del file con anteprima delle prime 100 righe; si sceglie in quale tabella del gestionale importare (proposta: stessa tabella per nome, altrimenti *Articoli*) oppure **(nuova tabella...)** per copiare i dati in una tabella nuova (utile per fornitori, clienti, distribuzioni... che il gestionale non ha ancora).
3. **Mappatura** – per ogni colonna del gestionale: da quale colonna del file prenderla, un esempio del dato, un eventuale **valore fisso** (usato quando il file è vuoto) e la **conversione**. Le colonne vengono abbinate da sole per nome (senza badare a maiuscole, accenti e spazi: `Quantità` = `QUANTITA`) e per sinonimi tipici (`Giacenza` → Esistenza, `Barcode`/`EAN` → Codice, `Etichetta` → Marca, `Prezzo` → PrezzoVendita, ...). **Anteprima risultato** mostra le righe come verranno scritte; i valori non convertibili sono segnati con ⚠.
   La mappatura si può **salvare e ricaricare** (file `.json` in `%AppData%\Discotec2\Mappature`) per ripetere la stessa importazione.
4. **Esecuzione** – **Prova senza salvare** fa tutto il lavoro e mostra il resoconto senza toccare il database; **Importa** lo fa davvero. Il registro si può salvare in un file di testo.

### Modalità

| Modalità | Cosa fa | Chiave |
|---|---|---|
| Aggiungi | Inserisce le righe. Con una chiave, salta quelle già presenti (niente doppioni). | facoltativa |
| Aggiungi i nuovi e aggiorna gli esistenti | Aggiorna le righe con la stessa chiave, inserisce le altre. | obbligatoria |
| Aggiorna solo gli esistenti | Per esempio un listino prezzi o le giacenze: aggiorna e non aggiunge. | obbligatoria |
| Svuota la tabella e reimporta tutto | Cancella le righe attuali e importa. Chiede conferma. | facoltativa |

Per *Articoli* la chiave proposta è **Codice**.

### Conversioni

| Conversione | Esempi |
|---|---|
| Testo | toglie spazi iniziali/finali e caratteri nulli |
| Testo MAIUSCOLO | |
| Numero intero / decimale | accetta `19,70`, `1.234,56`, `1,234.56`, `€ 19,70` |
| Prezzo (0.00) | scrive testo col punto e due decimali, come la scheda articolo: `19,7` → `19.70` |
| Data gg/mm/aaaa, Data aaaa-mm-gg | riconosce `31/12/2005`, `31-12-05`, `2005-12-31`, `20051231`, date di Excel |
| Codice a barre | `8.01234567891E+12` o `8012345678912.0` → `8012345678912`; toglie spazi e trattini |

## Sicurezza dei dati

- Il file sorgente non viene mai modificato: Access ed Excel vengono letti da una copia temporanea, SQLite in sola lettura.
- Prima di ogni importazione vera viene fatta una **copia di sicurezza completa** di Discotec.db in `C:\Discotec\Backup\Discotec_prima_import_AAAAMMGG_HHMMSS.db`. Per tornare indietro basta chiudere il programma e rimettere quella copia al posto di Discotec.db.
- Tutta l'importazione avviene in **un'unica transazione**: se si interrompe, se c'è un errore grave o se è una prova, non resta nulla di scritto a metà.
- Le righe con valori non convertibili vengono saltate e segnalate nel registro (oppure, con *Fermati al primo errore*, l'importazione si ferma e non salva nulla).

## Codice

```
Discotec2/Data/Importazione/
├── ISorgenteDati.cs          interfaccia comune, TipoSorgente, OpzioniSorgente, FabbricaSorgenti
├── SorgenteOleDb.cs          Access ed Excel (OLE DB: ACE 16/12, Jet 4.0)
├── SorgenteCsv.cs            file di testo delimitati
├── SorgenteSqlite.cs         altro database SQLite
├── Trasformazioni.cs         conversioni dei valori
├── Mappatura.cs              regole colonna per colonna, abbinamento automatico, salvataggio JSON
├── DatabaseDestinazione.cs   schema di Discotec.db (PRAGMA table_info) e copia di sicurezza
└── MotoreImportazione.cs     anteprima, verifica ed esecuzione in transazione
Discotec2/Forms/ImportazioneForm.cs   procedura guidata (costruita da codice, senza Designer)
```

Per aggiungere una nuova sorgente basta implementare `ISorgenteDati` e aggiungerla a `FabbricaSorgenti`.

## Limiti noti

- `1.234` senza virgola viene letto come 1,234 (decimale), non come milleduecento.
- Una tabella nuova ha tutte le colonne del tipo scelto nella griglia (predefinito TEXT) e nessuna chiave primaria.
- Se si torna dal passo 3 al passo 2 e si va avanti, la mappatura viene ricalcolata: salvarla prima se è stata modificata a mano.
