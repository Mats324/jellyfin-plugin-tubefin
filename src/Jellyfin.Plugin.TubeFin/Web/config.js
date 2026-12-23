const pluginId = '6f0b1c52-3d0e-4d5a-9a57-2f6c1f1e7b94';
const checks = ['IncludeOtherVideos', 'CleanTitles', 'CleanDescriptions', 'SetGenres', 'KeepOriginalGenres', 'ReduceTags', 'CreateCollections', 'AutoRun'];
const points = { TitlePoints: 3, TagPoints: 2, DescriptionPoints: 1, Threshold: 3, DescriptionLength: 500 };
const numbers = ['MinTagChannels', 'MaxTags', 'KeepRemovedDays', ...Object.keys(points)];
const texts = ['CollectionPrefix', 'CoverStyle'];
const lists = ['IgnoredChannels', 'TitleRemovals', 'AlwaysKeepTags', 'NeverKeepTags'];
const orders = ['RecentlyAdded', 'NewestPublished', 'OldestPublished'];
const layouts = { Original: 12, Wide: 12, Large: 6, List: 4 };
const ruleFields = ['Channels', 'Playlists', 'Keywords', 'Genres', 'Exclude'];

const strings = {
    en: {
        intro: 'Sorts your YouTube videos into categories, and cleans up titles, descriptions and tags. Nothing changes until you choose a library and press Organize now. Your own edits in Jellyfin are always kept.',
        libraries: 'Libraries', librariesHelp: 'Choose only the libraries that hold YouTube videos. Unselecting one leaves its videos as they are.', noLibraries: 'There are no libraries that can hold videos.',
        IncludeOtherVideos: 'Include videos without a recognizable YouTube ID', IgnoredChannels: 'Channels to leave alone, one per line. They get their original data back.',
        categories: 'Categories', categoriesHelp: 'A video can have several categories. Channels, playlists and YouTube genres assign the category directly. Keywords add up points: by default the title alone is enough, tags and description are not.', search: 'Find a category or a rule',
        addCategory: 'Add category', loadPreset: 'Load starter categories', importRules: 'Import', exportBackup: 'Export everything', exportShare: 'Export to share', exportHelp: 'Export to share leaves out your channels and playlists, which tell what you watch.',
        noCategories: 'No categories yet. Load the starter set, or add your own.', newCategory: 'New category', rules: 'rules', name: 'Name', remove: 'Delete', enabled: 'In use', ownCollection: 'Create its collection', customColor: 'Choose the cover color',
        Channels: 'Channels (exact name)', Playlists: 'Playlists (exact name)', Keywords: 'Keywords (whole words; end with * to match any ending)', Genres: 'YouTube genres, such as Gaming or Music', Exclude: 'Ignore the keywords and genres above if the video contains', onePerLine: 'One per line',
        replaceRules: 'This replaces the categories on this page. Continue?', badFile: 'This file does not contain TubeFin categories.', imported: 'Categories loaded. Save to keep them.',
        changes: 'What to change', changesHelp: 'Changed fields are locked in Jellyfin, so that metadata refreshes do not undo them. Switching an option off brings the original values back.',
        CleanTitles: 'Remove the channel name from titles', TitleRemovals: 'Also remove these phrases, one per line, such as (Official Video)', CleanDescriptions: 'Remove view counts from descriptions', SetGenres: 'Use the categories as genres', KeepOriginalGenres: 'Keep the YouTube genres too', ReduceTags: 'Keep only useful tags',
        MinTagChannels: 'Keep a tag if at least this many channels use it', MaxTags: 'Most tags per video', AlwaysKeepTags: 'Tags to keep always, one per line', NeverKeepTags: 'Tags to remove always, one per line',
        collections: 'Collections', CreateCollections: 'Create a collection for each category', CollectionPrefix: 'Text in front of every collection name, if any',
        CoverStyle: 'Covers', coverCollage: 'Video thumbnails and name', coverColor: 'Color and name only', coverNone: 'None', coverHelp: 'A picture you choose yourself is never replaced.',
        smart: 'Collections by date', smartHelp: 'They refill themselves, for example with the latest 50 videos about one topic.', addSmart: 'Add collection', newSmart: 'New collection', order: 'Fill with', size: 'Number of videos', from: 'From', allVideos: 'All videos',
        groups: 'Groups of collections', groupsHelp: 'A group is a collection that holds other collections, like a folder. Its collections also stay in the full list of Jellyfin.', addGroup: 'Add group', newGroup: 'New group', holds: 'Holds', noCollections: 'Add a category or a collection by date first.',
        layout: 'How collections show their videos', layoutHelp: 'Applies when you save, to every collection that holds episodes or videos, for all users of this server. It works in the web client and in the apps based on it, through a block that TubeFin adds to the custom CSS in the server settings. To see it, wait a minute and reload the page.',
        layoutOriginal: 'Jellyfin\'s own', layoutWide: 'Wide grid', layoutLarge: 'Large grid, full titles', layoutList: 'List',
        RecentlyAdded: 'Latest added to Jellyfin', NewestPublished: 'Newest on YouTube', OldestPublished: 'Oldest on YouTube',
        advanced: 'Advanced: how keywords count', advancedHelp: 'Every different keyword found adds points. A category is assigned when they reach the total. Zero points ignores that place.',
        TitlePoints: 'Points for a keyword in the title', TagPoints: 'Points for a keyword in the tags', DescriptionPoints: 'Points for a keyword in the description', Threshold: 'Points needed', DescriptionLength: 'Characters of the description to read', defaults: 'Back to the defaults',
        privacy: 'Privacy and data', privacyText: 'TubeFin never connects to the internet and sends nothing to anyone. It saves the original data and your edits in one file on this server, readable by administrators. Its log messages contain no titles or channels. Other users see a collection only if they can open its videos.',
        KeepRemovedDays: 'Days to remember videos removed from Jellyfin (0 = forever)', erase: 'Restore originals and erase TubeFin data', confirmErase: 'Put the originals back, then delete everything TubeFin saved, including your categories and settings? This cannot be undone. Export the categories first if you want to keep them.',
        automatic: 'Automatic mode', AutoRun: 'Organize new videos after every library scan', autoRunHelp: 'You can also schedule it in Dashboard, Scheduled Tasks.',
        save: 'Save', preview: 'Preview', run: 'Organize now', restore: 'Restore originals',
        saved: 'Settings saved. They apply from the next run.', unsaved: '● Unsaved changes', live: 'The preview follows your changes. Nothing is written yet.', working: 'Working…', chooseLibrary: 'Choose at least one library first.', busy: 'TubeFin or a library scan is already running. Wait for it to finish.', failed: 'Something went wrong. Details are in the Jellyfin log.', duplicate: 'This name is used twice: ', unnamed: 'Every category and collection needs a name.',
        confirmRestore: 'Put back the original titles, descriptions, genres and tags, delete the collections made by TubeFin, bring back Jellyfin\'s own layout and switch automatic mode off? Your own edits are kept.',
        videos: 'Videos', toChange: 'Items to change', edited: 'Edited by you', without: 'Without category', waiting: 'videos not read by Jellyfin yet: they are skipped until the next run.',
        feeds: 'The YouTube plugin seems signed out: Watch Later holds generic results, so it is ignored. Sign in again in the YouTube plugin.',
        nothing: 'Everything is already up to date.', examples: 'Examples', before: 'Before', after: 'After', why: 'Why', genres: 'Genres', tags: 'Tags', none: 'none', title: 'Title',
        unassigned: 'Channels with videos without a category', unassignedHelp: 'Assign a channel to a category, then preview again.', channel: 'Channel', assign: 'Assign to…', unknown: '(unknown channel)',
        organize: 'Last run: organized', restoreDone: 'Last run: originals restored', eraseDone: 'TubeFin data erased', itemsChanged: 'items changed', errors: 'errors'
    },
    it: {
        intro: 'Divide i video di YouTube in categorie e ripulisce titoli, descrizioni e tag. Non cambia nulla finché non scegli una libreria e premi Organizza ora. Le modifiche che fai tu in Jellyfin restano sempre.',
        libraries: 'Librerie', librariesHelp: 'Scegli solo le librerie che contengono video di YouTube. Se ne togli una, i suoi video restano come sono.', noLibraries: 'Non ci sono librerie che possono contenere video.',
        IncludeOtherVideos: 'Includi i video senza un ID YouTube riconoscibile', IgnoredChannels: 'Canali da lasciare stare, uno per riga. Riprendono i dati originali.',
        categories: 'Categorie', categoriesHelp: 'Un video può avere più categorie. Canali, playlist e generi di YouTube assegnano direttamente la categoria. Le parole chiave sommano punti: di norma basta il titolo, mentre tag o descrizione da soli no.', search: 'Trova una categoria o una regola',
        addCategory: 'Aggiungi categoria', loadPreset: 'Carica categorie iniziali', importRules: 'Importa', exportBackup: 'Esporta tutto', exportShare: 'Esporta per condividere', exportHelp: 'Esporta per condividere lascia fuori canali e playlist, che rivelano cosa guardi.',
        noCategories: 'Ancora nessuna categoria. Carica quelle iniziali o aggiungi le tue.', newCategory: 'Nuova categoria', rules: 'regole', name: 'Nome', remove: 'Elimina', enabled: 'In uso', ownCollection: 'Crea la sua raccolta', customColor: 'Scegli il colore della copertina',
        Channels: 'Canali (nome esatto)', Playlists: 'Playlist (nome esatto)', Keywords: 'Parole chiave (parole intere; * finale per ogni desinenza)', Genres: 'Generi di YouTube, come Gaming o Music', Exclude: 'Ignora parole chiave e generi se il video contiene', onePerLine: 'Uno per riga',
        replaceRules: 'Le categorie in questa pagina verranno sostituite. Continuare?', badFile: 'Questo file non contiene categorie di TubeFin.', imported: 'Categorie caricate. Salva per conservarle.',
        changes: 'Cosa modificare', changesHelp: 'I campi modificati vengono bloccati in Jellyfin, così gli aggiornamenti dei metadati non li annullano. Se disattivi un\'opzione, tornano i valori originali.',
        CleanTitles: 'Togli il nome del canale dai titoli', TitleRemovals: 'Togli anche queste frasi, una per riga, come (Official Video)', CleanDescriptions: 'Togli le visualizzazioni dalle descrizioni', SetGenres: 'Usa le categorie come generi', KeepOriginalGenres: 'Tieni anche i generi di YouTube', ReduceTags: 'Tieni solo i tag utili',
        MinTagChannels: 'Tieni un tag se lo usano almeno questi canali', MaxTags: 'Numero massimo di tag per video', AlwaysKeepTags: 'Tag da tenere sempre, uno per riga', NeverKeepTags: 'Tag da togliere sempre, uno per riga',
        collections: 'Raccolte', CreateCollections: 'Crea una raccolta per ogni categoria', CollectionPrefix: 'Testo davanti al nome di ogni raccolta, se serve',
        CoverStyle: 'Copertine', coverCollage: 'Miniature dei video e nome', coverColor: 'Solo colore e nome', coverNone: 'Nessuna', coverHelp: 'Un\'immagine scelta da te non viene mai sostituita.',
        smart: 'Raccolte per data', smartHelp: 'Si aggiornano da sole, per esempio con gli ultimi 50 video su un argomento.', addSmart: 'Aggiungi raccolta', newSmart: 'Nuova raccolta', order: 'Riempi con', size: 'Numero di video', from: 'Scegli da', allVideos: 'Tutti i video',
        groups: 'Gruppi di raccolte', groupsHelp: 'Un gruppo è una raccolta che ne contiene altre, come una cartella. Le sue raccolte restano anche nell\'elenco completo di Jellyfin.', addGroup: 'Aggiungi gruppo', newGroup: 'Nuovo gruppo', holds: 'Contiene', noCollections: 'Aggiungi prima una categoria o una raccolta per data.',
        layout: 'Come le raccolte mostrano i video', layoutHelp: 'Vale appena salvi, in ogni raccolta che contiene episodi o video, per tutti gli utenti del server. Funziona nel sito web di Jellyfin e nelle app basate su di esso, con un blocco che TubeFin aggiunge al CSS personalizzato nelle impostazioni del server. Per vederlo aspetta un minuto e ricarica la pagina.',
        layoutOriginal: 'Originale di Jellyfin', layoutWide: 'Griglia larga', layoutLarge: 'Griglia grande, titoli interi', layoutList: 'Elenco',
        RecentlyAdded: 'Ultimi aggiunti a Jellyfin', NewestPublished: 'Più recenti su YouTube', OldestPublished: 'Più vecchi su YouTube',
        advanced: 'Avanzate: quanto contano le parole chiave', advancedHelp: 'Ogni parola chiave diversa aggiunge punti. La categoria viene assegnata quando raggiungono il totale. Con zero punti quel posto viene ignorato.',
        TitlePoints: 'Punti per una parola chiave nel titolo', TagPoints: 'Punti per una parola chiave nei tag', DescriptionPoints: 'Punti per una parola chiave nella descrizione', Threshold: 'Punti necessari', DescriptionLength: 'Caratteri della descrizione da leggere', defaults: 'Torna ai valori iniziali',
        privacy: 'Privacy e dati', privacyText: 'TubeFin non si collega mai a internet e non invia nulla a nessuno. Salva i dati originali e le tue modifiche in un solo file su questo server, leggibile dagli amministratori. I suoi messaggi di log non contengono titoli o canali. Gli altri utenti vedono una raccolta solo se possono aprirne i video.',
        KeepRemovedDays: 'Giorni per cui ricordare i video tolti da Jellyfin (0 = per sempre)', erase: 'Ripristina originali e cancella i dati di TubeFin', confirmErase: 'Rimettere gli originali e poi cancellare tutto ciò che TubeFin ha salvato, comprese categorie e impostazioni? Non si può annullare. Se vuoi conservare le categorie, esportale prima.',
        automatic: 'Modalità automatica', AutoRun: 'Organizza i video nuovi dopo ogni scansione della libreria', autoRunHelp: 'Puoi anche programmarla in Dashboard, Attività pianificate.',
        save: 'Salva', preview: 'Anteprima', run: 'Organizza ora', restore: 'Ripristina originali',
        saved: 'Impostazioni salvate. Valgono dalla prossima esecuzione.', unsaved: '● Modifiche non salvate', live: 'L\'anteprima segue le tue modifiche. Non viene ancora scritto nulla.', working: 'Al lavoro…', chooseLibrary: 'Scegli prima almeno una libreria.', busy: 'TubeFin o una scansione della libreria è già in corso. Aspetta che finisca.', failed: 'Qualcosa non ha funzionato. I dettagli sono nel log di Jellyfin.', duplicate: 'Questo nome è usato due volte: ', unnamed: 'Ogni categoria e raccolta deve avere un nome.',
        confirmRestore: 'Rimettere titoli, descrizioni, generi e tag originali, eliminare le raccolte create da TubeFin, rimettere l\'aspetto originale e disattivare la modalità automatica? Le tue modifiche restano.',
        videos: 'Video', toChange: 'Elementi da modificare', edited: 'Modificati da te', without: 'Senza categoria', waiting: 'video non ancora letti da Jellyfin: vengono saltati fino alla prossima esecuzione.',
        feeds: 'Il plugin YouTube sembra scollegato: Watch Later contiene risultati generici, quindi viene ignorata. Accedi di nuovo dal plugin YouTube.',
        nothing: 'È già tutto aggiornato.', examples: 'Esempi', before: 'Prima', after: 'Dopo', why: 'Perché', genres: 'Generi', tags: 'Tag', none: 'nessuno', title: 'Titolo',
        unassigned: 'Canali con video senza categoria', unassignedHelp: 'Assegna un canale a una categoria, poi rifai l\'anteprima.', channel: 'Canale', assign: 'Assegna a…', unknown: '(canale sconosciuto)',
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

    view.querySelectorAll('[data-t]').forEach(node => { node.textContent = t(node.dataset.t); });

    function status(message, isError) {
        $('tfStatus').textContent = message;
        $('tfStatus').style.color = isError ? '#e5484d' : '';
    }

    function fail(error) {
        status(error?.status === 409 ? t('busy') : t('failed'), true);
        console.error('TubeFin', error);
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
            choices.replaceChildren(el('legend', { textContent: t('holds') }), ...(all.length ? all.map(n => {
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
        card.append(summary, enabled.row, collection.row, colored.row, color, field(t('name'), name));
        for (const rule of ruleFields) {
            areas[rule] = el('textarea', { className: 'emby-textarea', rows: 3, placeholder: t('onePerLine'), value: (category[rule] || []).join('\n') });
            card.append(field(t(rule), areas[rule]));
        }

        card.append(removeButton(card, drawEmptyNote));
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

    async function load() {
        try {
            const [saved, folders] = await Promise.all([ApiClient.getPluginConfiguration(pluginId), ApiClient.getVirtualFolders()]);
            config = saved;
            const kinds = ['tvshows', 'movies', 'musicvideos', 'homevideos', 'mixed', undefined, null, ''];
            const boxes = folders.filter(f => kinds.includes(f.CollectionType)).map(f => el('label', { className: 'emby-checkbox-label' },
                el('input', { is: 'emby-checkbox', type: 'checkbox', value: f.ItemId, checked: (config.Libraries || []).includes(f.ItemId) }),
                el('span', { textContent: f.Name })));
            $('tfLibraries').replaceChildren(...(boxes.length ? boxes : [t('noLibraries')]));
            checks.forEach(id => { $(id).checked = config[id]; });
            [...numbers, ...texts].forEach(id => { $(id).value = config[id] ?? ''; });
            lists.forEach(id => { $(id).value = (config[id] || []).join('\n'); });
            drawCategories(config.Categories || []);
            $('tfSmart').replaceChildren(...(config.SmartCollections || []).map(s => drawSmart(s)));
            $('tfGroups').replaceChildren(...(config.CollectionGroups || []).map(g => drawGroup(g)));
            drawLayouts(config.CollectionLayout || 'Original');
            toggleDependents();
            savedForm = JSON.stringify(collect());
            $('tfDirty').hidden = true;
            await poll();
        } catch (error) {
            fail(error);
        }
    }

    function collect() {
        return {
            ...config,
            Libraries: [...$('tfLibraries').querySelectorAll('input:checked')].map(i => i.value),
            Categories: cards().map(c => c.read()),
            SmartCollections: smartCards().map(c => c.read()),
            CollectionGroups: groupCards().map(c => c.read()),
            CollectionLayout: $('tfLayouts').querySelector(':checked')?.value || 'Original',
            ...Object.fromEntries(checks.map(id => [id, $(id).checked])),
            ...Object.fromEntries(numbers.map(id => [id, Number($(id).value)])),
            ...Object.fromEntries(texts.map(id => [id, $(id).value.trim()])),
            ...Object.fromEntries(lists.map(id => [id, lines($(id).value)]))
        };
    }

    /** Reads the form, or explains what is wrong and returns null. */
    function read(quiet) {
        // A field in a closed section cannot show its message, so open the section first.
        const invalid = $('tfForm').querySelector('input:invalid');
        if (invalid) {
            if (!quiet) {
                invalid.closest('details')?.setAttribute('open', '');
                $('tfForm').reportValidity();
            }

            return null;
        }

        const next = collect();
        const names = [...next.Categories, ...next.SmartCollections, ...next.CollectionGroups].map(c => c.Name);
        const lower = names.map(n => n.toLowerCase());
        const repeated = names.find((n, i) => lower.indexOf(n.toLowerCase()) !== i);
        if (names.includes('') || repeated) {
            if (!quiet) {
                status(names.includes('') ? t('unnamed') : t('duplicate') + repeated, true);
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
            status(t('live'));
        }
    }

    /** Runs after every change in the form. */
    function changed() {
        toggleDependents();
        $('tfDirty').hidden = JSON.stringify(collect()) === savedForm;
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
        $('tfDirty').hidden = true;
        status(t('saved'));
        return true;
    }

    function setBusy(busy) {
        ['tfPreview', 'tfRun', 'tfRestore', 'tfErase'].forEach(id => { $(id).disabled = busy; });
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

        if (plan.Collections.length) {
            parts.push(el('h3', { textContent: t('collections') }), el('p', { textContent: plan.Collections.map(c => `${c.Name} (${c.Parts.length ? c.Parts.join(', ') : c.Count})`).join(' · ') }));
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
        live = false;
        $('tfResult').replaceChildren();
        await request('POST', path);
        // The operation starts in the background: give it a moment before asking.
        status(t('working'));
        setBusy(true);
        timer = setTimeout(() => poll().catch(fail), 700);
    }

    const hasLibrary = () => {
        const chosen = $('tfLibraries').querySelector('input:checked');
        if (!chosen) {
            status(t('chooseLibrary'), true);
        }

        return Boolean(chosen);
    };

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

    $('tfBackup').addEventListener('click', () => download(cards().map(c => c.read()), 'tubefin-backup.json'));
    $('tfShare').addEventListener('click', () => download(cards().map(c => ({ ...c.read(), Channels: [], Playlists: [] })), 'tubefin-categories.json'));
    $('tfImport').addEventListener('click', () => $('tfFile').click());
    $('tfFile').addEventListener('change', async () => {
        const [file] = $('tfFile').files;
        $('tfFile').value = '';
        try {
            const data = JSON.parse(await file.text());
            const valid = Array.isArray(data) && data.length && data.every(c => typeof c?.Name === 'string' && ruleFields.every(f => c[f] === undefined || (Array.isArray(c[f]) && c[f].every(v => typeof v === 'string'))));
            if (!valid) {
                throw new TypeError('Not a list of categories');
            }

            if (!cards().length || confirm(t('replaceRules'))) {
                drawCategories(data);
                changed();
                status(t('imported'));
            }
        } catch {
            status(t('badFile'), true);
        }
    });
    $('tfPreview').addEventListener('click', async () => {
        if (!hasLibrary()) {
            return;
        }

        try {
            setBusy(true);
            status(t('working'));
            live = true;
            if (read()) {
                await preview();
            }
        } catch (error) {
            fail(error);
        } finally {
            setBusy(false);
        }
    });
    $('tfRun').addEventListener('click', async () => {
        try {
            if (hasLibrary() && await save()) {
                await start('Organize');
            }
        } catch (error) {
            fail(error);
        }
    });
    $('tfRestore').addEventListener('click', async () => {
        try {
            if (confirm(t('confirmRestore'))) {
                $('AutoRun').checked = false;
                drawLayouts('Original');
                await start('Restore');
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
        live = false;
        clearTimeout(timer);
        clearTimeout(previewTimer);
    });
}
