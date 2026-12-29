/* Pages/Quiz: topics, levels, questions and result */

const ART = [
    '<ellipse cx="45" cy="78" rx="40" ry="9" fill="#5b3a4b"/><ellipse cx="45" cy="58" rx="13" ry="20" transform="rotate(-20 45 58)" fill="#a8693b"/>',
    '<ellipse cx="45" cy="78" rx="40" ry="9" fill="#5b3a4b"/><path d="M45 76V44" stroke="#1c6f3e" stroke-width="6"/><path d="M45 46C36 26 18 24 8 28c4 16 20 22 37 18zM45 46c9-20 27-22 37-18-4 16-20 22-37 18z" fill="#43b96f"/>',
    '<ellipse cx="45" cy="78" rx="40" ry="9" fill="#5b3a4b"/><path d="M45 76V34" stroke="#1c6f3e" stroke-width="6"/><path d="M45 66C38 52 24 52 16 54c4 12 16 16 29 12zM45 62c7-14 21-14 29-12-4 12-16 16-29 12z" fill="#43b96f"/><g fill="#ff6fa5"><circle cx="45" cy="12" r="12"/><circle cx="60" cy="23" r="12"/><circle cx="54" cy="40" r="12"/><circle cx="36" cy="40" r="12"/><circle cx="30" cy="23" r="12"/></g><circle cx="45" cy="28" r="9" fill="#ffe27a"/>',
];

/* Screens */
Object.assign(V, {
    topics: () =>
        `<div class="top">${icon('title', 'back', 'Back')}<h1>${esc(T('pick'))}</h1><span class="pill" style="color:var(--sund)">${g('star').replace('<svg', '<svg width="24"')}<span style="color:var(--ink)">${total()}</span></span></div><div class="packs"><button class="b sun baby" data-do="abc:0">${pic('teddy-bear')}<span>A B C</span><small>${esc(F('ages', 0, 1))}</small></button><button class="b white baby" data-do="count:1">${pic('duck')}<span>${N123}</span><small>${esc(F('ages', 2, 3))}</small></button>${TOPICS.map((t, i) => `<button class="pk" style="--c:${t[2]};--d:${t[3]};animation-delay:${i * 0.03}s" data-do="level:${i}"><i>${pic(t[1])}</i>${esc(T(t[0]))}${stars(starsOf(t[0]), 9)}</button>`).join('')}</div>`,
    quiz: () => {
        const t = Q.t,
            q = Q.q[Q.n],
            pics = q.o[0][0] == ':',
            done = Q.done,
            small = q.o.every((o) => o.length <= 5),
            l = t[0] == 'words' ? 'en' : code(),
            ok = Q.res[Q.n];
        return `<div class="top hud" style="--c:${t[2]}">${icon('stop', 'close', 'Close')}<span class="pill t">${pic(t[1])}${esc(T(t[0]))} ${mx(F('of', Q.n + 1, 10))}</span><span class="pill">${esc(F('score', Q.score))}</span>${Q.row > 1 ? `<span class="pill" style="background:none;padding:0"><span style="color:var(--sun);width:26px">${g('star')}</span>${esc(F('row', Q.row))}</span>` : ''}<span class="r">${btn('sun', 'hint', String(Q.hints), 'bulb', (done || Q.gone.length || !Q.hints ? 'disabled style="opacity:.5"' : '') + ' aria-label="Hint"')}${voice(l) ? icon('read', 'sound', 'Read aloud') : ''}</span></div>
  <section class="quiz" style="--c:${t[2]}" ${t[0] == 'words' ? 'lang="en" dir="ltr"' : ''}><div class="card">${
      done
          ? `<div class="fb"><b style="color:${ok ? 'var(--leafd)' : '#9a5c00'}"><bdi>${esc(Q.praise)}</bdi></b><span>${ok || pics ? '' : `<bdi>${esc(F('answer', q.o[q.right]))}</bdi> `}${mx(q.f)}</span></div><div class="side">${ok ? `<span dir="ltr">+${Q.last}</span>` : '<span></span>'}${btn('coral', 'next', T(Q.n == 9 ? 'finish' : 'next'), 'next')}</div>`
          : `${q.many ? `<div class="many" style="font-size:${q.many > 10 ? 44 : q.many > 5 ? 58 : 72}px">${pic(q.pic).repeat(q.many)}</div>` : q.pic ? `<span class="big">${pic(q.pic)}</span>` : ''}<div class="ask">${mx(q.p)}</div>${S.timer ? '<div class="time"><i id="bar"></i></div>' : ''}`
  }</div>
  <div class="ans ${pics ? 'p' : ''}">${q.o
      .map(
          (o, i) =>
              `<button class="a ${small ? 'n' : ''} ${done && i == q.right ? 'ok' : done && i == Q.chose ? 'bad' : done || Q.gone.includes(i) ? 'gone' : ''}" ${done || Q.gone.includes(i) ? 'disabled' : ''} data-do="answer:${i}" ${
                  pics
                      ? `aria-label="${i + 1}: ${o
                            .slice(1)
                            .replace(/^[sc]-/, '')
                            .replace(/-/g, ' ')}"`
                      : ''
              }><span class="no">${done && i == q.right ? g('tick') : done && i == Q.chose ? g('close') : i + 1}</span>${pics ? pic(o.slice(1)) : mx(o)}</button>`,
      )
      .join('')}</div></section>`;
    },
    result: () => {
        const n = Q.res.filter(Boolean).length,
            s = Q.stars,
            up = Q.l < 3 && s >= 2;
        return `<div class="top">${icon('topics', 'back', 'Back')}</div><section class="res"><div class="s">${[0, 1, 2].map((i) => `<svg viewBox="0 0 24 24" class="${i < s ? 'on' : ''}" style="animation-delay:${0.3 + i * 0.35}s">${G.star}</svg>`).join('')}</div><h1>${esc(T('msg' + (n == 10 ? 4 : s)))}</h1><p>${esc(F('right', n, 10))}</p><p>${esc(F('score', Q.score))}${Q.top > 1 ? ' &nbsp; ' + esc(F('run', Q.top)) : ''}</p><p>${Q.isBest ? `<span class="best">${esc(T('best.new'))}</span>` : esc(F('best', S.best[Q.t[0] + Q.l] || 0))}</p><div class="row">${btn('sun', 'start:' + Q.l, T('again'), 'again')}${up ? btn('coral', 'start:' + (Q.l + 1), F('try', T('lv' + (Q.l + 1))), 'next') : btn('coral', 'topics', T('more'), 'next')}</div></section>`;
    },
});

/* Pop-ups */
Object.assign(P, {
    level: (i) => {
        const t = TOPICS[i];
        return `<div class="box wide"><h2><span style="font-size:1.3em;vertical-align:middle">${pic(t[1])}</span> ${esc(F('choose', T(t[0])))}</h2><div class="lv">${[1, 2, 3].map((l) => `<button class="b" data-do="start:${l}"><svg class="art" viewBox="0 0 90 90">${ART[l - 1]}</svg>${esc(T('lv' + l))}<small>${esc(F('ages', l * 2 + 2, l * 2 + 3))}</small>${stars(S.stars[t[0] + l] || 0, 3)}</button>`).join('')}</div><div class="row" style="margin-top:26px">${btn('lilac', 'shut', T('close'))}</div></div>`;
    },
    stop: () => ask('stop.q', 'stop.note', 'keep', 'stop', 'topics'),
    won: () =>
        `<div class="box"><h2>${esc(T('won'))}</h2><div style="font-size:min(44vw,180px);line-height:1;animation:pop .5s">${pic(STICKERS[stickers() - 1])}</div><p></p>${btn('coral', 'shut', T('hooray'))}</div>`,
});

/* Buttons */
Object.assign(DO, {
    topics: () => go('topics'),
    level: (i) => {
        arg = +i;
        open('level', +i);
    },
    start: (l) => {
        Q = { t: TOPICS[arg], l: +l, n: 0, score: 0, row: 0, top: 0, hints: 3, res: [], gone: [], plants: [] };
        Q.q = round(Q.t[0], Q.l);
        popup = null;
        screen = 'quiz';
        warm(Q.t[0] == 'words' ? 'en' : code(), 'num', ...(/^(count|sums)$/.test(Q.t[0]) ? [] : [Q.t[0]]));
        ui.scrollTop = 0;
        scene();
        ask1();
    },
    answer: (i) => answer(+i),
    read: () => readQ(),
    hint: () => {
        if (Q.done || Q.gone.length || !Q.hints) return;
        Q.hints--;
        play('hint');
        Q.gone = shuffle([0, 1, 2, 3].filter((i) => i != Q.q[Q.n].right)).slice(0, 2);
        draw();
    },
    next: () => {
        if (!Q.done) return;
        if (Q.n < 9) {
            Q.n++;
            ask1();
            return;
        }
        const n = Q.res.filter(Boolean).length,
            k = Q.t[0] + Q.l,
            before = stickers();
        Q.stars = n >= 9 ? 3 : n >= 7 ? 2 : n >= 4 ? 1 : 0;
        Q.isBest = Q.score > (S.best[k] || 0);
        if (Q.isBest) S.best[k] = Q.score;
        S.stars[k] = Math.max(S.stars[k] || 0, Q.stars);
        save();
        go('result');
        snail.mood = 'happy';
        if (S.read) say([T('msg' + (n == 10 ? 4 : Q.stars)), F('right', n, 10)], code());
        const me = Q;
        for (let i = 0; i < Q.stars; i++) setTimeout(() => screen == 'result' && Q == me && play('star'), 350 + i * 350);
        setTimeout(
            () => {
                if (screen != 'result' || Q != me) return;
                if (me.stars > 1) {
                    play('cheer');
                    rain();
                }
                if (stickers() > before)
                    setTimeout(() => {
                        if (screen == 'result' && Q == me && !popup) {
                            open('won');
                            play('cheer');
                        }
                    }, 900);
            },
            500 + Q.stars * 350,
        );
    },
    stop: () => {
        hush();
        popup ? go('topics') : open('stop');
    },
});

function readQ() {
    const q = Q.q[Q.n],
        en = Q.t[0] == 'words',
        l = en ? 'en' : code(),
        pics = q.o[0][0] == ':',
        calc = /^(count|sums)$/.test(Q.t[0]),
        right = q.o[q.right];
    if (Q.done)
        return say(
            en && code() != 'en'
                ? [pics ? '' : right, q.f]
                : [
                      Q.praise,
                      ...(pics
                          ? []
                          : T('answer')
                                .split('{0}')
                                .flatMap((x, i) => (i ? [right, x] : [x]))
                                .filter((x) => norm(x))),
                      calc ? '' : q.f,
                  ],
            l,
        );
    if (q.p.startsWith('How do you spell this')) return say(`How do you spell ${right}?`, l);
    say([q.p, ...(!pics && !q.p.startsWith('Which word matches') && /[\p{L}\p{N}]/u.test(right[0]) ? q.o : [])], l);
}

function ask1() {
    Q.done = 0;
    Q.gone = [];
    Q.chose = -1;
    Q.t0 = performance.now();
    Q.left = 25;
    draw();
    snail.go(slot(Q.n) - snail.w * 0.62);
    snail.mood = '';
    if (S.read) readQ();
}

function answer(i) {
    if (Q.done || Q.gone.includes(i) || (i >= 0 && performance.now() - Q.t0 < 250)) return;
    const q = Q.q[Q.n],
        ok = i == q.right;
    const el = i >= 0 && ui.querySelectorAll('.a')[i].getBoundingClientRect();
    Q.done = 1;
    Q.chose = i;
    Q.res[Q.n] = ok;
    if (ok) {
        Q.row++;
        Q.top = Math.max(Q.top, Q.row);
        Q.last = 100 + Math.min(Q.row - 1, 5) * 10;
        Q.score += Q.last;
    } else Q.row = 0;
    const l = list(ok ? 'praise' : 'kind');
    Q.praise = i < 0 ? T('timeup') : l[rnd(l.length)];
    play(ok ? 'right' : 'wrong');
    if (ok && el) burst(el.x + el.width / 2, el.y + el.height / 2, 28, 330);
    snail.mood = ok ? 'happy' : 'oops';
    if (ok) snail.hop = 1;
    Q.plants.push({ n: Q.n, ok, at: performance.now() });
    draw();
    if (kb) ui.querySelector('[data-do=next]')?.focus();
    if (S.read) readQ();
    else hush();
}
