const pluginId = '6f0b1c52-3d0e-4d5a-9a57-2f6c1f1e7b94';
const checks = ['IncludeOtherVideos', 'CleanTitles', 'CleanDescriptions', 'SetGenres', 'KeepOriginalGenres', 'ReduceTags', 'CreateCollections', 'CoverOthers', 'AutoRun'];
const points = { TitlePoints: 3, TagPoints: 2, DescriptionPoints: 1, Threshold: 3, DescriptionLength: 500 };
const numbers = ['MinTagChannels', 'MaxTags', 'KeepRemovedDays', ...Object.keys(points)];
const texts = ['CollectionPrefix', 'CoverStyle'];
const lists = ['IgnoredChannels', 'TitleRemovals', 'AlwaysKeepTags', 'NeverKeepTags'];
const orders = ['RecentlyAdded', 'NewestPublished', 'OldestPublished'];
const layouts = { Original: 12, Wide: 12, Large: 6, List: 4 };
const tabs = ['General', 'Categories', 'Details', 'Collections', 'Preview', 'Data'];
const ruleFields = ['Channels', 'Playlists', 'Keywords', 'Genres', 'Exclude'];

const strings = {
    en: {
        tabGeneral: 'General',
        tabCategories: 'Categories',
        tabDetails: 'Video details',
        tabCollections: 'Collections',
        tabPreview: 'Preview',
        tabData: 'Data and privacy',
        setup: 'Getting started',
        setupLibrary: 'Choose the libraries that hold YouTube videos, below.',
        setupCategories: 'In Categories, load the starter set or add your own.',
        setupPreview: 'Open Preview to see what would change. Nothing is written yet.',
        setupRun: 'Press Save and organize.',
        exceptions: 'Which videos',
        scoring: 'How keywords count',
        scoringOpen: 'Points and threshold',
        rulesTitle: 'Rules',
        collectionTitle: 'Collection',
        shareCategories: 'Share categories',
        exportRules: 'Export',
        titles: 'Titles',
        descriptions: 'Descriptions',
        creation: 'Creation',
        creationHelp: 'One for each category that allows it, plus those you add below. Switching this off deletes the collections made by TubeFin, not the videos.',
        appearance: 'Names and covers',
        previewHelp: 'What the settings on this page would do, saved or not. It follows your changes, and nothing is written.',
        backup: 'Backup of the settings',
        backupHelp: 'All the settings of this page in one file. It includes your channels and playlists, so keep it to yourself. Loading a file fills in the page; nothing changes until you save.',
        backupSave: 'Save to a file',
        backupLoad: 'Load from a file',
        restoreHelp: 'Puts back the original titles, descriptions, genres and tags, deletes the collections made by TubeFin and switches automation off. Your categories and settings stay.',
        eraseTitle: 'Remove everything',
        eraseHelp: 'Restores the originals, then also deletes your categories, your settings and all the data saved by TubeFin. Useful before uninstalling.',
        discard: 'Discard changes',
        saveRun: 'Save and organize',
        intro: 'Sorts your YouTube videos into categories, and cleans up titles, descriptions and tags. Your own edits in Jellyfin are always kept.',
        libraries: 'Libraries', librariesHelp: 'Choose only the libraries that hold YouTube videos. Unselecting one leaves its videos as they are.', noLibraries: 'There are no libraries that can hold videos.',
        IncludeOtherVideos: 'Include videos without a recognizable YouTube ID', IgnoredChannels: 'Channels to leave alone, one per line. They get their original data back.',
        categories: 'Categories', categoriesHelp: 'A video can have several categories. Channels, playlists and YouTube genres assign the category directly. Keywords add up points: by default the title alone is enough, tags and description are not.', search: 'Find a category or a rule',
        addCategory: 'Add category', loadPreset: 'Load starter categories', importRules: 'Import', exportShare: 'Export to share', exportHelp: 'Only the categories, as a file. Export to share leaves out your channels and playlists, which tell what you watch.',
        noCategories: 'No categories yet. Load the starter set, or add your own.', newCategory: 'New category', rules: 'rules', name: 'Name', remove: 'Delete', enabled: 'In use', ownCollection: 'Create its collection', customColor: 'Choose the cover color',
        Channels: 'Channels (exact name)', Playlists: 'Playlists (exact name)', Keywords: 'Keywords (whole words; end with * to match any ending)', Genres: 'YouTube genres, such as Gaming or Music', Exclude: 'Ignore the keywords and genres above if the video contains', onePerLine: 'One per line',
        replaceRules: 'This replaces what is on this page. Continue?', badFile: 'This file does not contain TubeFin categories or settings.', imported: 'Loaded. Nothing changes until you save.',
        changesHelp: 'Changed fields are locked in Jellyfin, so that metadata refreshes do not undo them. Switching an option off brings the original values back.',
        CleanTitles: 'Remove the channel name from titles', TitleRemovals: 'Also remove these phrases, one per line, such as (Official Video)', CleanDescriptions: 'Remove view counts from descriptions', SetGenres: 'Use the categories as genres', KeepOriginalGenres: 'Keep the YouTube genres too', ReduceTags: 'Keep only useful tags',
        MinTagChannels: 'Keep a tag if at least this many channels use it', MaxTags: 'Most tags per video', AlwaysKeepTags: 'Tags to keep always, one per line', NeverKeepTags: 'Tags to remove always, one per line',
        collections: 'Collections', CreateCollections: 'Create and update collections', CollectionPrefix: 'Text in front of every collection name, if any',
        CoverStyle: 'Covers', coverCollage: 'Video thumbnails and name', coverColor: 'Color and name only', coverNone: 'None', coverHelp: 'A picture you choose yourself is never replaced.',
        CoverOthers: 'Also draw missing covers for collections TubeFin did not make', coverOthersHelp: 'Only for collections without a cover that hold videos from the chosen libraries, such as those of the YouTube plugin. Their name and content stay as they are. Switching this off takes the drawn covers away.',
        smart: 'Collections by date', smartHelp: 'They refill themselves, for example with the latest 50 videos about one topic.', addSmart: 'Add collection', newSmart: 'New collection', order: 'Fill with', size: 'Number of videos', from: 'From', allVideos: 'All videos',
        groups: 'Groups of collections', groupsHelp: 'Only useful when there are many collections. A group is a collection that holds others, like a folder: for example, Science could hold Math and Physics, to open or play them together. The inner collections also stay in the full list of Jellyfin.', addGroup: 'Add group', newGroup: 'New group', holds: 'Holds', noCollections: 'Add a category or a collection by date first.',
        layout: 'How collections show their videos', layoutHelp: 'Applies when you save, to every collection that holds episodes or videos, for all users of this server. It works in the web client and in the apps based on it, through a block that TubeFin adds to the custom CSS in the server settings. To see it, wait a minute and reload the page.',
        moonfinTitle: 'Do you use Moonfin?', moonfinText: 'This choice has no effect there, because Moonfin draws collections by itself. For wide episodes, open its Settings, Appearance, Details Page and set Details Screen Style to Stage, Premiere or Classic. Repeat it on each device. It also changes the page of movies and series.',
        layoutOriginal: 'Jellyfin\'s own', layoutWide: 'Wide grid', layoutLarge: 'Large grid, full titles', layoutList: 'List',
        RecentlyAdded: 'Latest added to Jellyfin', NewestPublished: 'Newest on YouTube', OldestPublished: 'Oldest on YouTube',
        advancedHelp: 'Every different keyword found adds points. A category is assigned when they reach the total. Zero points ignores that place.',
        TitlePoints: 'Points for a keyword in the title', TagPoints: 'Points for a keyword in the tags', DescriptionPoints: 'Points for a keyword in the description', Threshold: 'Points needed', DescriptionLength: 'Characters of the description to read', defaults: 'Back to the defaults',
        privacy: 'Privacy and data', privacyText: 'TubeFin never connects to the internet and sends nothing to anyone. It saves the original data and your edits in one file on this server, readable by administrators. Its log messages contain no titles or channels. Other users see a collection only if they can open its videos.',
        KeepRemovedDays: 'Days to remember videos removed from Jellyfin (0 = forever)', erase: 'Restore originals and erase TubeFin data', confirmErase: 'Put the originals back, then delete everything TubeFin saved, including your categories and settings? This cannot be undone. Export the categories first if you want to keep them.',
        automatic: 'Automation', AutoRun: 'Organize new videos after every library scan', autoRunHelp: 'You can also schedule it in Dashboard, Scheduled Tasks.',
        save: 'Save', run: 'Organize now', restore: 'Restore originals',
        saved: 'Settings saved. They apply from the next run.', unsaved: '● Unsaved changes', working: 'Working…', chooseLibrary: 'Choose at least one library first.', busy: 'TubeFin or a library scan is already running. Wait for it to finish.', failed: 'Something went wrong. Details are in the Jellyfin log.', duplicate: 'This name is used twice: ', unnamed: 'Every category and collection needs a name.',
        confirmRestore: 'Put back the original titles, descriptions, genres and tags, delete the collections made by TubeFin, bring back Jellyfin\'s own layout and switch automatic mode off? Your own edits are kept.',
        videos: 'Videos', toChange: 'Items to change', edited: 'Edited by you', without: 'Without category', waiting: 'videos not read by Jellyfin yet: they are skipped until the next run.',
        feeds: 'The YouTube plugin seems signed out: Watch Later holds generic results, so it is ignored. Sign in again in the YouTube plugin.',
        nothing: 'Everything is already up to date.', examples: 'Examples', before: 'Before', after: 'After', why: 'Why', genres: 'Genres', tags: 'Tags', none: 'none', title: 'Title',
        unassigned: 'Channels with videos without a category', unassignedHelp: 'Assign a channel to a category and the preview updates.', channel: 'Channel', assign: 'Assign to…', unknown: '(unknown channel)',
        organize: 'Last run: organized', restoreDone: 'Last run: originals restored', eraseDone: 'TubeFin data erased', itemsChanged: 'items changed', errors: 'errors'
    },
    it: {
        tabGeneral: 'Generale',
        tabCategories: 'Categorie',
        tabDetails: 'Dettagli dei video',
        tabCollections: 'Raccolte',
        tabPreview: 'Anteprima',
        tabData: 'Dati e privacy',
        setup: 'Per iniziare',
        setupLibrary: 'Scegli qui sotto le librerie che contengono video di YouTube.',
        setupCategories: 'In Categorie carica quelle iniziali o aggiungi le tue.',
        setupPreview: 'Apri Anteprima per vedere cosa cambierebbe. Non viene ancora scritto nulla.',
        setupRun: 'Premi Salva e organizza.',
        exceptions: 'Quali video',
        scoring: 'Quanto contano le parole chiave',
        scoringOpen: 'Punti e soglia',
        rulesTitle: 'Regole',
        collectionTitle: 'Raccolta',
        shareCategories: 'Condividi le categorie',
        exportRules: 'Esporta',
        titles: 'Titoli',
        descriptions: 'Descrizioni',
        creation: 'Creazione',
        creationHelp: 'Una per ogni categoria che la prevede, più quelle che aggiungi qui sotto. Se la disattivi, le raccolte create da TubeFin vengono eliminate, i video no.',
        appearance: 'Nomi e copertine',
        previewHelp: 'Cosa farebbero le impostazioni di questa pagina, salvate o no. Segue le tue modifiche e non scrive nulla.',
        backup: 'Copia delle impostazioni',
        backupHelp: 'Tutte le impostazioni di questa pagina in un file. Comprende canali e playlist, quindi tienilo per te. Caricare un file compila la pagina: non cambia nulla finché non salvi.',
        backupSave: 'Salva in un file',
        backupLoad: 'Carica da un file',
        restoreHelp: 'Rimette titoli, descrizioni, generi e tag originali, elimina le raccolte create da TubeFin e spegne l\'automazione. Categorie e impostazioni restano.',
        eraseTitle: 'Rimuovi tutto',
        eraseHelp: 'Ripristina gli originali, poi cancella anche categorie, impostazioni e tutti i dati salvati da TubeFin. Utile prima di disinstallare.',
        discard: 'Annulla modifiche',
        saveRun: 'Salva e organizza',
        intro: 'Divide i video di YouTube in categorie e ripulisce titoli, descrizioni e tag. Le modifiche che fai tu in Jellyfin restano sempre.',
        libraries: 'Librerie', librariesHelp: 'Scegli solo le librerie che contengono video di YouTube. Se ne togli una, i suoi video restano come sono.', noLibraries: 'Non ci sono librerie che possono contenere video.',
        IncludeOtherVideos: 'Includi i video senza un ID YouTube riconoscibile', IgnoredChannels: 'Canali da lasciare stare, uno per riga. Riprendono i dati originali.',
        categories: 'Categorie', categoriesHelp: 'Un video può avere più categorie. Canali, playlist e generi di YouTube assegnano direttamente la categoria. Le parole chiave sommano punti: di norma basta il titolo, mentre tag o descrizione da soli no.', search: 'Trova una categoria o una regola',
        addCategory: 'Aggiungi categoria', loadPreset: 'Carica categorie iniziali', importRules: 'Importa', exportShare: 'Esporta per condividere', exportHelp: 'Solo le categorie, in un file. Esporta per condividere lascia fuori canali e playlist, che rivelano cosa guardi.',
        noCategories: 'Ancora nessuna categoria. Carica quelle iniziali o aggiungi le tue.', newCategory: 'Nuova categoria', rules: 'regole', name: 'Nome', remove: 'Elimina', enabled: 'In uso', ownCollection: 'Crea la sua raccolta', customColor: 'Scegli il colore della copertina',
        Channels: 'Canali (nome esatto)', Playlists: 'Playlist (nome esatto)', Keywords: 'Parole chiave (parole intere; * finale per ogni desinenza)', Genres: 'Generi di YouTube, come Gaming o Music', Exclude: 'Ignora parole chiave e generi se il video contiene', onePerLine: 'Uno per riga',
        replaceRules: 'Quello che c\'è in questa pagina verrà sostituito. Continuare?', badFile: 'Questo file non contiene categorie o impostazioni di TubeFin.', imported: 'Caricamento riuscito. Non cambia nulla finché non salvi.',
        changesHelp: 'I campi modificati vengono bloccati in Jellyfin, così gli aggiornamenti dei metadati non li annullano. Se disattivi un\'opzione, tornano i valori originali.',
        CleanTitles: 'Togli il nome del canale dai titoli', TitleRemovals: 'Togli anche queste frasi, una per riga, come (Official Video)', CleanDescriptions: 'Togli le visualizzazioni dalle descrizioni', SetGenres: 'Usa le categorie come generi', KeepOriginalGenres: 'Tieni anche i generi di YouTube', ReduceTags: 'Tieni solo i tag utili',
        MinTagChannels: 'Tieni un tag se lo usano almeno questi canali', MaxTags: 'Numero massimo di tag per video', AlwaysKeepTags: 'Tag da tenere sempre, uno per riga', NeverKeepTags: 'Tag da togliere sempre, uno per riga',
        collections: 'Raccolte', CreateCollections: 'Crea e aggiorna le raccolte', CollectionPrefix: 'Testo davanti al nome di ogni raccolta, se serve',
        CoverStyle: 'Copertine', coverCollage: 'Miniature dei video e nome', coverColor: 'Solo colore e nome', coverNone: 'Nessuna', coverHelp: 'Un\'immagine scelta da te non viene mai sostituita.',
        CoverOthers: 'Disegna le copertine mancanti anche per le raccolte non create da TubeFin', coverOthersHelp: 'Solo per le raccolte senza copertina che contengono video delle librerie scelte, come quelle del plugin YouTube. Nome e contenuto restano come sono. Se la disattivi, le copertine disegnate vengono tolte.',
        smart: 'Raccolte per data', smartHelp: 'Si aggiornano da sole, per esempio con gli ultimi 50 video su un argomento.', addSmart: 'Aggiungi raccolta', newSmart: 'Nuova raccolta', order: 'Riempi con', size: 'Numero di video', from: 'Scegli da', allVideos: 'Tutti i video',
        groups: 'Gruppi di raccolte', groupsHelp: 'Utili solo se le raccolte sono tante. Un gruppo è una raccolta che ne contiene altre, come una cartella: per esempio Scienza può contenere Matematica e Fisica, da aprire o riprodurre insieme. Le raccolte interne restano anche nell\'elenco completo di Jellyfin.', addGroup: 'Aggiungi gruppo', newGroup: 'Nuovo gruppo', holds: 'Contiene', noCollections: 'Aggiungi prima una categoria o una raccolta per data.',
        layout: 'Come le raccolte mostrano i video', layoutHelp: 'Vale appena salvi, in ogni raccolta che contiene episodi o video, per tutti gli utenti del server. Funziona nel sito web di Jellyfin e nelle app basate su di esso, con un blocco che TubeFin aggiunge al CSS personalizzato nelle impostazioni del server. Per vederlo aspetta un minuto e ricarica la pagina.',
        moonfinTitle: 'Usi Moonfin?', moonfinText: 'Lì questa scelta non ha effetto, perché Moonfin disegna le raccolte per conto suo. Per avere gli episodi larghi apri le sue Impostazioni, poi Aspetto, Pagina Dettagli, e in Stile schermata dettagli scegli Palco, Premiere o Classica. Ripetilo su ogni dispositivo. Cambia anche la pagina di film e serie.',
        layoutOriginal: 'Originale di Jellyfin', layoutWide: 'Griglia larga', layoutLarge: 'Griglia grande, titoli interi', layoutList: 'Elenco',
        RecentlyAdded: 'Ultimi aggiunti a Jellyfin', NewestPublished: 'Più recenti su YouTube', OldestPublished: 'Più vecchi su YouTube',
        advancedHelp: 'Ogni parola chiave diversa aggiunge punti. La categoria viene assegnata quando raggiungono il totale. Con zero punti quel posto viene ignorato.',
        TitlePoints: 'Punti per una parola chiave nel titolo', TagPoints: 'Punti per una parola chiave nei tag', DescriptionPoints: 'Punti per una parola chiave nella descrizione', Threshold: 'Punti necessari', DescriptionLength: 'Caratteri della descrizione da leggere', defaults: 'Torna ai valori iniziali',
        privacy: 'Privacy e dati', privacyText: 'TubeFin non si collega mai a internet e non invia nulla a nessuno. Salva i dati originali e le tue modifiche in un solo file su questo server, leggibile dagli amministratori. I suoi messaggi di log non contengono titoli o canali. Gli altri utenti vedono una raccolta solo se possono aprirne i video.',
        KeepRemovedDays: 'Giorni per cui ricordare i video tolti da Jellyfin (0 = per sempre)', erase: 'Ripristina originali e cancella i dati di TubeFin', confirmErase: 'Rimettere gli originali e poi cancellare tutto ciò che TubeFin ha salvato, comprese categorie e impostazioni? Non si può annullare. Se vuoi conservare le categorie, esportale prima.',
        automatic: 'Automazione', AutoRun: 'Organizza i video nuovi dopo ogni scansione della libreria', autoRunHelp: 'Puoi anche programmarla in Dashboard, Attività pianificate.',
        save: 'Salva', run: 'Organizza ora', restore: 'Ripristina originali',
        saved: 'Impostazioni salvate. Valgono dalla prossima esecuzione.', unsaved: '● Modifiche non salvate', working: 'Al lavoro…', chooseLibrary: 'Scegli prima almeno una libreria.', busy: 'TubeFin o una scansione della libreria è già in corso. Aspetta che finisca.', failed: 'Qualcosa non ha funzionato. I dettagli sono nel log di Jellyfin.', duplicate: 'Questo nome è usato due volte: ', unnamed: 'Ogni categoria e raccolta deve avere un nome.',
        confirmRestore: 'Rimettere titoli, descrizioni, generi e tag originali, eliminare le raccolte create da TubeFin, rimettere l\'aspetto originale e disattivare la modalità automatica? Le tue modifiche restano.',
        videos: 'Video', toChange: 'Elementi da modificare', edited: 'Modificati da te', without: 'Senza categoria', waiting: 'video non ancora letti da Jellyfin: vengono saltati fino alla prossima esecuzione.',
        feeds: 'Il plugin YouTube sembra scollegato: Watch Later contiene risultati generici, quindi viene ignorata. Accedi di nuovo dal plugin YouTube.',
        nothing: 'È già tutto aggiornato.', examples: 'Esempi', before: 'Prima', after: 'Dopo', why: 'Perché', genres: 'Generi', tags: 'Tag', none: 'nessuno', title: 'Titolo',
        unassigned: 'Canali con video senza categoria', unassignedHelp: 'Assegna un canale a una categoria e l\'anteprima si aggiorna.', channel: 'Canale', assign: 'Assegna a…', unknown: '(canale sconosciuto)',
        organize: 'Ultima esecuzione: video organizzati', restoreDone: 'Ultima esecuzione: originali ripristinati', eraseDone: 'Dati di TubeFin cancellati', itemsChanged: 'elementi modificati', errors: 'errori'
    }
};

const language = (document.documentElement.lang || navigator.language || 'en').toLowerCase().startsWith('it') ? 'it' : 'en';
const t = key => strings[language][key];

/** Builds an element. Text is never parsed as HTML: titles come from YouTube. */
function el(tag, properties = {}, ...children) {
    const { is, ...rest } = properties;
    // Jellyfin's polyfill takes the name as a plain string. Its text fields need a parent when created,
    // so those are plain elements with Jellyfin's classes instead.
    const node = is ? document.createElement(tag, is) : document.createElement(tag);
    if (is) {
        node.setAttribute('is', is);
    }

    Object.assign(node, rest);
    node.append(...children);
    return node;
}

const request = (type, path, body) => ApiClient.ajax({
    type,
    url: ApiClient.getUrl('TubeFin/' + path),
    ...(body ? { data: JSON.stringify(body), contentType: 'application/json' } : {}),
    ...(type === 'GET' || path === 'Preview' ? { dataType: 'json' } : {})
});

export default function (view) {
    const $ = id => view.querySelector('#' + id);
    let config = {};
    let timer;
    let previewTimer;
    let previewNumber = 0;
    let live = false;
    let savedForm = '';
    let erasing = false;
    let tab = tabs[0];

    view.querySelectorAll('[data-t]').forEach(node => { node.textContent = t(node.dataset.t); });

    function status(message, isError) {
        $('tfStatus').textContent = message;
        $('tfStatus').style.color = isError ? '#e5484d' : '';
    }

    function fail(error) {
        status(error?.status === 409 ? t('busy') : t('failed'), true);
        console.error('TubeFin', error);
    }

    /** Shows one tab. Opening the preview computes it, and keeps it up to date from then on. */
    function open(name) {
        tab = name;
        tabs.forEach(n => {
            const chosen = n === name;
            $('tfPanel' + n).hidden = !chosen;
            $('tfTab' + n).setAttribute('aria-selected', String(chosen));
            $('tfTab' + n).tabIndex = chosen ? 0 : -1;
        });
        // On a phone the tabs scroll sideways.
        $('tfTab' + name).scrollIntoView({ block: 'nearest', inline: 'nearest' });
        if (name === 'Preview') {
            openPreview();
        }
    }

    /** Opens the tab and the card that hold a field with a mistake. */
    function reveal(field) {
        open(tabs.find(n => $('tfPanel' + n).contains(field)));
        for (let card = field.closest('details'); card; card = card.parentElement.closest('details')) {
            card.open = true;
        }

        field.focus();
    }

    function lines(text) {
        return [...new Set(text.split('\n').map(l => l.trim()).filter(Boolean))];
    }

    const check = (label, checked) => {
        const input = el('input', { is: 'emby-checkbox', type: 'checkbox', checked });
        return { input, row: el('label', { className: 'emby-checkbox-label' }, input, el('span', { textContent: label })) };
    };

    const field = (label, node) => el('div', { className: 'inputContainer' }, el('label', {}, label, node));

    function removeButton(card, after) {
        const button = el('button', { is: 'emby-button', type: 'button', className: 'raised button-delete emby-button' }, el('span', { textContent: t('remove') }));
        button.addEventListener('click', () => {
            card.remove();
            after?.();
            changed();
        });
        return el('div', { className: 'tf-row' }, button);
    }

    function drawSmart(smart, open) {
        const card = el('details', { className: 'tf-card', open: Boolean(open) });
        const summary = el('summary');
        const name = el('input', { className: 'emby-input', type: 'text', value: smart.Name || '' });
        const order = el('select', { className: 'emby-select-withcolor emby-select' }, ...orders.map(o => el('option', { value: o, textContent: t(o) })));
        const size = el('input', { className: 'emby-input', type: 'number', min: 1, max: 1000, required: true, value: smart.Size || 50 });
        const from = el('select', { className: 'emby-select-withcolor emby-select' });
        order.value = smart.Order || orders[0];
        const fillFrom = () => {
            const wanted = from.options.length ? from.value : smart.Category || '';
            const names = cards().map(c => c.read().Name).filter(Boolean);
            // Keeps a category that was renamed or deleted visible, instead of silently switching to all videos.
            const all = [...new Set([...names, wanted].filter(Boolean))];
            from.replaceChildren(el('option', { value: '', textContent: t('allVideos') }), ...all.map(n => el('option', { value: n, textContent: n })));
            from.value = wanted;
        };
        const describe = () => summary.replaceChildren(el('strong', { textContent: name.value.trim() || t('newSmart') }), ` · ${size.value} · ${t(order.value)}`);
        from.addEventListener('focus', fillFrom);
        card.addEventListener('input', describe);
        card.append(summary, field(t('name'), name), field(t('order'), order), field(t('from'), from), field(t('size'), size), removeButton(card));
        card.rename = (before, after) => {
            if (from.value === before) {
                from.append(el('option', { value: after, textContent: after }));
                from.value = after;
                fillFrom();
            }
        };
        card.read = () => ({ Name: name.value.trim(), Order: order.value, Size: Number(size.value), Category: from.value });
        followName(name);
        fillFrom();
        describe();
        return card;
    }

    const smartCards = () => [...$('tfSmart').querySelectorAll('details')];

    function drawGroup(group, open) {
        const card = el('details', { className: 'tf-card', open: Boolean(open) });
        const summary = el('summary');
        const name = el('input', { className: 'emby-input', type: 'text', value: group.Name || '' });
        const { colored, color, colorValue } = colorChoice(group.Color);
        const choices = el('fieldset');
        let chosen = [...group.Collections || []];
        const fill = () => {
            const names = [...cards().map(c => c.read()).filter(c => c.CreateCollection).map(c => c.Name), ...smartCards().map(c => c.read().Name)];
            // Keeps a chosen collection that is missing now visible, so that it can be removed.
            const all = [...new Set([...names, ...chosen].filter(Boolean))];
            choices.replaceChildren(el('legend', { textContent: t('holds') }), ...(all.length ? all.sort((a, b) => a.localeCompare(b)).map(n => {
                const { input, row } = check(n, chosen.includes(n));
                input.addEventListener('change', () => { chosen = input.checked ? [...chosen, n] : chosen.filter(c => c !== n); });
                return row;
            }) : [t('noCollections')]));
        };
        const describe = () => {
            color.hidden = !colored.input.checked;
            summary.replaceChildren(el('strong', { textContent: name.value.trim() || t('newGroup') }), ` · ${chosen.join(', ') || t('none')}`);
        };
        card.append(summary, field(t('name'), name), choices, colored.row, color, removeButton(card));
        card.addEventListener('toggle', () => card.open && fill());
        card.addEventListener('input', describe);
        card.addEventListener('change', describe);
        card.rename = (before, after) => {
            chosen = [...new Set(chosen.map(c => c === before ? after : c))];
            fill();
            describe();
        };
        card.read = () => ({ Name: name.value.trim(), Color: colorValue(), Collections: chosen });
        fill();
        describe();
        return card;
    }

    const groupCards = () => [...$('tfGroups').querySelectorAll('details')];

    /** Collections by date and groups refer to others by name, so they follow a new name. */
    function followName(input) {
        let before = input.value.trim();
        input.addEventListener('change', () => {
            const after = input.value.trim();
            if (before && after) {
                [...smartCards(), ...groupCards()].forEach(c => c.rename(before, after));
            }

            before = after || before;
        });
    }

    function colorChoice(value) {
        const colored = check(t('customColor'), Boolean(value));
        const color = el('input', { type: 'color', value: /^#[0-9a-f]{6}$/i.test(value || '') ? value : '#335577', ariaLabel: t('customColor') });
        return { colored, color, colorValue: () => colored.input.checked ? color.value : '' };
    }

    function drawLayouts(chosen) {
        $('tfLayouts').replaceChildren(...Object.entries(layouts).map(([layout, count]) => el('label', {},
            el('div', { className: 'tf-mock tf-' + layout, ariaHidden: 'true' }, ...Array.from({ length: count }, () => el('span', {}, el('i'), el('u')))),
            el('input', { type: 'radio', name: 'tfLayout', value: layout, checked: layout === chosen }), ' ' + t('layout' + layout))));
    }

    function drawCategory(category, open) {
        const card = el('details', { className: 'tf-card', open: Boolean(open) });
        const summary = el('summary');
        const name = el('input', { className: 'emby-input', type: 'text', value: category.Name || '' });
        const areas = {};
        const enabled = check(t('enabled'), category.Enabled !== false);
        const collection = check(t('ownCollection'), category.CreateCollection !== false);
        const { colored, color, colorValue } = colorChoice(category.Color);
        const describe = () => {
            card.classList.toggle('tf-off', !enabled.input.checked);
            color.hidden = !colored.input.checked;
            const count = ruleFields.reduce((n, f) => n + lines(areas[f].value).length, 0);
            summary.replaceChildren(el('strong', { textContent: name.value.trim() || t('newCategory') }), ` · ${count} ${t('rules')}`);
        };
        for (const rule of ruleFields) {
            areas[rule] = el('textarea', { className: 'emby-textarea', rows: 3, placeholder: t('onePerLine'), value: (category[rule] || []).join('\n') });
        }

        card.append(summary, field(t('name'), name), enabled.row,
            el('fieldset', {}, el('legend', { textContent: t('rulesTitle') }), ...ruleFields.map(rule => field(t(rule), areas[rule]))),
            el('fieldset', {}, el('legend', { textContent: t('collectionTitle') }), collection.row, colored.row, color),
            removeButton(card, drawEmptyNote));
        card.addEventListener('change', describe);
        card.addEventListener('input', describe);
        card.read = () => ({ Name: name.value.trim(), Enabled: enabled.input.checked, CreateCollection: collection.input.checked, Color: colorValue(), ...Object.fromEntries(ruleFields.map(f => [f, lines(areas[f].value)])) });
        card.addChannel = channel => {
            areas.Channels.value = [...lines(areas.Channels.value), channel].join('\n');
            describe();
        };
        followName(name);
        describe();
        return card;
    }

    const cards = () => [...$('tfCategories').querySelectorAll('details')];

    function drawEmptyNote() {
        $('tfCategories').querySelector('p')?.remove();
        $('tfSearchBox').hidden = cards().length < 6;
        if (!cards().length) {
            $('tfCategories').append(el('p', { textContent: t('noCategories') }));
        }
    }

    function drawCategories(categories) {
        $('tfCategories').replaceChildren(...categories.map(c => drawCategory(c)));
        drawEmptyNote();
    }

    function toggleDependents() {
        view.querySelectorAll('[data-needs]').forEach(node => { node.hidden = !$(node.dataset.needs).checked; });
    }

    /** Puts settings into the form. */
    function fill(values) {
        $('tfLibraries').querySelectorAll('input').forEach(i => { i.checked = (values.Libraries || []).includes(i.value); });
        checks.forEach(id => { $(id).checked = values[id]; });
        [...numbers, ...texts].forEach(id => { $(id).value = values[id] ?? ''; });
        $('CoverStyle').value ||= 'Collage';
        lists.forEach(id => { $(id).value = (values[id] || []).join('\n'); });
        drawCategories(values.Categories || []);
        $('tfSmart').replaceChildren(...(values.SmartCollections || []).map(s => drawSmart(s)));
        $('tfGroups').replaceChildren(...(values.CollectionGroups || []).map(g => drawGroup(g)));
        drawLayouts(layouts[values.CollectionLayout] ? values.CollectionLayout : 'Original');
    }

    async function load() {
        try {
            const [saved, folders] = await Promise.all([ApiClient.getPluginConfiguration(pluginId), ApiClient.getVirtualFolders()]);
            config = saved;
            const kinds = ['tvshows', 'movies', 'musicvideos', 'homevideos', 'mixed', undefined, null, ''];
            const boxes = folders.filter(f => kinds.includes(f.CollectionType)).map(f => el('label', { className: 'emby-checkbox-label' },
                el('input', { is: 'emby-checkbox', type: 'checkbox', value: f.ItemId }),
                el('span', { textContent: f.Name })));
            $('tfLibraries').replaceChildren(...(boxes.length ? boxes : [t('noLibraries')]));
            fill(config);
            savedForm = JSON.stringify(collect());
            $('tfSetup').hidden = Boolean(config.Libraries?.length && config.Categories?.length);
            stopPreview();
            changed();
            open(tabs[0]);
            await poll();
        } catch (error) {
            fail(error);
        }
    }

    const chosenLayout = () => $('tfLayouts').querySelector(':checked')?.value || 'Original';

    function collect() {
        return {
            ...config,
            Libraries: [...$('tfLibraries').querySelectorAll('input:checked')].map(i => i.value),
            Categories: cards().map(c => c.read()),
            SmartCollections: smartCards().map(c => c.read()),
            CollectionGroups: groupCards().map(c => c.read()),
            CollectionLayout: chosenLayout(),
            ...Object.fromEntries(checks.map(id => [id, $(id).checked])),
            ...Object.fromEntries(numbers.map(id => [id, Number($(id).value)])),
            ...Object.fromEntries(texts.map(id => [id, $(id).value.trim()])),
            ...Object.fromEntries(lists.map(id => [id, lines($(id).value)]))
        };
    }

    /** Reads the form, or explains what is wrong and returns null. */
    function read(quiet) {
        // A hidden field cannot show its message, so it is revealed first.
        const invalid = $('tfForm').querySelector('input:invalid');
        if (invalid) {
            if (!quiet) {
                reveal(invalid);
                invalid.reportValidity();
            }

            return null;
        }

        const next = collect();
        const all = [...cards(), ...smartCards(), ...groupCards()];
        const names = all.map(c => c.read().Name);
        const lower = names.map(n => n.toLowerCase());
        const wrong = lower.findIndex((n, i) => !n || lower.indexOf(n) !== i);
        if (wrong >= 0) {
            if (!quiet) {
                reveal(all[wrong].querySelector('input[type=text]'));
                status(names[wrong] ? t('duplicate') + names[wrong] : t('unnamed'), true);
            }

            return null;
        }

        return next;
    }

    async function preview(quiet) {
        const next = read(quiet);
        if (!next || !next.Libraries.length) {
            return;
        }

        const number = ++previewNumber;
        const plan = await request('POST', 'Preview', next);
        // Only the answer to the latest change counts.
        if (number === previewNumber) {
            drawPreview(plan);
            $('tfSetup').querySelectorAll('li')[2].classList.add('tf-done');
            $('tfTabPreview').textContent = `${t('tabPreview')} (${plan.Changes})`;
        }
    }

    async function openPreview() {
        if (!hasLibrary()) {
            $('tfResult').replaceChildren(el('p', { textContent: t('chooseLibrary') }));
            return;
        }

        try {
            live = true;
            if (!$('tfResult').childElementCount) {
                $('tfResult').replaceChildren(el('p', { textContent: t('working') }));
            }

            await preview();
        } catch (error) {
            fail(error);
        }
    }

    function stopPreview() {
        live = false;
        previewNumber++;
        clearTimeout(previewTimer);
        $('tfResult').replaceChildren();
        $('tfTabPreview').textContent = t('tabPreview');
    }

    /** Runs after every change in the form. */
    function changed() {
        toggleDependents();
        $('tfMoonfin').hidden = chosenLayout() === 'Original';
        const dirty = JSON.stringify(collect()) !== savedForm;
        $('tfDirty').hidden = !dirty;
        $('tfDiscard').hidden = !dirty;
        $('tfRun').firstElementChild.textContent = t(dirty ? 'saveRun' : 'run');
        const [library, categories] = $('tfSetup').querySelectorAll('li');
        library.classList.toggle('tf-done', Boolean($('tfLibraries').querySelector('input:checked')));
        categories.classList.toggle('tf-done', cards().length > 0);
        clearTimeout(previewTimer);
        if (live) {
            previewTimer = setTimeout(() => preview(true).catch(fail), 700);
        }
    }

    async function save() {
        const next = read();
        if (!next) {
            return false;
        }

        clearTimeout(previewTimer);
        await ApiClient.updatePluginConfiguration(pluginId, next);
        config = next;
        savedForm = JSON.stringify(collect());
        changed();
        status(t('saved'));
        return true;
    }

    function setBusy(busy) {
        ['tfSave', 'tfRun', 'tfRestore', 'tfErase'].forEach(id => { $(id).disabled = busy; });
    }

    /** Follows a running operation, and shows how the last one ended. */
    async function poll() {
        clearTimeout(timer);
        const state = await request('GET', 'Status');
        setBusy(state.Running);
        $('tfProgress').hidden = !state.Running;
        $('tfProgress').value = state.Progress;
        if (state.Running) {
            status(t('working'));
            timer = setTimeout(() => poll().catch(fail), 1500);
        } else if (erasing) {
            // The settings are gone too: show the empty form.
            erasing = false;
            await load();
        } else if (state.LastResult) {
            const last = state.LastResult;
            const summary = `${t({ restore: 'restoreDone', erase: 'eraseDone' }[last.Action] || 'organize')}, ${new Date(last.Finished).toLocaleString()}. ${last.Changed} ${t('itemsChanged')}, ${last.Errors.length} ${t('errors')}.`;
            status([summary, ...last.Errors.slice(0, 5)].join(' '), last.Errors.length > 0);
            if (tab === 'Preview') {
                openPreview();
            }
        }
    }

    const cells = (tag, ...contents) => el('tr', {}, ...contents.map(c => el(tag, {}, ...[c].flat())));
    const block = (label, value) => el('div', {}, el('small', { textContent: label + ': ' }), value);
    const values = v => [block(t('title'), v.Name), block(t('genres'), v.Genres.join(', ') || t('none')), block(t('tags'), v.Tags.slice(0, 12).join(', ') + (v.Tags.length > 12 ? '…' : '') || t('none'))];

    function drawPreview(plan) {
        const missing = plan.Uncategorized.reduce((n, u) => n + u.Count, 0);
        const stats = [[t('videos'), plan.Videos], [t('toChange'), plan.Changes], [t('without'), missing], [t('edited'), plan.Edited]];
        const parts = [el('div', { className: 'tf-stats' }, ...stats.map(([label, n]) => el('div', {}, el('b', { textContent: n }), label)))];
        if (plan.FeedsIgnored) {
            parts.push(el('p', { textContent: '⚠ ' + t('feeds') }));
        }

        if (plan.Waiting) {
            parts.push(el('p', { textContent: `${plan.Waiting} ${t('waiting')}` }));
        }

        // An empty category gets no collection.
        const collections = plan.Collections.filter(c => c.Count);
        if (collections.length) {
            parts.push(el('h3', { textContent: t('collections') }), el('p', { textContent: collections.map(c => `${c.Name} (${c.Parts.length ? c.Parts.join(', ') : c.Count})`).join(' · ') }));
        }

        if (plan.Uncategorized.length && cards().length) {
            parts.push(el('h3', { textContent: t('unassigned') }), el('p', { className: 'fieldDescription', textContent: t('unassignedHelp') }));
            const rows = plan.Uncategorized.map(u => {
                if (!u.Channel) {
                    return cells('td', t('unknown'), String(u.Count), '');
                }

                const choice = el('select', { className: 'emby-select-withcolor emby-select', ariaLabel: `${t('assign')} ${u.Channel}` }, el('option', { value: '', textContent: t('assign') }),
                    ...cards().map((c, i) => el('option', { value: i, textContent: c.read().Name })));
                const targets = cards();
                choice.addEventListener('change', () => {
                    targets[Number(choice.value)].addChannel(u.Channel);
                    choice.disabled = true;
                    changed();
                });
                return cells('td', u.Channel, String(u.Count), choice);
            });
            parts.push(el('table', {}, el('thead', {}, cells('th', t('channel'), t('videos'), '')), el('tbody', {}, ...rows)));
        }

        parts.push(el('h3', { textContent: t('examples') }));
        parts.push(plan.Samples.length
            ? el('table', {}, el('thead', {}, cells('th', t('before'), t('after'), t('why'))),
                el('tbody', {}, ...plan.Samples.map(s => cells('td', values(s.Before), values(s.After), s.Reasons.join(', ')))))
            : el('p', { textContent: t('nothing') }));
        $('tfResult').replaceChildren(...parts);
    }

    async function start(path) {
        stopPreview();
        await request('POST', path);
        // The operation starts in the background: give it a moment before asking.
        status(t('working'));
        setBusy(true);
        timer = setTimeout(() => poll().catch(fail), 700);
    }

    const hasLibrary = () => Boolean($('tfLibraries').querySelector('input:checked'));

    tabs.forEach((name, i) => {
        $('tfTab' + name).addEventListener('click', () => open(name));
        $('tfTab' + name).addEventListener('keydown', event => {
            const target = { ArrowRight: i + 1, ArrowLeft: i - 1, Home: 0, End: -1 }[event.key];
            if (target !== undefined) {
                event.preventDefault();
                // Only moves the focus: opening the preview is work for the server.
                $('tfTab' + tabs.at(target % tabs.length)).focus();
            }
        });
    });

    $('tfForm').addEventListener('submit', event => {
        event.preventDefault();
        save().catch(fail);
    });
    $('tfForm').addEventListener('input', event => event.target.id !== 'tfSearch' && changed());
    $('tfForm').addEventListener('change', event => !['tfSearch', 'tfFile'].includes(event.target.id) && changed());
    $('tfSearch').addEventListener('input', () => {
        const text = $('tfSearch').value.trim().toLowerCase();
        cards().forEach(card => {
            const rules = card.read();
            card.hidden = !!text && ![rules.Name, ...ruleFields.flatMap(f => rules[f])].some(v => v.toLowerCase().includes(text));
        });
    });
    $('tfAddSmart').addEventListener('click', () => {
        const card = drawSmart({}, true);
        $('tfSmart').append(card);
        card.querySelector('input').focus();
        changed();
    });
    $('tfAddGroup').addEventListener('click', () => {
        const card = drawGroup({}, true);
        $('tfGroups').append(card);
        card.querySelector('input').focus();
        changed();
    });
    $('tfDefaults').addEventListener('click', () => {
        Object.entries(points).forEach(([id, value]) => { $(id).value = value; });
        changed();
    });
    $('tfAdd').addEventListener('click', () => {
        const card = drawCategory({}, true);
        $('tfCategories').append(card);
        drawEmptyNote();
        card.querySelector('input[type=text]').focus();
        changed();
    });
    $('tfPreset').addEventListener('click', async () => {
        try {
            if (!cards().length || confirm(t('replaceRules'))) {
                drawCategories(await request('GET', 'Presets/' + language));
                changed();
                status(t('imported'));
            }
        } catch (error) {
            fail(error);
        }
    });
    function download(categories, name) {
        const url = URL.createObjectURL(new Blob([JSON.stringify(categories, null, 2)], { type: 'application/json' }));
        el('a', { href: url, download: name }).click();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }

    $('tfExport').addEventListener('click', () => download(cards().map(c => c.read()), 'tubefin-categories.json'));
    $('tfShare').addEventListener('click', () => download(cards().map(c => ({ ...c.read(), Channels: [], Playlists: [] })), 'tubefin-shared-categories.json'));
    $('tfBackup').addEventListener('click', () => download(collect(), 'tubefin-settings.json'));
    ['tfImport', 'tfLoadBackup'].forEach(id => $(id).addEventListener('click', () => $('tfFile').click()));

    const areStrings = v => v === undefined || (Array.isArray(v) && v.every(x => typeof x === 'string'));
    const areNamed = (list, ...fields) => Array.isArray(list) && list.every(c => typeof c?.Name === 'string' && fields.every(f => areStrings(c[f])));
    const kind = v => Array.isArray(v) ? 'list' : typeof v;

    /** Reads a file with categories only, or with all the settings. */
    $('tfFile').addEventListener('change', async () => {
        const [file] = $('tfFile').files;
        $('tfFile').value = '';
        try {
            const data = JSON.parse(await file.text());
            const all = !Array.isArray(data);
            // Takes only known settings of the right type. The others stay as they are on the page.
            const found = all ? Object.fromEntries(Object.entries(data).filter(([key, value]) => key in config && kind(value) === kind(config[key]))) : { Categories: data };
            const valid = areNamed(found.Categories, ...ruleFields) && (all || data.length) && areNamed(found.SmartCollections || []) && areNamed(found.CollectionGroups || [], 'Collections')
                && ['Libraries', ...lists].every(id => areStrings(found[id]));
            if (!valid) {
                throw new TypeError('Not a TubeFin file');
            }

            if (!cards().length || confirm(t('replaceRules'))) {
                fill({ ...collect(), ...found });
                changed();
                status(t('imported'));
            }
        } catch {
            status(t('badFile'), true);
        }
    });
    $('tfDiscard').addEventListener('click', () => {
        fill(config);
        changed();
        status('');
    });
    $('tfRun').addEventListener('click', async () => {
        try {
            if (!hasLibrary()) {
                open('General');
                status(t('chooseLibrary'), true);
            } else if (await save()) {
                await start('Organize');
                $('tfSetup').hidden = true;
            }
        } catch (error) {
            fail(error);
        }
    });
    $('tfRestore').addEventListener('click', async () => {
        try {
            if (confirm(t('confirmRestore'))) {
                await start('Restore');
                // The server switches these off too. Other changes not saved yet stay on the page.
                const off = { AutoRun: false, CollectionLayout: 'Original' };
                config = { ...config, ...off };
                savedForm = JSON.stringify({ ...JSON.parse(savedForm), ...off });
                $('AutoRun').checked = false;
                drawLayouts('Original');
                changed();
            }
        } catch (error) {
            fail(error);
        }
    });
    $('tfErase').addEventListener('click', async () => {
        try {
            if (confirm(t('confirmErase'))) {
                await start('Erase');
                erasing = true;
            }
        } catch (error) {
            fail(error);
        }
    });
    view.addEventListener('viewshow', load);
    view.addEventListener('viewhide', () => {
        clearTimeout(timer);
        stopPreview();
    });
}
