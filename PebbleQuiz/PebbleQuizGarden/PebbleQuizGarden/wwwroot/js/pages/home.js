/* Pages/Index: title and language */

/* Screens */
Object.assign(V, {
    title: () =>
        `<div class="top"><span></span><span>${btn('white', 'lang', LANGS.find((l) => l[0] == code())[1], 'globe')}</span></div><section class="title"><h1>${esc(T('title1'))}<span>${esc(T('title2'))}</span></h1><p>${esc(T('tagline'))}</p><div class="first">${btn('coral big', 'topics', T('play'), 'play')}<button class="b tot" data-do="little">${pic('teddy-bear')}<span>${esc(F('ages', 0, 3))}</span></button></div>${btn('', 'quran', QT[code()][0], 'book')}${btn('', 'iqra', 'Iqra 1 - 6', 'book')}${btn('lilac', 'hij:ar:0', HIJ.ar.t, '')}<br>${btn('sun', 'stickers', T('stickers'), 'star')}${btn('white', 'settings', T('settings'), 'gear')}</section>`,
    lang: () =>
        `<div class="top">${S.lang ? icon('title', 'back', 'Back') : '<span></span>'}<h1>${esc(T('choose.lang'))}</h1><span style="width:54px"></span></div><div class="grid g3">${LANGS.map((l) => `<button class="b lang ${l[0] == S.lang ? '' : 'white'}" lang="${l[3]}" data-do="setlang:${l[0]}">${l[1]}<small>${l[2]}</small></button>`).join('')}</div>`,
});

/* Buttons */
Object.assign(DO, {
    title: () => go(S.lang ? 'title' : 'lang'),
    lang: () => go('lang'),
    setlang: (l) => {
        S.lang = l;
        save();
        go('title');
        warm(l, 'num');
    },
});
