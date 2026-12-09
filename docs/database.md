# Database

- Motore: **SQLite**
- File: `C:\Discotec\Discotec.db`
- Origine: conversione dell'archivio Access del vecchio programma VB6.
- All'avvio, se `Discotec.db` manca, il programma lo crea vuoto con la sola tabella `Articoli` (Codice NUMERIC, Esistenza/Scorta/Quantità INTEGER, prezzi e date TEXT) e un indice su Codice. Non fa migrazioni: un database esistente viene letto così com'è.

Lo schema qui sotto è **ricostruito dal codice** (i campi che il programma legge o scrive). Il file `.db` non è nel repository, quindi tipi e colonne extra vanno verificati sul database reale, ad esempio con:

```sql
PRAGMA table_info(Articoli);
```

## Tabella `Articoli`

| Colonna | Significato | Tipo osservato / note | Letta da | Scritta da |
|---|---|---|---|---|
| `Codice` | Codice a barre (EAN) | Numerico (probabilmente `REAL`): il programma toglie il `.0` e lo mostra a 13 cifre con zeri a sinistra | tutte | — |
| `Marca` | Etichetta discografica | testo | tutte | Scheda |
| `Sigla` | Numero di catalogo | testo | tutte | Scheda |
| `Autore` | Autore / compositore | testo | Scheda, Stampa | Scheda |
| `Esecutore` | Artista esecutore | testo | Scheda, Stampa | Scheda |
| `Titolo` | Titolo del disco | testo | Scheda, Stampa | Scheda |
| `Tipo` | Tipo di supporto | testo | Scheda | — |
| `Quantità` | Numero di supporti (es. doppio CD) | nome con accento | Scheda | — |
| `Distribuzione` | Distributore | testo | Scheda | Scheda |
| `Collocazione` | Posizione in negozio | testo | Scheda | Scheda |
| `DataFC` | "Data disco" | data/testo | Scheda | — |
| `DataUscita` | Data di uscita | data/testo | Scheda | — |
| `Genere` | Genere musicale | testo | Scheda | Scheda |
| `Esistenza` | Giacenza in magazzino | intero | Elenco, Vendita, Scheda, Stampa | **Vendita** |
| `Scorta` | Scorta minima | numero | Scheda | — |
| `Cliente` | Cliente che ha prenotato/ordinato | testo | Scheda, Stampa | — |
| `PrezzoVendita` | Prezzo al pubblico | numero con punto decimale; salvato come stringa tipo `"19.70"` | Elenco, Scheda | Scheda |
| `PrezzoListino` | Prezzo di listino | come sopra | Scheda | Scheda |
| `Iva` | Aliquota IVA | testo/numero | Scheda | Scheda |

Nessun'altra tabella è usata dal codice attuale (fornitori, venduti, distribuzioni non hanno ancora una parte di programma).

## Query usate

| Dove | Query | Note |
|---|---|---|
| Elenco1Form | `SELECT Codice, Marca, Sigla, Esistenza, PrezzoVendita FROM Articoli [WHERE …] ORDER BY Codice LIMIT 200` | filtri in AND; `Codice >= @Codice`, gli altri `LIKE %x%`. Massimo 200 righe |
| RecArticoloForm (carica) | `SELECT * FROM Articoli WHERE Codice = @cod` | |
| RecArticoloForm (salva) | `UPDATE Articoli SET Marca, Sigla, Autore, Esecutore, Titolo, Distribuzione, Collocazione, Genere, Iva, PrezzoVendita, PrezzoListino WHERE Codice = @cod` | non esiste un `INSERT` |
| MainForm – Vendita (cerca) | `SELECT Marca, Sigla, Esistenza FROM Articoli WHERE Codice LIKE @cod%` | prende la prima riga trovata |
| MainForm – Vendita (conferma) | `UPDATE Articoli SET Esistenza = Esistenza - @qta WHERE Codice LIKE @cod%` | qta positiva = vendita, negativa = entrata/reso |
| StampaForm | `SELECT * FROM Articoli WHERE <colonna> LIKE %valore% ORDER BY Codice` | colonna fissa scelta dal menu (Titolo, Marca, Autore, Esecutore) |

Tutti i valori inseriti dall'utente passano come parametri (`@...`). L'unico pezzo concatenato è il nome di colonna in `StampaForm`, che però arriva sempre dal codice e mai dall'utente.

## Formati

- **Codice**: mostrato con `PadLeft(13, '0')` dopo aver tolto la parte decimale.
- **Prezzi**: nel DB col punto (`19.70`); a video con la virgola (`19,70`). In salvataggio la virgola torna punto; un valore non numerico diventa `0.00`.
