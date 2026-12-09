# Problemi noti e miglioramenti consigliati

Elenco ricavato dalla lettura del codice (dicembre 2026). Aggiornato il 4 dicembre 2026: 13 bug su 14 sono stati corretti (colonna *Stato*). Le correzioni compilano senza errori né avvisi, ma non sono ancora state provate sul database vero.

## Bug

| # | Gravità | Dove | Problema | Suggerimento | Stato |
|---|---|---|---|---|---|
| 1 | Alta | `RecArticoloForm.CaricaDatiArticolo` | Resta un messaggio di debug: ogni volta che si apre una scheda compare *"Il tipo di dato nel DB è: …"*. | Togliere le due righe con `GetFieldType` e `MessageBox.Show`. | ✅ Risolto: righe di debug tolte. |
| 2 | Alta | `Elenco1Form` → *Nuovo* / `RecArticoloForm.ConfermaButton_Click` | Il nuovo articolo esegue un `UPDATE … WHERE Codice = ''`: non salva niente ma mostra "Modifiche salvate correttamente". | Se `_codiceArticolo` è vuoto fare un `INSERT` con il codice letto da `txtCodiceBarre` (controllando che non esista già). | ✅ Risolto: per un articolo nuovo viene fatto un `INSERT`. Il codice è obbligatorio e si controlla che non esista già. I codici numerici si salvano come numero, come quelli già in archivio. In modifica il codice resta in sola lettura. |
| 3 | Alta | `Elenco1Form.printDocument1_PrintPage` | La stampa legge le colonne `Autore`, `Titolo`, `Esecutore` dalla griglia, ma la query carica solo `Codice, Marca, Sigla, Esistenza, PrezzoVendita`: la stampa dell'elenco va in errore. | Aggiungere le colonne alla `SELECT` (e nasconderle in griglia) oppure stampare solo quelle presenti. | ✅ Risolto: le colonne vengono caricate e nascoste in griglia. |
| 4 | Media | `MainForm.ConfermaVenditaButton_Click` | L'`UPDATE` usa `Codice LIKE 'codice%'`: un codice parziale aggiorna **tutti** gli articoli che iniziano così. | Usare `Codice = @cod` (o il codice esatto trovato dalla ricerca). | ✅ Risolto: l'`UPDATE` usa il codice esatto dell'articolo trovato con la ricerca. La ricerca preferisce il codice identico, altrimenti prende il primo che inizia così. |
| 5 | Media | `MainForm.CercaArticoloPerVendita` | Se il codice non esiste non succede nulla: restano i dati dell'articolo precedente in Marca/Sigla/Esistenza e si può confermare la vendita su un codice inesistente. | Svuotare i campi e avvisare "codice non trovato". | ✅ Risolto: i campi si svuotano e compare "Codice non trovato". La conferma è bloccata finché non è stato trovato un articolo. Se si cambia il codice a mano, bisogna ripetere la ricerca. |
| 6 | Media | `Elenco1Form.CaricaArticoliDinamico` | Il filtro **Sigla** non viene mai applicato (manca il blocco `if` corrispondente): Ricerca → Sigla e il campo Sigla della globale non filtrano. | Aggiungere `Sigla LIKE @Sigla`. | ✅ Risolto. |
| 7 | Media | `RecArticoloForm` | In modifica si possono scrivere Tipo, Quantità, Date, Esistenza, Scorta, Cliente, Codice, ma non vengono salvati. | Salvarli nell'`UPDATE` o lasciarli in sola lettura. | ✅ Risolto: Tipo, Quantità, DataFC, DataUscita, Esistenza, Scorta e Cliente ora vengono salvati. Esistenza, Scorta e Quantità devono essere numeri interi (un campo vuoto vale 0). Il codice resta in sola lettura in modifica. |
| 8 | Bassa | `MainForm.QuantitaVenditaBox_KeyDown` | Il gestore (conferma vendita con Spazio) non è collegato nel designer, quindi non scatta. | Collegare l'evento o togliere il metodo. | ✅ Risolto: l'evento è collegato e lo spazio non finisce più nel campo. |
| 9 | Bassa | `Elenco1Form_KeyDown` | Esc dovrebbe chiudere l'elenco, ma la form non ha `KeyPreview = true`, quindi con il focus sulla griglia l'evento non arriva. | Impostare `KeyPreview = true`. | ✅ Risolto. |
| 10 | Bassa | `Elenco1Form.printDocument1_PrintPage` | L'intestazione mostra `Rows.Count - 1` articoli: con `AllowUserToAddRows = false` il numero è sbagliato di uno. Inoltre in fondo alla stampa `totalePagine` non è usato. | Usare `Rows.Count`. | ✅ Risolto, e `totalePagine` è stato tolto. |
| 11 | Bassa | `StampaForm.printDocument1_PrintPage` | A fine stampa non azzera `_numeroPagina`: stampando dall'anteprima la numerazione riparte dal valore precedente. | Azzerare anche `_numeroPagina`. | ✅ Risolto. |
| 12 | Bassa | `Elenco1Form.CaricaArticoliDinamico` | In caso di errore di connessione `Path.GetFullPath(ConnectionString)` mostra un percorso senza senso, poi il codice prova comunque la query. | Mostrare il percorso del DB e uscire dal metodo. | ✅ Risolto. |
| 13 | Bassa | `Elenco1Form` / `RecArticoloForm` | `Codice` sembra salvato come numero reale: la ricerca `Codice >= …` e `Codice = …` dipende da come SQLite confronta testo e numeri, e gli zeri iniziali dell'EAN si perdono. | Valutare di convertire la colonna in `TEXT` a 13 cifre. | ⏳ Aperto: per convertire la colonna serve una migrazione del database vero, da decidere e provare su una copia. |
| 14 | Bassa | Elenco articoli | Massimo 200 righe (`LIMIT 200`) e *Successivi/Precedenti* non implementati: oltre i 200 risultati non si vede il resto. | Implementare la paginazione. | ✅ Risolto: *Successivi* e *Precedenti* mostrano le pagine da 200 articoli e il titolo della finestra indica quali righe si stanno vedendo. La stampa dell'elenco riguarda la pagina visualizzata. |

## Funzioni non ancora implementate

- Menu **Fornitori** → Stampa. (Fornitori → Elenco è stato implementato con `FornitoriElencoForm`, che mostra la tabella `Fornitori`.)
- Menu **Servizio**: Copie di sicurezza, Ripristino dati, Riorganizzazione mensile, Imposta distribuzione, Caricamento archivio ASCII, Azzera venduti distribuzione, Azzera venduti.
- **Stampa** → Fornitori, Venduti distribuzione, Venduti.
- **Elenco articoli** → Elimina, Cerca (Successivi e Precedenti sono stati implementati).
- **Vendita**: campo Cliente, registro delle vendite (oggi cambia solo la giacenza, nessuno storico), messaggio di conferma.

## Miglioramenti tecnici consigliati

1. **Percorso del database in un unico posto** (es. `appsettings.json` o `Properties.Settings`) invece di 4 costanti uguali.
2. **Livello dati separato** (es. `ArticoliRepository`) per togliere SQL dalle form e riusare le query.
3. Pulizia: eliminare `Form1.*` (vecchio prototipo OleDb, già escluso dalla compilazione), la cartella `Data\` vuota e gli `using` inutili (`System.Reflection.Emit`, `VisualStyleElement`, `System.Security.AccessControl`).
4. Titoli delle finestre: molte mostrano ancora il nome tecnico (`MainForm`, `Elenco1Form`, `RecArticoloForm`, `RicercaGlobale`).
5. Font di stampa: i `Font` creati in `PrintPage` non vengono rilasciati (`using`).
6. Comportamento finestre non uniforme: `RicercaGlobale` e l'elenco da codice si aprono con `Show()` (non modali), le ricerche singole con `ShowDialog()`.
7. Aggiungere un `.gitignore` per `*.db` se mai il database finisse nella cartella del repository.
