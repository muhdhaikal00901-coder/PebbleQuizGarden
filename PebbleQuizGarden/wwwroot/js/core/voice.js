/* Reading aloud */

/* ---- reading aloud: recorded clips first, the device's own voice where there are none ---- */
/* Malay and English have two recorded voices, and Tamil can use the device's own voice as its second; S.second holds the languages that use the second one */
const two = (l) => (l == 'jawi' ? 'ms' : l),
    VL = {
        get en() {
            return S.second?.en ? 'enb' : 'en';
        },
        get ms() {
            return S.second?.ms ? 'msb' : 'ms';
        },
        get jawi() {
            return VL.ms;
        },
        id: 'id',
        zh: 'zh',
        hi: 'hi',
        ta: 'ta',
        ar: 'ar',
    },
    vox = {},
    clipsOf = {};
let turn = 0,
    now = [],
    talking = false;
const synth = window.speechSynthesis,
    device = (l) => {
        try {
            return synth?.getVoices().find((v) => v.lang.toLowerCase().startsWith(l)) || null;
        } catch (e) {
            return null;
        }
    },
    voice = (l) => VL[l] || device(l);
if (synth)
    synth.onvoiceschanged = () => {
        if (/^(quiz|abc|count|cards|hij|settings)$/.test(screen) && !VL[code()] && !popup) draw();
    };
const hush = () => {
    turn++;
    for (const s of now)
        try {
            s.stop();
        } catch (e) {}
    now = [];
    talking = false;
    music();
    try {
        synth?.cancel();
    } catch (e) {}
};
const norm = (s) =>
    s
        .replace(/\u200b/g, '')
        .replace(/\u00a0/g, ' ')
        .replace(/___/g, 'blank')
        .replace(/\s+/g, ' ')
        .replace(/^[^\p{L}\p{N}]+/u, '')
        .replace(/[^\p{L}\p{N}\p{M}]+$/u, '');
function clean(s) {
    const w = list('say');
    return s
        .replace(/___/g, 'blank')
        .replace(' = ?', ` ${w[4]} ${w[5]}?`)
        .replace(' ? = ', ` ${w[5]} ${w[4]} `)
        .replace(' + ', ` ${w[0]} `)
        .replace(' +', ` ${w[0]}`)
        .replace(' − ', ` ${w[1]} `)
        .replace(' × ', ` ${w[2]} `)
        .replace(' ÷ ', ` ${w[3]} `)
        .replace(' = ', ` ${w[4]} `)
        .replace(/\u200b/g, '');
}
/* Jawi is Malay in another script, so each Jawi text points at the Malay clip */
let jm;
const jawiMap = () => {
    if (jm) return jm;
    jm = new Map();
    const put = (j, m) => {
            j = norm(j);
            if (j && !jm.has(j)) jm.set(j, norm(m));
        },
        J = D.ui.jawi,
        M = D.ui.ms;
    for (const k in M) {
        const a = J[k].split('|'),
            b = M[k].split('|');
        a.forEach((x, i) => {
            put(x, b[i]);
            const p = x.split(/\{\d\}/),
                q = b[i].split(/\{\d\}/);
            p.forEach((y, n) => put(y, q[n]));
        });
    }
    const a = J.say.split('|'),
        b = M.say.split('|');
    put(a[4] + ' ' + a[5], b[4] + ' ' + b[5]);
    put(a[5] + ' ' + a[4], b[5] + ' ' + b[4]);
    J.things.split('|').forEach((x, i) => put(J['n.count'].replace('{0}', x), M['n.count'].replace('{0}', M.things.split('|')[i])));
    for (const t in M && D.clips.jawi)
        D.clips.jawi[t].forEach((x, i) => {
            for (let n = 1; n < 8; n++) if (n != 2) put(x[n], D.clips.ms[t][i][n]);
        });
    for (const w in WEE) WEE[w].jawi.split('|').forEach((x, i) => put(x, WEE[w].ms.split('|')[i]));
    return jm;
};
const index = (l) =>
    vox[l] ||
    (vox[l] = fetch(`voice/${l}.json`)
        .then((r) => {
            if (!r.ok) throw 0;
            return r.json();
        })
        .then((j) => {
            const m = new Map();
            for (const p in j) {
                let at = 0;
                for (const [k, n] of j[p]) {
                    m.set(k, [p, at, n]);
                    at += n;
                }
            }
            return m;
        })
        .catch((e) => {
            delete vox[l];
            throw e;
        }));
const pack = (l, p) => {
    const k = l + '-' + p;
    return (
        clipsOf[k] ||
        (clipsOf[k] = fetch(`voice/${k}.mp3`)
            .then((r) => {
                if (!r.ok) throw 0;
                return r.arrayBuffer();
            })
            .catch((e) => {
                delete clipsOf[k];
                throw e;
            }))
    );
};
const warm = (l, ...p) => {
    const v = VL[l];
    if (v && S.read)
        index(v)
            .then(() => p.forEach((x) => pack(v, x).catch(() => {})))
            .catch(() => {});
};
/* finds the clips for one text: the whole text, or its numbers and the longest known runs of words between them */
function find(m, l, s) {
    const key = (k) => (l == 'jawi' ? (m.has(k) ? k : jawiMap().get(k)) : k),
        has = (k) => {
            const x = key(k);
            return x && m.has(x) ? x : null;
        },
        k = norm(s);
    if (!k) return [];
    if (has(k)) return [has(k)];
    const o = [];
    for (const f of s.split(/(\d+)/)) {
        const w = norm(f).split(' ').filter(Boolean);
        let i = 0;
        while (i < w.length) {
            let j = w.length,
                h;
            for (; j > i; j--) if ((h = has(norm(w.slice(i, j).join(' '))))) break;
            if (!h) {
                if (norm(w[i])) {
                    return null;
                }
                i++;
                continue;
            }
            o.push(h);
            i = j;
        }
    }
    return o;
}
function speak(s, l) {
    const v = device(l);
    if (!v || !s) return;
    try {
        const u = new SpeechSynthesisUtterance(s);
        u.voice = v;
        u.lang = v.lang;
        u.rate = 0.92;
        synth.speak(u);
    } catch (e) {}
}
async function say(parts, l, at0) {
    hush();
    const me = turn,
        v = VL[l];
    parts = [parts].flat().filter(Boolean);
    if (!parts.length) return;
    const own = () => speak(clean(parts.map((p) => (/[.!?।؟。！？]$/.test(p.trim()) ? p : p + '.')).join(' ')), l);
    if (!v || (l == 'ta' && S.second?.ta && device('ta')) || !ac) return own();
    try {
        const m = await index(v);
        if (me != turn) return;
        const k = [];
        for (const [pi, p] of parts.entries()) {
            const f = find(m, l, clean(p));
            if (f) k.push(-1 - pi, ...f, 0);
            else if (device(l)) return own();
        }
        if (!k.length) return;
        talking = true;
        music();
        let at = 0;
        for (const x of k) {
            if (!x) {
                at += at0 ? 0.4 : 0.22;
                continue;
            }
            if (x < 0) {
                if (at0) {
                    const w = Math.max(0, at - ac.currentTime) * 1000,
                        i = -1 - x;
                    setTimeout(() => me == turn && at0(i), w);
                }
                continue;
            }
            const [p, o, n] = m.get(x),
                b = await pack(v, p);
            if (me != turn) return;
            const d = await ac.decodeAudioData(b.slice(o, o + n));
            if (me != turn) return;
            const s = ac.createBufferSource();
            s.buffer = d;
            s.connect(ac.destination);
            at = Math.max(at, ac.currentTime + 0.03);
            s.start(at);
            at += d.duration - 0.05;
            now.push(s);
            while (now.length > 6) now.shift();
            if (at - ac.currentTime > 4) await new Promise((r) => setTimeout(r, (at - ac.currentTime - 3) * 1000));
            if (me != turn) return;
        }
        setTimeout(
            () => {
                if (me == turn) {
                    talking = false;
                    music();
                    at0?.(-1);
                }
            },
            Math.max(0, at - ac.currentTime) * 1000,
        );
    } catch (e) {
        if (me == turn) {
            talking = false;
            music();
            own();
        }
    }
}
