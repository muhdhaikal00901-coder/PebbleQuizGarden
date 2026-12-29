/* Pages/Quran: 30 juz, surahs, meanings and the player */

/* Screens */
Object.assign(V, {
    quran: () => `<div class="top">${icon('title', 'back', 'Back')}<h1>${esc(QT[code()][0])}</h1><span style="width:54px"></span></div>
 <div class="qh" dir="ltr"><h2>${xt(0)} 1 - 30</h2>${S.quran ? `<button class="b coral" data-do="surah:${S.quran.join(':')}">${g('play')}<span>${xt(2)}: ${esc(D.surahs[S.quran[0] - 1][1])} ${S.quran[1]}</span></button>` : ''}</div><div class="jz" dir="ltr">${D.juz.map((x, i) => `<button class="b white" data-do="juz:${i + 1}" aria-label="${xt(0)} ${i + 1}">${i + 1}</button>`).join('')}</div>
 <div class="qh" dir="ltr"><h2>${xt(1)}</h2></div><div class="grid qs">${D.quran.map(([n, a, t, v]) => `<button class="b white sur" data-do="surah:${n}:1:${v.length}:0"><b lang="ar" dir="rtl">${a}</b><small dir="ltr">${n}. ${esc(t)}</small></button>`).join('')}</div>
 <div class="qh box2" dir="ltr"><p>${xt(4, new Set([...mine, ...D.recite.files]).size)}</p>${btn('lilac', 'addrec', xt(3), '')}<p style="color:var(--soft);flex-basis:100%">${xt(10)}</p><p id="qmsg" role="status">${esc(qmsg)}</p></div>`,
    juz: () =>
        `<div class="top">${icon('quran', 'back', 'Back')}<h1>${xt(0)} ${jz}</h1><span style="width:54px"></span></div><div class="grid qs">${D.juz[jz - 1].map(([n, a, b]) => `<button class="b white sur" data-do="surah:${n}:${a}:${b}:${jz}"><b lang="ar" dir="rtl">${D.surahs[n - 1][0]}</b><small dir="ltr">${n}. ${esc(D.surahs[n - 1][1])}</small><small dir="ltr">${xt(11)} ${a} - ${b}</small></button>`).join('')}</div><div class="iqn" dir="ltr">${jz > 1 ? btn('white', 'juz:' + (jz - 1), `${xt(0)} ${jz - 1}`, 'back') : ''}${jz < 30 ? btn('white', 'juz:' + (jz + 1), `${xt(0)} ${jz + 1}`, 'next') : ''}</div>`,
    surah: () => {
        const { n, from, to, j } = sr,
            short = D.quran.findIndex((q) => q[0] == n),
            t = D.surahs[n - 1][1],
            own = mine.has(n),
            has = own || D.recite.files.includes(n),
            me = short < 0 ? null : D.mean[M3()][short],
            J = juzText[j],
            v = short >= 0 ? D.quran[short][3] : Array.isArray(J) ? J.find((p) => p[0] == n)[2] : null,
            L = j ? D.juz[j - 1] : [],
            at = L.findIndex((p) => p[0] == n),
            nx = j ? (L[at + 1] ? [...L[at + 1], j] : D.juz[j] ? [...D.juz[j][0], j + 1] : null) : null,
            ar = (k) => String(k).replace(/\d/g, (d) => '٠١٢٣٤٥٦٧٨٩'[d]);
        return `<div class="top">${icon(j ? 'juz:' + j : 'quran', 'back', 'Back')}<h1>${esc(t)}</h1>${j ? `<span class="pill" dir="ltr">${xt(0)} ${j}</span>` : '<span style="width:54px"></span>'}</div><section class="ayat">${has ? `<div class="follow" dir="ltr"><div id="player"></div><p class="soon" id="fstat" role="status"></p><div class="row" id="frow"></div></div>` : ''}<div lang="ar" dir="rtl">${n == 1 || n == 9 || from > 1 ? '' : `<p class="bas">${D.quran[0][3][0]}</p>`}${v ? `<p class="${v.length > 12 ? 'long' : ''}">${v.map((x, i) => `<span class="ay" data-v="${from + i}" data-do="verse:${from + i}">${x} \u06dd${ar(from + i)}</span>`).join(' ')}</p>` : `<p class="soon" dir="ltr">${J == 'bad' ? xt(7) : xt(6)}</p>`}</div>${has ? (own ? '' : `<p class="soon">${esc(D.recite.by)}</p>`) : `<p class="soon">${esc(QT[code()][1])}</p>`}${D.recite.files.includes(n) ? '' : `<div class="row">${btn('lilac', 'addrec', mt(own ? 7 : 4), '')}</div><p class="soon" id="qmsg" role="status" dir="ltr">${esc(qmsg || mt(5))}</p>`}${me ? `<div class="mean" dir="ltr" lang="${M3()}"><div class="mh"><h2>${esc(mt(2))}</h2>${btn('', 'mean:all', mt(3), 'sound')}</div>${me.map((x, i) => `<button class="mv" data-do="mean:${i}" data-lit="${i}"><i>${i + 1}</i><span>${esc(x)}</span></button>`).join('')}</div>` : ''}</section>${nx ? `<div class="iqn" dir="ltr" style="margin-top:16px">${btn('coral', 'surah:' + nx.join(':'), `${D.surahs[nx[0] - 1][1]} ${nx[1]}`, 'next')}</div>` : ''}`;
    },
});

/* Buttons */
Object.assign(DO, {
    quran: () => go('quran'),
    juz: (j) => {
        jz = +j;
        go('juz');
    },
    surah: (a) => {
        const [n, from, to, j] = a.split(':').map(Number);
        qmsg = '';
        sr = { n, from, to, j };
        fixing = false;
        if (j) jz = j;
        S.quran = [n, from, to, j];
        save();
        if (auN != n) {
            auN = 0;
            au.removeAttribute('src');
        }
        go('surah');
        if (j && !Array.isArray(juzText[j]))
            loadJuz(j)
                .catch(() => {
                    juzText[j] = 'bad';
                })
                .finally(() => {
                    if (screen == 'surah' && sr.j == j && !popup) {
                        draw();
                        if (juzText[j] == 'bad') delete juzText[j];
                    }
                });
    },
    addrec: () => addRec(),
    verse: (v) => verse(+v),
    fix: () => {
        fixing = !fixing;
        status();
    },
    unfix: () => {
        timing[sr.n].fixed = {};
        refit();
    },
    mean: (i) => {
        stopRec();
        if (i == 'all' && seq && talking) return (hush(), light(-1));
        seq = i == 'all';
        const m = D.mean[M3()][D.quran.findIndex((q) => q[0] == sr.n)];
        i == 'all' ? say(m, M3(), light) : say(m[i], M3(), (k) => light(k < 0 ? k : +i));
    },
});
