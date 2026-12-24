# TubeFin

*[English](README.md)*

Un plugin per Jellyfin che divide i video di YouTube in categorie e mette ordine in ciò che lasciano gli altri strumenti.

| Prima | Dopo |
| --- | --- |
| **Maple Science - Why the sky is blue** | **Why the sky is blue** |
| Generi: Education, YouTube | Generi: Scienza |
| Tag: maple science, maplescience, maple sci… | Tag: solo quelli usati da più canali |

- **Categorie con regole modificabili**: canali, playlist, parole chiave e generi di YouTube. L'anteprima mostra il motivo di ogni categoria.
- **Raccolte** per ogni categoria, con copertina, e altre che si aggiornano da sole per data, come gli ultimi 50 video su un argomento.
- **Raccolte a misura di video.** Jellyfin taglia le miniature in locandine verticali; puoi scegliere una griglia larga, una griglia grande o un elenco.
- **Le tue modifiche vincono.** Se cambi un titolo, un genere o un tag in Jellyfin, TubeFin lo conserva.
- **Reversibile.** I metadati originali vengono salvati prima di ogni modifica, e *Ripristina originali* li rimette.
- **Privato.** Non si collega mai a internet: niente account, intelligenza artificiale o statistiche. Vedi [Privacy](#privacy).
- **Su misura.** Ogni regola si cambia dalla pagina delle impostazioni, e l'anteprima segue ogni modifica.

Categorie e raccolte usano i campi standard di Jellyfin, quindi si vedono in ogni app. Solo l'aspetto delle raccolte è limitato al sito web.

> **Versione iniziale (0.x).** Funziona, ma le impostazioni possono ancora cambiare da una versione all'altra. Provata su Windows con Jellyfin 12.4; Linux e Docker non sono ancora stati provati.

## Requisiti

- Jellyfin 12.4 o successivo
- Video già presenti in una libreria Jellyfin, con l'ID YouTube ricavabile da uno di questi:
  - il nome del file, come `Titolo [dQw4w9WgXcQ].mkv`, predefinito in yt-dlp e in molti altri programmi
  - i file `.strm` del [plugin YouTube di FaserF](https://github.com/FaserF/youtube-jellyfin)
  - un ID YouTube impostato da un altro plugin di metadati

TubeFin non scarica video.

## Installazione

**Da repository:** in *Dashboard → Plugin → Repository* aggiungi questo indirizzo, poi installa TubeFin dal catalogo e riavvia Jellyfin.

```
https://github.com/Mats324/jellyfin-plugin-tubefin/releases/latest/download/manifest.json
```

**A mano:** estrai lo zip in una cartella `TubeFin` dentro la cartella `plugins` di Jellyfin, poi riavvia.

## Primo utilizzo

1. Apri *Dashboard → TubeFin* e, in **Generale**, scegli le librerie con i video di YouTube.
2. In **Categorie** premi **Carica categorie iniziali**. Riconoscono gli argomenti comuni; con i tuoi canali migliorano molto.
3. Apri **Anteprima**. Non cambia ancora nulla. Trovi l'elenco dei canali senza categoria e puoi assegnarli da lì.
4. Premi **Salva e organizza**.
5. In **Generale** attiva l'automazione per organizzare i video nuovi dopo ogni scansione.

## Come funzionano le regole

| Regola | Effetto |
| --- | --- |
| Canali, playlist | Assegnano sempre la categoria. Il nome deve essere esatto. |
| Generi di YouTube | Assegnano la categoria, se non c'è una parola esclusa. |
| Parole chiave | Valgono 3 punti nel titolo, 2 nei tag, 1 nella descrizione. Ne servono 3. Tutti e quattro i numeri si possono cambiare. |
| Esclusioni | Parole che annullano parole chiave e generi di quella categoria. |

Maiuscole e accenti non contano. Le parole chiave valgono come parole intere; un `*` finale accetta ogni desinenza: `matematic*` trova *matematica* e *matematici*.

*Esporta per condividere* salva le categorie in un file e lascia fuori canali e playlist, che rivelano cosa guardi.

## Cosa puoi cambiare

- **Per ogni categoria:** le regole, se è in uso, se ha una raccolta, il colore della copertina.
- **Titoli e descrizioni:** frasi da togliere, come *(Official Video)*.
- **Generi e tag:** tenere anche i generi di YouTube, tag da tenere o togliere sempre, quanti e quanto diffusi.
- **Raccolte:** un testo davanti ai nomi, copertine con miniature, solo a colori o assenti, e quante raccolte per data vuoi.
- **Copertine per le altre raccolte:** se vuoi, TubeFin disegna anche quelle mancanti nelle raccolte create da te o da altri plugin, se contengono video di YouTube.
- **Gruppi:** raccolte che ne contengono altre, come cartelle. Jellyfin elenca comunque anche quelle interne nella pagina Collezioni.
- **Aspetto delle raccolte:** originale di Jellyfin, griglia larga, griglia grande con titoli interi, oppure elenco. Vedi [Aspetto](#aspetto).
- **Canali da lasciare stare:** riprendono i dati originali.

Le modifiche valgono dalla prossima esecuzione, senza riavviare Jellyfin. In *Dati e privacy* puoi salvare tutte le impostazioni in un file e ricaricarle.

## Aspetto

Jellyfin non ha un'impostazione per la forma dei video nelle raccolte, quindi TubeFin aggiunge un blocco riconoscibile al CSS personalizzato del server, senza toccare il resto. Di conseguenza:

- vale per ogni raccolta che contiene episodi o video, per tutti gli utenti
- funziona nel sito web di Jellyfin e nelle app basate su di esso, non in quelle con grafica propria, come le app per TV. Moonfin ha una sua impostazione: in *Aspetto → Pagina Dettagli*, gli stili *Palco*, *Premiere* e *Classica* mostrano gli episodi larghi
- una modifica si vede dopo circa un minuto, ricaricando la pagina

Se scegli *Originale di Jellyfin*, ripristini gli originali o disinstalli il plugin, il blocco viene tolto.

## Privacy

- TubeFin non contiene codice che si collega alla rete, e un test lo controlla a ogni versione.
- Solo gli amministratori possono aprire le impostazioni o avviarlo.
- Salva i metadati originali e le tue modifiche in un solo file sul tuo server, `data/tubefin/state.json`. Su Linux e macOS può leggerlo solo l'account di Jellyfin.
- I suoi messaggi di log non contengono titoli, canali o nomi di raccolte, quindi puoi condividerli quando chiedi aiuto.
- Gli altri utenti vedono una raccolta solo se possono aprirne dei video.
- I video tolti da Jellyfin vengono dimenticati dopo 90 giorni, o quanto decidi tu.
- *Ripristina originali e cancella i dati di TubeFin* elimina tutto.

Jellyfin stesso mostra le immagini a chiunque ne conosca l'indirizzo, senza accesso. Vale anche per le copertine delle raccolte: scegli *Solo colore e nome* o *Nessuna* se il tuo server è raggiungibile da internet e per te è un problema.

## Da sapere

- I campi modificati vengono bloccati in Jellyfin, così gli aggiornamenti dei metadati non li annullano. Se disattivi un'opzione, il campo torna originale e si sblocca.
- Se la libreria salva i file `.nfo`, Jellyfin scrive anche lì i nuovi valori.
- Includi nei backup `data/tubefin/state.json`, nella cartella dati di Jellyfin. **Prima di disinstallare premi *Ripristina originali***, se vuoi riavere i vecchi metadati.
- Quando il plugin di FaserF è scollegato riempie Watch Later con risultati generici. TubeFin se ne accorge, li ignora e ti avvisa.

## Licenza

GPL-3.0, come richiede Jellyfin ai plugin che usano le sue librerie.
