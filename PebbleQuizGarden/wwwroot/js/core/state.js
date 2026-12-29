/* Saved progress, texts, and the small pieces of HTML that every screen uses */

const G = {
    point: '<path d="M12 1l7 9h-4v12H9V10H5z" stroke="#fff" stroke-width="1.400" stroke-linejoin="round"/>',
    book: '<path d="M12 6C9 3.500 5 3.500 2 4.500v14c3-1 7-1 10 1.500 3-2.500 7-2.500 10-1.500v-14c-3-1-7-1-10 1.500zM12 6v14" fill="none" stroke="currentColor" stroke-width="2.400" stroke-linejoin="round"/>',
    stop: '<path d="M5 5h14v14H5z"/>',
    play: '<path d="M6 3.5v17l15-8.5z"/>',
    star: '<path d="M12 1.8l3.1 6.6 7.2.9-5.3 5 1.4 7.1L12 17.9l-6.4 3.5L7 14.3l-5.3-5 7.2-.9z"/>',
    back: '<path d="M15 4l-8 8 8 8" class="l"/>',
    next: '<path d="M9 4l8 8-8 8" class="l"/>',
    close: '<path d="M5 5l14 14M19 5L5 19" class="l"/>',
    tick: '<path d="M4 13l5 6L20 6" class="l"/>',
    again: '<path d="M20 12a8 8 0 1 1-3-6.2M17.5 1v5.5H12" class="l"/>',
    globe: '<circle cx="12" cy="12" r="9.5" class="m"/><ellipse cx="12" cy="12" rx="4" ry="9.5" class="m"/><path d="M2.5 12h19" class="m"/>',
    gear: '<circle cx="12" cy="12" r="5" class="l"/><path d="M12 1.5v4M12 18.500v4M1.500 12h4M18.500 12h4M4.600 4.600l2.800 2.800M16.600 16.600l2.800 2.800M19.400 4.600l-2.800 2.800M7.400 16.600l-2.800 2.800" class="l"/>',
    bulb: '<path d="M12 1.500a8 8 0 0 0-4.500 14.500v3h9v-3A8 8 0 0 0 12 1.500zM9 21h6v2H9z"/>',
    sound: '<path d="M2 9v6h4l6 5V4L6 9z"/><path d="M15.500 8.500a5 5 0 0 1 0 7M18.500 5.500a9 9 0 0 1 0 13" class="m"/>',
};
const g = (n) =>
    `<svg ${n == 'back' || n == 'next' ? 'class="flip"' : ''} viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">${G[n].replace(/class="l"/g, 'fill="none" stroke="currentColor" stroke-width="3.6" stroke-linecap="round" stroke-linejoin="round"').replace(/class="m"/g, 'fill="none" stroke="currentColor" stroke-width="2.200" stroke-linecap="round"')}</svg>`;
let D,
    S = { lang: '', music: 1, sounds: 1, read: 1, timer: 0, stars: {}, best: {} },
    seen = {},
    screen = '',
    popup = null,
    Q = null,
    clock = null;
try {
    Object.assign(S, JSON.parse(localStorage.getItem('pebble-v1') || '{}'));
} catch (e) {}
const save = () => {
    try {
        localStorage.setItem('pebble-v1', JSON.stringify(S));
    } catch (e) {}
};
const code = () => S.lang || 'en',
    T = (k) => D.ui[code()][k] ?? D.ui.en[k] ?? k,
    F = (k, ...a) => T(k).replace(/\{(\d)\}/g, (m, i) => a[i]),
    list = (k) => T(k).split('|');
const starsOf = (t) => [1, 2, 3].reduce((n, l) => n + (S.stars[t + l] || 0), 0),
    total = () => TOPICS.reduce((n, t) => n + starsOf(t[0]), 0),
    stickers = () => Math.min(24, Math.floor(total() / 3));
const pic = (n) => {
    const i = D.icons.indexOf(n);
    return `<span class="pic" style="background-size:1600% ${D.rows * 100}%;background-position:${((i % 16) / 15) * 100}% ${(Math.floor(i / 16) / (D.rows - 1)) * 100}%"></span>`;
};
const stars = (n, of) =>
    `<span class="st">${Array.from({ length: of }, (_, i) => `<svg viewBox="0 0 24 24" class="${i < n ? 'on' : ''}">${G.star}</svg>`).join('')}</span>`;
const btn = (cls, act, label, glyph, extra = '') =>
    `<button class="b ${cls}" data-do="${act}" ${extra}>${glyph ? g(glyph) : ''}${label ? `<span>${esc(label)}</span>` : ''}</button>`;
const icon = (act, glyph, name, cls = 'white') => btn(cls + ' i', act, '', glyph, `aria-label="${esc(name)}"`);

/* Each file in js/pages adds its screens to V, its pop-ups to P and its buttons to DO */
const V = {},
    P = {},
    DO = {};
const ask = (q, n, no, yes, act) =>
    `<div class="box"><h2>${esc(T(q))}</h2><p>${esc(T(n))}</p><div class="row">${btn('', 'shut', T(no))}${btn('lilac', act, T(yes))}</div></div>`;
