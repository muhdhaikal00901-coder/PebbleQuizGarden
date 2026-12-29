/* Pages/Little: ages 0 to 3 */

/* Screens */
Object.assign(V, {
    little: () =>
        `<div class="top">${icon('title', 'back', 'Back')}<h1>${esc(F('ages', 0, 3))}</h1><span style="width:54px"></span></div><div class="packs wee">${[
            ['abc:0', 'teddy-bear', 'A B C', 0, 1, 7],
            ['card:animals:0', 'cat-face', T('animals'), 1, 3, 0],
            ['card:shapes:0', 's-star', T('shapes'), 1, 3, 1],
            ['card:food:0', 'banana', T('food'), 1, 3, 6],
            ['count:1', 'duck', '1 2 3', 2, 3, 2],
            ['hij:ar:0', 'ع', HIJ.ar.t, 1, 3, 5],
            ['hij:jawi:0', 'ڠ', HIJ.jawi.t, 1, 3, 4],
        ]
            .map(
                (x, i) =>
                    `<button class="pk" style="--c:${TOPICS[x[5]][2]};--d:${TOPICS[x[5]][3]};animation-delay:${i * 0.03}s" data-do="${x[0]}"><i>${/^[a-z]/.test(x[1]) ? pic(x[1]) : `<span class="${x[1] == 'ع' ? '' : 'jw'}" style="color:var(--c)">${x[1]}</span>`}</i><span>${x[2] == '1 2 3' ? N123 : esc(x[2])}</span><small>${esc(F('ages', x[3], x[4]))}</small></button>`,
            )
            .join('')}</div>`,
    abc: () => {
        const [w, p] = ABC[letter],
            c = String.fromCharCode(65 + letter);
        return `<div class="top">${icon(nest, 'back', 'Back')}<h1>A B C</h1>${voice('en') ? icon('sayabc', 'sound', 'Read aloud') : '<span style="width:54px"></span>'}</div><section class="quiz" lang="en" dir="ltr" style="--c:${TOPICS[letter % 8][2]}"><button class="card abc" data-do="abc:${(letter + 1) % 26}"><span class="ltr">${c}${c.toLowerCase()}</span>${pic(p)}<span class="wd">${w}</span></button><div class="keys">${ABC.map((x, i) => `<button class="b ${i == letter ? 'coral' : 'white'}" data-do="abc:${i}" ${i == letter ? 'aria-current="true"' : ''}>${String.fromCharCode(65 + i)}</button>`).join('')}</div></section>`;
    },
    count: () => {
        const { n, hit } = cnt,
            i = (n - 1) % 8,
            all = hit.length == n;
        return `<div class="top">${icon(nest, 'back', 'Back')}<h1>${N123}</h1>${voice(code()) ? icon('saycount', 'sound', 'Read aloud') : '<span style="width:54px"></span>'}</div><section class="quiz"><div class="card cnt"><div class="ask">${esc(F('n.count', list('things')[i]))}</div><div class="tap ${n > 5 ? 'lots' : ''}">${Array.from(
            { length: n },
            (_, k) => {
                const at = hit.indexOf(k) + 1;
                return `<button data-do="tap:${k}" aria-label="${at || '?'}">${pic(THINGS[i])}${at ? `<span class="no" ${k == hit[hit.length - 1] ? '' : 'style="animation:none"'}>${at}</span>` : ''}</button>`;
            },
        ).join(
            '',
        )}</div><div class="tot"><span aria-live="polite">${hit.length || ''}</span>${all ? btn('coral', 'count:' + ((n % 10) + 1), T('next'), 'next') : ''}</div></div><div class="keys ten">${Array.from({ length: 10 }, (_, k) => `<button class="b ${k + 1 == n ? 'coral' : 'white'}" data-do="count:${k + 1}" ${k + 1 == n ? 'aria-current="true"' : ''}>${k + 1}</button>`).join('')}</div></section>`;
    },
    cards: () => {
        const w = weeWords(),
            p = WEE[wee.s].p.split(' '),
            n = wee.n;
        return `<div class="top">${icon(nest, 'back', 'Back')}<h1>${esc(T(wee.s))}</h1>${voice(code()) ? icon('saycard', 'sound', 'Read aloud') : '<span style="width:54px"></span>'}</div><section class="quiz"><button class="card abc one" data-do="card:${wee.s}:${(n + 1) % 10}">${pic(p[n])}<span class="wd" aria-live="polite">${esc(w[n])}</span></button><div class="keys ten pics">${p.map((x, i) => `<button class="b ${i == n ? 'coral' : 'white'}" data-do="card:${wee.s}:${i}" aria-label="${esc(w[i])}" ${i == n ? 'aria-current="true"' : ''}>${pic(x)}</button>`).join('')}</div></section>`;
    },
    hij: () => {
        const h = HIJ[hij.s],
            n = hij.n,
            wl = hij.s == 'ar' ? 'ar' : 'ms';
        return `<div class="top">${icon(nest, 'back', 'Back')}<h1>${h.t}</h1>${voice(hijVoice()) ? icon('sayhij', 'sound', 'Read aloud') : '<span style="width:54px"></span>'}</div><section class="quiz" style="--c:${TOPICS[n % 8][2]}"><button class="card abc one hj" data-do="hij:${hij.s}:${(n + 1) % h.l.length}"><span class="ltr ${hij.s == 'jawi' ? 'jw' : ''}" lang="ar">${h.l[n]}</span><span class="wd" lang="${wl}" aria-live="polite">${h.w[n]}</span></button><div class="keys al ${hij.s == 'jawi' ? 'jw' : ''}" dir="rtl">${h.l.map((x, i) => `<button class="b ${i == n ? 'coral' : 'white'}" data-do="hij:${hij.s}:${i}" aria-label="${h.w[i]}" ${i == n ? 'aria-current="true"' : ''}>${x}</button>`).join('')}</div></section>`;
    },
});

/* Buttons */
Object.assign(DO, {
    little: () => go('little'),
    abc: (i) => {
        letter = +i;
        if (screen != 'abc') go('abc');
        else {
            draw();
            const r = ui.querySelector('.abc').getBoundingClientRect();
            burst(r.x + r.width / 2, r.y + r.height / 2, 16, 300);
        }
        snail.mood = 'happy';
        snail.hop = 1;
        play('star');
        if (S.read) DO.sayabc();
        if (kb) ui.querySelector('.abc').focus({ preventScroll: true });
    },
    sayabc: () => say(String.fromCharCode(65 + letter) + '. ' + ABC[letter][0] + '.', 'en'),
    count: (n) => {
        cnt = { n: +n, hit: [] };
        if (screen != 'count') go('count');
        else draw();
        snail.mood = '';
        if (S.read) DO.saycount();
        if (kb) ui.querySelector('.tap button').focus({ preventScroll: true });
    },
    saycount: () => say(cnt.hit.length ? String(cnt.hit.length) : F('n.count', list('things')[(cnt.n - 1) % 8]), code()),
    tap: (k) => {
        k = +k;
        if (cnt.hit.includes(k)) return;
        cnt.hit.push(k);
        const all = cnt.hit.length == cnt.n;
        draw();
        const b = ui.querySelectorAll('.tap button')[k],
            r = b.getBoundingClientRect();
        burst(r.x + r.width / 2, r.y + r.height / 2, all ? 28 : 10, 300);
        play(all ? 'right' : 'star');
        if (all) {
            snail.mood = 'happy';
            snail.hop = 1;
        }
        if (S.read) DO.saycount();
        if (kb) (all ? ui.querySelector('.tot .b') : b).focus({ preventScroll: true });
    },
    card: (a) => {
        const [s, n] = a.split(':');
        wee = { s, n: +n };
        if (screen != 'cards') go('cards');
        else {
            draw();
            const r = ui.querySelector('.abc').getBoundingClientRect();
            burst(r.x + r.width / 2, r.y + r.height / 2, 16, 300);
        }
        snail.mood = 'happy';
        snail.hop = 1;
        play('star');
        if (S.read) DO.saycard();
        if (kb) ui.querySelector('.abc').focus({ preventScroll: true });
    },
    saycard: () => say(weeWords()[wee.n], code()),
    hij: (a) => {
        const [s, n] = a.split(':');
        hij = { s, n: +n };
        if (screen != 'hij') go('hij');
        else {
            draw();
            const r = ui.querySelector('.abc').getBoundingClientRect();
            burst(r.x + r.width / 2, r.y + r.height / 2, 16, 300);
        }
        snail.mood = 'happy';
        snail.hop = 1;
        play('star');
        if (S.read) DO.sayhij();
        if (kb) ui.querySelector('.abc').focus({ preventScroll: true });
    },
    sayhij: () => say(HIJ[hij.s].w[hij.n], hijVoice()),
});
