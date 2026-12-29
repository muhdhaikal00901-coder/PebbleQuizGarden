/* Pages/Sticker: the sticker book */

/* Screens */
Object.assign(V, {
    stickers: () => {
        const h = stickers(),
            left = (h + 1) * 3 - total();
        return `<div class="top">${icon('title', 'back', 'Back')}<h1>${esc(T('mystickers'))}</h1><span class="pill">${total()}</span></div><div class="stk">${STICKERS.map((s, i) => (i < h ? `<div style="background:${['#fff0c7', '#d9f1e1', '#fbdde8'][i % 3]}">${pic(s)}</div>` : `<div class="lock"><svg viewBox="0 0 24 24">${G.star}</svg>${(i + 1) * 3}</div>`)).join('')}</div><p style="text-align:center;font-size:20px;margin:12px 0 0">${esc(h == 24 ? T('all') : left == 1 ? T('need1') : F('need', left))}</p>`;
    },
});

/* Buttons */
Object.assign(DO, {
    stickers: () => go('stickers'),
});
