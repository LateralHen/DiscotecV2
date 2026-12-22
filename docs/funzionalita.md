# Manuale d'uso e funzionalità

All'avvio si apre la **finestra principale** a schermo intero con la barra dei menu:

**Articoli · Ricerca · Fornitori · Vendita · Stampa · Servizio · Uscita**

## Articoli – ricerca per codice

1. Clic su **Articoli**: compare il pannello *Richiesta codice* e il menu si blocca.
2. Scrivi (o leggi col lettore) un codice e premi **Invio** o **Conferma**.
3. Si apre l'**Elenco articoli** a partire da quel codice: mostra gli articoli con codice **maggiore o uguale** a quello inserito, in ordine, fino a 200 righe (come lo scorrimento del vecchio programma).
4. **Annulla** chiude il pannello e riattiva il menu.

Codice vuoto → avviso *"Inserisci un codice!"*.

## Ricerca

### Globale
Finestra con i campi **Marca, Sigla, Autore, Esecutore, Titolo, Genere, Distribuzione**.
- Compila uno o più campi: vengono combinati in **AND**, ciascuno come ricerca parziale (es. `dec` trova `DECCA`).
- **Invio** = Cerca, **Esc** = Annulla. Se tutti i campi sono vuoti compare un avviso.
- Si apre l'elenco articoli e la finestra di ricerca si chiude.

> Il campo **Sigla** viene raccolto ma oggi non è applicato come filtro (vedi problemi noti).

### Per singolo campo
Voci **Marca, Sigla, Autore, Esecutore, Genere, Distribuzione**: piccola finestra con un solo campo. **Invio** o **Conferma** apre l'elenco filtrato; alla chiusura dell'elenco si torna alla finestra principale.

## Elenco articoli

Griglia a sola lettura con colonne **Codice, Marca, Sigla, Esistenza, PrezzoVendita** (codice a 13 cifre, prezzo con virgola e due decimali).

| Comando | Effetto |
|---|---|
| Doppio clic, **Spazio**, menu *Dettaglio* | Apre la scheda dell'articolo in sola lettura |
| **M**, menu *Modifica* | Apre la scheda direttamente in modifica |
| *Nuovo* | Apre una scheda vuota (oggi non salva, vedi problemi noti) |
| *Stampa* | Anteprima di stampa orizzontale dell'elenco |
| *Fine* | Chiude l'elenco |
| *Elimina, Cerca, Successivi, Precedenti* | Non ancora implementati |

Chiusa una scheda, l'elenco si ricarica per mostrare le modifiche. Se non ci sono risultati compare *"Nessun articolo trovato."*.

## Scheda articolo

Mostra tutti i dati: codice a barre, marca, sigla, autore, esecutore, titolo, tipo, quantità supporti, distribuzione, collocazione, data disco, data uscita, genere, esistenza, scorta, cliente, prezzo di vendita, prezzo di listino, IVA.

| Tasto / pulsante | In sola lettura | In modifica |
|---|---|---|
| **M** | Passa in modifica | – |
| **Esc** | Chiude la scheda | Annulla le modifiche e ricarica i dati originali |
| **Conferma** | nascosto | Salva nel database e torna in sola lettura |
| **Annulla** | Chiude | Chiude senza salvare |

Campi salvati da *Conferma*: Marca, Sigla, Autore, Esecutore, Titolo, Distribuzione, Collocazione, Genere, IVA, Prezzo vendita, Prezzo listino. Gli altri si possono scrivere ma **non vengono salvati** (Codice, Tipo, Quantità, Date, Esistenza, Scorta, Cliente).

## Vendita (codice a barre)

Pannello *Vendita per codice a barre* nella finestra principale.

1. Leggi il codice col lettore barcode (che invia **Invio** a fine lettura) o scrivilo e premi Invio.
2. Vengono riempiti **Marca, Sigla, Esistenza**; la **Quantità** torna a 1 e il cursore va su **Conferma**.
3. **Conferma** aggiorna la giacenza: `Esistenza = Esistenza − Quantità`.
   - Quantità **positiva** = vendita (la giacenza scende).
   - Quantità **negativa** = entrata o reso (la giacenza sale; es. `-3` carica 3 pezzi).
   - Se la quantità supera la giacenza: *"Giacenza insufficiente"*, nulla viene registrato.
4. I campi si svuotano, pronto per il codice successivo. Non compare alcun messaggio di conferma.
5. **Esci** chiude il pannello e riattiva il menu.

Il campo **Cliente** è presente ma non viene usato.

## Stampa

Voci funzionanti: **Per titolo, Marca, Autore, Esecutore**.
1. Si apre una finestra con un campo (es. *Marca:*). Scrivi il valore (anche parziale) e premi **Invio** o **Conferma**.
2. Si apre l'**anteprima di stampa** a tutta pagina, orizzontale, con intestazione *"DISCOTEC - Ricerca per …"*, totale articoli, numero pagina e colonne **Sigla, Esist., Cliente, Autore, Titolo, Esecutore**. I testi lunghi vanno a capo.
3. Dall'anteprima si stampa con l'icona della stampante.

Non implementate: *Fornitori, Venduti distribuzione, Venduti*.

## Fornitori e Servizio

Le voci esistono nel menu ma non fanno ancora nulla:
- **Fornitori**: Stampa.
- **Servizio**: Riorganizzazione mensile, Imposta distribuzione, Azzera venduti distribuzione, Azzera venduti.

### Servizio – Importa da database esterno

In fondo al menu **Servizio** c'è **Importa da database esterno (Access, Excel, CSV, SQLite)...** (tasto **Ctrl+I**): una procedura guidata in 4 passi che legge un archivio esterno (anche un vecchio `.mdb` di Access 2000/2003), abbina le colonne a quelle del gestionale, mostra un'anteprima e importa, con copia di sicurezza automatica e possibilità di fare prima una prova senza salvare.
Anche **Caricamento archivio ASCII** apre questa procedura, già impostata per i file di testo.
Dettagli in [importazione.md](importazione.md).

### Servizio – Copie di sicurezza e Ripristino dati

- Alla prima apertura di ogni giornata il programma salva una copia in `C:\Discotec\Backup` e tiene le ultime 30.
- **Copie di sicurezza** ne fa una subito e propone di salvarla anche altrove (per esempio su una chiavetta USB). È la copia che serve se si rompe il disco.
- **Ripristino dati** rimette i dati di una copia. Prima salva quelli attuali, così si può tornare indietro.

### Servizio – Controlla aggiornamenti

All'avvio il programma controlla se c'è una versione nuova. Rispondendo **Sì** la scarica, fa una copia dei dati, si aggiorna e si riapre. Con **No** lo richiede al prossimo avvio. Senza Internet non succede niente.

## Uscita
Chiude il programma.

## Riepilogo tasti rapidi

| Dove | Tasto | Azione |
|---|---|---|
| Richiesta codice | Invio | Conferma |
| Ricerca globale | Invio / Esc | Cerca / Annulla |
| Ricerca singola, Stampa | Invio | Conferma |
| Elenco articoli | Spazio | Dettaglio |
| Elenco articoli | M | Modifica |
| Scheda articolo | M | Attiva modifica |
| Scheda articolo | Esc | Annulla modifica / chiudi |
| Vendita | Invio sul codice | Carica articolo |
