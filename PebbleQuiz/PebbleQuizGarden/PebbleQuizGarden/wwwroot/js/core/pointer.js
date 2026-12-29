/* The pointer that follows the recitation */

/* ---- the pointer: the matcher in align.js listens to the recitation and times every word, repeats included ---- */
const timing = {};
let fixing = false,
    handsOff = 0,
    shown = -1,
    wordAt = -1,
    hold = false;
const whole = async (n) => {
    const v = [];
    for (let j = 1; j <= 30; j++)
        if (D.juz[j - 1].some((p) => p[0] == n)) {
            const t = await loadJuz(j);
            v.push(...t.find((p) => p[0] == n)[2]);
        }
    return v;
};
/* the matcher runs in a worker; if this browser refuses one, it runs here in small slices */
let eng;
const engine = () =>
    eng ||
    (eng = (async () => {
        const model = await fetch('voice/listener.json').then((r) => r.json());
        let on = () => {};
        const local = () => {
            const M = ALIGN.load(model);
            let cep,
                held = 0;
            return {
                send: async (m) => {
                    if (m.begin) {
                        held = m.n;
                        cep = new Float32Array(Math.ceil(m.seconds * ALIGN.FPS + 8) * ALIGN.DIM);
                        for (let i = 0; i < cep.length; i += ALIGN.DIM) cep[i] = -60;
                    } else if (m.pcm) {
                        const c = ALIGN.cepstra(m.pcm),
                            o = Math.round(m.at * ALIGN.FPS) * ALIGN.DIM;
                        cep.set(o + c.length > cep.length ? c.subarray(0, cep.length - o) : c, o);
                        await new Promise((r) => setTimeout(r));
                        on({ n: m.n, got: 1 });
                    } else if (held != m.n) on({ n: m.n, need: 1 });
                    else {
                        const g = ALIGN.follow(M, cep, m.texts, m.n, m.fixed);
                        let x;
                        while (!(x = g.next()).done) {
                            on({ n: m.n, pct: Math.round(x.value * 100) });
                            await new Promise((r) => setTimeout(r));
                        }
                        on({ n: m.n, out: x.value });
                    }
                },
            };
        };
        let E;
        try {
            const w = new Worker('js/core/follow.js');
            await new Promise((ok, no) => {
                w.onerror = no;
                w.onmessage = (e) => on(e.data);
                w.postMessage({ model });
                w.postMessage({ n: -1, texts: [] });
                on = ok;
                setTimeout(no, 6000);
            });
            w.onerror = () => on({ fail: 1 });
            E = { send: (m) => w.postMessage(m, m.pcm ? [m.pcm.buffer] : []) };
        } catch (e) {
            E = local();
        }
        E.ask = (m) =>
            new Promise((ok, no) => {
                on = (x) => {
                    if (x.fail) no();
                    else if (x.n != m.n) return;
                    else if (x.pct != null) m.show?.(x.pct);
                    else ok(x);
                };
                const { show, ...c } = m;
                E.send(c);
            });
        return E;
    })().catch((e) => {
        eng = null;
        throw e;
    }));
let queue = Promise.resolve();
function findTimes(n, blob, fixed) {
    if (timing[n] && !timing[n].bad && !fixed) return follow(true);
    const old = timing[n]?.t ? timing[n] : null,
        me = (timing[n] = { ...old, pct: 0, bad: 0, fixed: fixed || {} }),
        show = () => {
            if (timing[n] == me && screen == 'surah' && sr.n == n) status();
        };
    show();
    queue = queue.then(async () => {
        if (timing[n] != me) return;
        try {
            if (!fixed) {
                const k = await store('readonly', (o) => o.get('t' + n)).catch(() => null);
                if (k && k.v == 2) {
                    Object.assign(me, k);
                    delete me.pct;
                    return;
                }
            }
            const E = await engine(),
                texts = await whole(n),
                match = () =>
                    E.ask({
                        n,
                        texts,
                        fixed: me.fixed,
                        show: (p) => {
                            me.pct = 60 + Math.round(p * 0.4);
                            show();
                        },
                    });
            let a = await match();
            if (a.need) {
                const u = new Uint8Array(await blob.arrayBuffer()),
                    P = ALIGN.pieces(u) || [[0, u.length, 0, 0]];
                if (!P.total && u.length > 3e7) throw 0;
                E.send({ begin: 1, n, seconds: P.total || au.duration || 3600 });
                for (let i = 0; i < P.length; i++) {
                    if (timing[n] != me || sr.n != n) {
                        delete timing[n];
                        return;
                    }
                    const [f, t, at, lead] = P[i],
                        x = await new OfflineAudioContext(1, 1, ALIGN.RATE).decodeAudioData(u.slice(f, t).buffer);
                    await E.ask({ n, at, pcm: x.getChannelData(0).slice(Math.round(lead * ALIGN.RATE)) });
                    me.pct = Math.round(((i + 1) / P.length) * 60);
                    show();
                }
                a = await match();
            }
            const ev = a.out && a.out.ev;
            if (!ev || ev.length < 3) throw 0;
            me.t = Float32Array.from(ev, (x) => x[0]);
            me.a = Uint16Array.from(ev, (x) => x[1]);
            me.w = Uint16Array.from(ev, (x) => x[2]);
            me.start = [];
            ev.forEach((x) => (me.start[x[1]] ??= x[0]));
            me.v = 2;
            delete me.pct;
            keepTimes(n);
        } catch (e) {
            if (timing[n] == me) {
                delete me.pct;
                if (!me.t) me.bad = 1;
            }
        } finally {
            if (timing[n] == me) {
                follow(true);
                show();
            }
        }
    });
}
const keepTimes = (n) => {
    const { v, t, a, w, start, fixed } = timing[n];
    store('readwrite', (o) => o.put({ v, t, a, w, start, fixed }, 't' + n)).catch(() => {});
};
const status = () => {
    const m = $('#fstat'),
        t = timing[sr.n];
    if (!m) return;
    const ready = t && t.t;
    m.textContent = !t || t.pct != null ? xt(12, t?.pct || 0) : fixing ? xt(15) : t.bad ? xt(13) : '';
    $('#frow').innerHTML = ready
        ? btn(fixing ? 'coral' : 'lilac', 'fix', xt(fixing ? 16 : 14), fixing ? 'tick' : '') +
          (fixing && Object.keys(t.fixed).length ? btn('white', 'unfix', xt(17), 'again') : '')
        : '';
    $('.ayat').classList.toggle('fixing', fixing);
    wordAt = -1;
    follow();
};
/* the last word that had started at a time; -1 before the first */
const eventAt = (t, x) => {
    let a = 0,
        b = t.t.length;
    while (a < b) {
        const m = (a + b) >> 1;
        if (t.t[m] <= x + 0.06) a = m + 1;
        else b = m;
    }
    return a - 1;
};
function follow(reset) {
    const t = timing[sr.n],
        box = $('.ayat');
    if (!box || screen != 'surah') return;
    if (reset) {
        shown = wordAt = -1;
        $('#ptr')?.remove();
        box.querySelectorAll('.ay.on').forEach((e) => {
            e.classList.remove('on');
            e.textContent = e.textContent;
        });
    }
    if (!t?.t || auN != sr.n || (au.paused && !au.currentTime)) return;
    const x = au.currentTime,
        n = eventAt(t, x),
        k = n < 0 ? -1 : t.a[n],
        v = k + 1;
    if (k != shown) {
        box.querySelectorAll('.ay.on').forEach((e) => {
            e.classList.remove('on');
            e.textContent = e.textContent;
        });
        shown = k;
        wordAt = -1;
        if (k >= 0 && (v < sr.from || v > sr.to)) {
            $('#ptr')?.remove();
            if (!au.paused && v == sr.to + 1) {
                const L = D.juz[sr.j] || [],
                    nx = L.find((p) => p[0] == sr.n);
                if (nx) {
                    hold = true;
                    DO.surah([...nx, sr.j + 1].join(':'));
                    hold = false;
                }
            }
            return;
        }
        const e = box.querySelector(`.ay[data-v="${v}"]`);
        if (!e) {
            $('#ptr')?.remove();
            return;
        }
        e.classList.add('on');
        e.innerHTML = e.textContent
            .split(' ')
            .map((w) => `<span class="w">${w}</span>`)
            .join(' ');
    }
    if (k < 0) return;
    const e = box.querySelector('.ay.on');
    if (!e) return;
    const W = [...e.children],
        i = Math.min(t.w[n], W.length - 1);
    if (i == wordAt) return;
    W.forEach((w) => w.classList.remove('on'));
    W[i].classList.add('on');
    wordAt = i;
    let p = $('#ptr');
    if (!p) {
        p = document.createElement('div');
        p.id = 'ptr';
        p.setAttribute('aria-hidden', 'true');
        p.innerHTML = g('point');
        box.append(p);
    }
    const q = W[i].getBoundingClientRect(),
        o = box.getBoundingClientRect(),
        y = q.bottom - o.top - q.height * 0.16;
    p.style.transform = `translate(${q.left + q.width / 2 - o.left}px,${y}px)`;
    if (!au.paused && performance.now() > handsOff) {
        const z = ui.getBoundingClientRect(),
            top = ($('.follow')?.offsetHeight || 0) + z.top;
        if (q.top < top + 10 || q.bottom > z.bottom - 70)
            ui.scrollBy({ top: q.top - top - (z.bottom - top) * 0.25, behavior: still ? 'auto' : 'smooth' });
    }
}
const tick = () => {
    if (au.paused || screen != 'surah') return;
    follow();
    requestAnimationFrame(tick);
};
au.addEventListener('playing', () => requestAnimationFrame(tick));
au.addEventListener('seeked', () => follow());
au.addEventListener('play', () => {
    const t = timing[sr.n];
    if (t?.t && sr.from > 1 && au.currentTime < 1 && t.start[sr.from - 1]) au.currentTime = t.start[sr.from - 1];
});
for (const e of ['wheel', 'touchmove']) ui.addEventListener(e, () => (handsOff = performance.now() + 4000), { passive: true });
addEventListener('resize', () => {
    wordAt = -1;
    setTimeout(follow, 150);
});
/* pressing a verse plays from it; while correcting, it tells the pointer that this verse starts now */
async function verse(v) {
    const t = timing[sr.n];
    if (!t?.t || auN != sr.n) return;
    const k = v - 1;
    if (!fixing && t.start[k] == null) return;
    if (!fixing || au.paused) {
        au.currentTime = Math.max(0, t.start[k] - 0.05);
        handsOff = 0;
        return au.play().catch(() => {});
    }
    const x = Math.max(0, au.currentTime - 0.15);
    for (const j in t.fixed) if (+j != k && +j < k != t.fixed[j] < x) delete t.fixed[j];
    t.fixed[k] = +x.toFixed(2);
    await refit();
}
async function refit() {
    const n = sr.n,
        b = held.get(n) || (mine.has(n) ? await store('readonly', (o) => o.get(n)) : await fetch(`quran/${n}.mp3`).then((r) => r.blob()));
    findTimes(n, b instanceof Blob ? b : new Blob([b]), { ...timing[n].fixed });
}

/* puts the player on the surah page; the same player element is kept while the page redraws */
async function player() {
    const box = $('#player'),
        n = sr.n;
    if (!box) return;
    box.append(au);
    status();
    if (auN == n) return follow(true);
    auN = n;
    au.removeAttribute('src');
    try {
        let b =
            held.get(n) ||
            (mine.has(n)
                ? await store('readonly', (o) => o.get(n))
                : await fetch(`quran/${n}.mp3`).then((r) => {
                      if (!r.ok) throw 0;
                      return r.blob();
                  }));
        if (auN != n) return;
        if (!(b instanceof Blob)) b = new Blob([b], { type: 'audio/mpeg' });
        findTimes(n, b);
        if (au.dataset.u) URL.revokeObjectURL(au.dataset.u);
        au.src = au.dataset.u = URL.createObjectURL(b);
    } catch (e) {
        auN = 0;
    }
}
