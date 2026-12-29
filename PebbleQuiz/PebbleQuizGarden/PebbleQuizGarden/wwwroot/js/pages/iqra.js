/* Pages/Iqra: Iqra 1 to 6 */

/* Screens */
Object.assign(V, {
    iqra: () =>
        `<div class="top">${icon('title', 'back', 'Back')}<h1>Iqra</h1><span style="width:54px"></span></div><div class="grid g3 iqs">${D.iq.map((x, i) => `<button class="b" style="--c:${TOPICS[i][2]};--d:${TOPICS[i][3]}" data-do="iqlevel:${i}:0">Iqra ${i + 1}<small lang="ar" dir="rtl" style="font:400 30px/1.7 Qur,Nas,serif">${x[0][3][1][0].replace(/\|/g, ' ')}</small></button>`).join('')}</div>`,
    iqlevel: () => {
        const L = D.iq[iq.l],
            [a, b, c, w] = L[iq.p],
            n = w.length,
            k = n > 12 ? 7 : n == 12 ? 6 : n > 8 ? 5 : n == 6 ? 3 : 4,
            m = n > 12 ? 4 : n == 9 || n == 12 ? 3 : 2;
        return `<div class="top">${icon('iqra', 'back', 'Back')}<h1>Iqra ${iq.l + 1}</h1><span class="pill" dir="ltr">${iq.p + 1} / ${L.length}</span></div><section class="quiz"><div class="how" dir="ltr" lang="${M3()}"><p><b>${esc(mt(0))}</b>${esc({ ms: a, en: b, id: c }[M3()])}</p>${icon('iqhow', 'sound', mt(0))}</div><div class="cells" dir="rtl" style="--k:${k};--m:${m}">${w.map((x, i) => `<button class="cell" data-do="iqsay:${i}" data-lit="${i}"><span lang="ar">${x[0].replace(/\|/g, ' ')}</span><small dir="ltr">${esc(x[1])}</small></button>`).join('')}</div><div class="iqn">${iq.p || iq.l ? icon('iqgo:-1', 'back', 'Back') : ''}${btn('', 'iqall', mt(1), 'sound')}${iq.l < 5 || iq.p < L.length - 1 ? btn('coral', 'iqgo:1', T('next'), 'next') : ''}</div></section>`;
    },
});

/* Buttons */
Object.assign(DO, {
    iqra: () => go('iqra'),
    iqlevel: (a) => {
        const [l, p] = a.split(':');
        iq = { l: +l, p: +p };
        seq = false;
        warm('ar', 'iqra');
        go('iqlevel');
        if (S.read) DO.iqhow();
    },
    iqgo: (d) => {
        let l = iq.l,
            p = iq.p + +d;
        if (p < 0) {
            l--;
            p = D.iq[l].length - 1;
        } else if (p >= D.iq[l].length) {
            l++;
            p = 0;
        }
        DO.iqlevel(l + ':' + p);
    },
    iqhow: () => say(D.iq[iq.l][iq.p][{ ms: 0, en: 1, id: 2 }[M3()]], M3()),
    iqsay: (i) => {
        seq = false;
        say(D.iq[iq.l][iq.p][3][i][0].split('|'), 'ar', (k) => light(k < 0 ? k : +i));
    },
    iqall: () => {
        if (seq && talking) return (hush(), light(-1));
        seq = true;
        const w = [],
            at = [];
        D.iq[iq.l][iq.p][3].forEach((c, i) =>
            c[0].split('|').forEach((x) => {
                w.push(x);
                at.push(i);
            }),
        );
        say(w, 'ar', (k) => light(k < 0 ? k : at[k]));
    },
});
