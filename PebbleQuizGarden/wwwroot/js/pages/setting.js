/* Pages/Setting: sound, voice, timer, start over and about */

/* Screens */
Object.assign(V, {
    settings: () =>
        `<div class="top">${icon('title', 'back', 'Back')}<h1>${esc(T('settings'))}</h1><span style="width:54px"></span></div><div class="set">${[
            ['music', 'music', ''],
            ['sounds', 'sounds', ''],
            ['read', 'read', voice(code()) ? '' : T('note.voice')],
            ['timer', 'timer', F('note.timer', 25)],
        ]
            .map(
                (r) =>
                    `<button class="rw" role="switch" aria-checked="${!!S[r[0]]}" data-do="flip:${r[0]}"><span>${esc(T(r[1]))}</span>${r[2] ? `<small>${esc(r[2])}</small>` : ''}<span class="sw"></span></button>`,
            )
            .join(
                '',
            )}${{ en: 1, ms: 1, jawi: 1 }[code()] || (code() == 'ta' && device('ta')) ? `<div class="rw"><span>${{ en: 'Voice', ms: 'Suara', jawi: 'سوارا', ta: 'குரல்' }[code()]}</span><span class="vs">${[0, 1].map((i) => `<button class="b ${!!S.second?.[two(code())] == !!i ? 'coral' : 'white'}" data-do="voice:${i}" aria-pressed="${!!S.second?.[two(code())] == !!i}">${i + 1}</button>`).join('')}</span></div>` : ''}<div class="row">${btn('lilac', 'grown', T('startover'), 'again')}${btn('lilac', 'lang', T('language'), 'globe')}${btn('lilac', 'about', T('about'))}</div></div>`,
});

/* Pop-ups */
Object.assign(P, {
    grown: () => {
        const a = between(6, 9),
            b = between(12, 18),
            r = a * b;
        return `<div class="box"><h2>${esc(T('grown'))}</h2><p>${esc(T('ask'))}</p><h2>${mx(F('whatis', `${a} × ${b}`))}</h2><div class="row" style="margin:14px 0 26px">${shuffle(
            [r, r + a, r - a, r + 10],
        )
            .map((v) => btn('white', v == r ? 'erase' : 'grown', String(v)))
            .join('')}</div>${btn('lilac', 'shut', T('cancel'))}</div>`;
    },
    erase: () => ask('erase.q', 'erase.note', 'keepthem', 'erase', 'wipe'),
    about: () =>
        `<div class="box" style="text-align:start"><h2>${esc(T('title1'))} ${esc(T('title2'))}</h2><p style="color:var(--ink)">${esc(T('about1'))}</p><p style="font-size:16px" lang="en" dir="ltr">Browser preview of the Windows game. Pictures: Noto Emoji by Google, Apache License 2.0. Lettering: Fredoka, Mali, Baloo 2, Baloo Thambi 2, Baloo Bhaijaan 2, Noto Naskh Arabic, Amiri Quran and Noto Sans SC, SIL Open Font License. Voices are computer voices: English, Chinese and Tamil by Kokoro (Apache 2.0), Malay, Indonesian, Hindi and Arabic by Supertonic 3 (Open RAIL-M), the second Malay voice by Kapas TTS (MIT). Quran text: The Noble Qur'an Encyclopedia, quranenc.com. The short meanings and the Iqra lessons were written for this game and need checking by a religious teacher.</p><div class="row">${btn('', 'shut', T('close'))}</div></div>`,
});

/* Buttons */
Object.assign(DO, {
    voice: (i) => {
        S.second = { ...S.second, [two(code())]: +i };
        save();
        draw();
        say([list('praise')[0], F('n.count', list('things')[0]), list('praise')[1]], code());
    },
    settings: () => go('settings'),
    grown: () => open('grown'),
    erase: () => open('erase'),
    about: () => open('about'),
    wipe: () => {
        S.stars = {};
        S.best = {};
        save();
        popup = null;
        draw();
    },
    flip: (k) => {
        S[k] = S[k] ? 0 : 1;
        save();
        music();
        if (!S.read) hush();
        draw();
        ui.querySelector(`[data-do="flip:${k}"]`).focus({ preventScroll: true });
    },
});
