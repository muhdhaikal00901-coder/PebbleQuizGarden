/* Follows a recitation word by word, on the device. The Quran text is turned into its letter sounds, the audio into sound
   features, and the best match between the two gives the time of every word, repeats included.
   Used by the page for cutting MP3 files (ALIGN.pieces) and by the worker (follow.js) for the matching. */
(function (root) {
    const RATE = 16000,
        HOP = 320,
        WIN = 512,
        DIM = 13,
        FPS = RATE / HOP;
    /* ---- text to sounds ---- */
    const L = {
        ب: 'b',
        ت: 't',
        ث: 'th',
        ج: 'j',
        ح: 'H',
        خ: 'kh',
        د: 'd',
        ذ: 'dh',
        ر: 'r',
        ز: 'z',
        س: 's',
        ش: 'sh',
        ص: 'S',
        ض: 'D',
        ط: 'T',
        ظ: 'Z',
        ع: 'E',
        غ: 'gh',
        ف: 'f',
        ق: 'q',
        ك: 'k',
        ل: 'l',
        م: 'm',
        ن: 'n',
        ه: 'h',
        و: 'w',
        ي: 'y',
        ى: 'y',
        ء: '?',
        أ: '?',
        إ: '?',
        ؤ: '?',
        ئ: '?',
        آ: '?',
        ة: 't',
        ا: '',
        ٱ: '',
        ـ: '',
        ۥ: '',
        ۦ: '',
        'ۧ': '',
        'ۨ': 'n',
    };
    const NAME = {
        ا: '? a l i f',
        ل: 'l A m',
        م: 'm I m',
        ص: 'S A d',
        ر: 'r A',
        ك: 'k A f',
        ه: 'h A',
        ي: 'y A',
        ى: 'y A',
        ع: 'E a y n',
        ط: 'T A',
        س: 's I n',
        ح: 'H A',
        ق: 'q A f',
        ن: 'n U n',
    };
    const has = (m, ...c) => c.some((x) => m.includes(x));
    function sounds(word, first, last) {
        const cl = [];
        for (const c of word) {
            if (c in L) cl.push([c, '']);
            else if (cl.length && /[\u064b-\u0655\u0670\u06d6-\u06ed\u08f0-\u08f2\u0656\u0657\u065e]/.test(c)) cl[cl.length - 1][1] += c;
        }
        if (!cl.length) return [];
        const all = cl.map((c) => c[1]).join('');
        if (first && !/[\u064b-\u0650\u0652\u06e1\u08f0-\u08f2\u0651]/.test(all) && cl.every((c) => c[0] in NAME))
            return cl.flatMap((c) => NAME[c[0]].split(' '));
        const o = [];
        let v = ''; /* v: the vowel just said */
        cl.forEach(([c, m], i) => {
            const end = last && i == cl.length - 1,
                fin = last && cl.slice(i + 1).every((x) => (x[0] == 'ا' && !x[1]) || (x[0] == 'ى' && !x[1]));
            const a = has(m, '\u064e'),
                k = has(m, '\u0650'),
                u = has(m, '\u064f'),
                an = has(m, '\u064b', '\u08f0', '\u0657'),
                kn = has(m, '\u064d', '\u08f2', '\u0656'),
                un = has(m, '\u064c', '\u08f1', '\u065e'),
                su = has(m, '\u06e1', '\u0652'),
                sh = has(m, '\u0651'),
                dg = has(m, '\u0670'),
                hz = has(m, '\u0654', '\u0655'),
                meem = has(m, '\u06e2', '\u06ed'),
                any = a || k || u || an || kn || un;
            if (has(m, '\u06df', '\u06e0') && !any) return;
            if (c == 'ٱ') {
                if (first && i == 0) {
                    o.push('?', cl[1] && cl[1][0] == 'ل' ? 'a' : 'i');
                    v = 'a';
                }
                return;
            }
            if (c == 'ۥ' || c == 'ۦ' || c == 'ۧ') {
                const V = c == 'ۥ' ? 'U' : 'I';
                if (o.length && /^[iu]$/.test(o[o.length - 1])) o.pop();
                o.push(V);
                v = '';
                return;
            }
            if ((c == 'ا' || c == 'ـ' || c == 'و' || c == 'ى' || c == 'ي') && !any && !su && !sh && !hz) {
                if (dg) {
                    if (o[o.length - 1] == 'a') o.pop();
                    if (o[o.length - 1] != 'A') o.push('A');
                    v = '';
                    return;
                }
                const V =
                    (c == 'ا' || c == 'ى') && v == 'a' ? 'A' : c == 'و' && v == 'u' ? 'U' : (c == 'ي' || c == 'ى') && v == 'i' ? 'I' : '';
                if (V) {
                    o.pop();
                    o.push(V);
                }
                v = '';
                return;
            }
            let p = hz ? '?' : L[c];
            if (c == 'ة' && end) p = 'h';
            if (!p && !any) {
                v = '';
                return;
            }
            if (!any && !su && !sh && !dg && p && p != 'n' && p != 'm' && p != '?' && !end && c != 'ۨ') {
                v = '';
                return;
            }
            if (meem && p == 'n' && !any) p = 'm';
            if (p) {
                o.push(p);
                if (sh) o.push(p);
            }
            v = '';
            if (a || k || u) {
                if (!fin || (cl.length > i + 1 && (a || k || u) && cl[i + 1] && cl[i + 1][0] != ''))
                    if (!end) {
                        v = a ? 'a' : k ? 'i' : 'u';
                        o.push(v);
                    }
            }
            if (dg) {
                if (o[o.length - 1] == 'a') o.pop();
                o.push('A');
                v = '';
            }
            if (an || kn || un) {
                if (fin) {
                    if (an && c != 'ة') o.push('A');
                } else o.push(an ? 'a' : kn ? 'i' : 'u', meem ? 'm' : 'n');
                v = '';
            }
        });
        return o;
    }
    /* a verse -> its shown words, each with its sounds */
    function verse(t) {
        const w = t.split(' ').filter(Boolean),
            real = w.map((x, i) => (/[\u0621-\u064a\u0671]/.test(x) ? i : -1)).filter((i) => i >= 0);
        return w.map((x, i) => sounds(x, i == real[0], i == real[real.length - 1]));
    }
    const ISTI = 'أَعُوذُ بِٱللَّهِ مِنَ ٱلشَّيۡطَٰنِ ٱلرَّجِيمِ',
        BASM = 'بِسۡمِ ٱللَّهِ ٱلرَّحۡمَٰنِ ٱلرَّحِيمِ';
    /* ---- audio to features: 13 mel cepstra every 20 ms ---- */
    const NB = 24,
        cosT = new Float32Array(WIN / 2),
        sinT = new Float32Array(WIN / 2),
        win = new Float32Array(WIN),
        rev = new Uint16Array(WIN);
    for (let i = 0; i < WIN / 2; i++) {
        cosT[i] = Math.cos((2 * Math.PI * i) / WIN);
        sinT[i] = Math.sin((2 * Math.PI * i) / WIN);
    }
    for (let i = 0; i < WIN; i++) {
        win[i] = 0.54 - 0.46 * Math.cos((2 * Math.PI * i) / (WIN - 1));
        let r = 0;
        for (let b = 0; b < 9; b++) r |= ((i >> b) & 1) << (8 - b);
        rev[i] = r;
    }
    const mel = (f) => 1127 * Math.log(1 + f / 700),
        imel = (m) => 700 * (Math.exp(m / 1127) - 1),
        edge = Array.from({ length: NB + 2 }, (_, i) => (imel(mel(100) + ((mel(5200) - mel(100)) * i) / (NB + 1)) * WIN) / RATE),
        dct = [];
    for (let k = 0; k < DIM; k++)
        dct.push(Float32Array.from({ length: NB }, (_, b) => Math.cos((Math.PI * k * (b + 0.5)) / NB) * Math.sqrt((k ? 2 : 1) / NB)));
    const fb = [];
    for (let b = 0; b < NB; b++) {
        const [l, c, r] = [edge[b], edge[b + 1], edge[b + 2]],
            w = [];
        for (let i = Math.ceil(l); i <= Math.floor(r); i++) w.push(i, i < c ? (i - l) / (c - l) : (r - i) / (r - c));
        fb.push(w);
    }
    function cepstra(x) {
        const n = Math.max(0, Math.floor(x.length / HOP)),
            out = new Float32Array(n * DIM),
            re = new Float32Array(WIN),
            im = new Float32Array(WIN),
            lb = new Float32Array(NB);
        for (let f = 0; f < n; f++) {
            const s = f * HOP + HOP / 2 - WIN / 2;
            let p = 0;
            for (let i = 0; i < WIN; i++) {
                const v = x[s + i] || 0,
                    q = v - 0.95 * p;
                p = v;
                re[rev[i]] = q * win[i];
                im[i] = 0;
            }
            for (let len = 2; len <= WIN; len <<= 1) {
                const h = len >> 1,
                    st = WIN / len;
                for (let i = 0; i < WIN; i += len)
                    for (let j = 0; j < h; j++) {
                        const c = cosT[j * st],
                            d = -sinT[j * st],
                            a = i + j,
                            b = a + h,
                            tr = re[b] * c - im[b] * d,
                            ti = re[b] * d + im[b] * c;
                        re[b] = re[a] - tr;
                        im[b] = im[a] - ti;
                        re[a] += tr;
                        im[a] += ti;
                    }
            }
            for (let b = 0; b < NB; b++) {
                const w = fb[b];
                let e = 0;
                for (let i = 0; i < w.length; i += 2) {
                    const k = w[i];
                    e += w[i + 1] * (re[k] * re[k] + im[k] * im[k]);
                }
                lb[b] = Math.log(e + 1e-7);
            }
            for (let k = 0; k < DIM; k++) {
                let a = 0;
                const d = dct[k];
                for (let b = 0; b < NB; b++) a += d[b] * lb[b];
                out[f * DIM + k] = a;
            }
        }
        return out;
    }
    /* evens out the voice, the room and the loudness of a whole recording, then adds the slopes */
    function features(C) {
        const n = C.length / DIM,
            c0 = new Float32Array(n);
        for (let i = 0; i < n; i++) c0[i] = C[i * DIM];
        const s = c0.slice().sort(),
            hi = s[Math.floor(n * 0.92)],
            lo = s[Math.floor(n * 0.02)],
            th = Math.max(hi - 14, lo + (hi - lo) * 0.35),
            m = new Float64Array(DIM),
            q = new Float64Array(DIM);
        let k = 0;
        for (let i = 0; i < n; i++)
            if (c0[i] > th) {
                k++;
                for (let d = 1; d < DIM; d++) {
                    const v = C[i * DIM + d];
                    m[d] += v;
                    q[d] += v * v;
                }
            }
        const sd = [];
        for (let d = 1; d < DIM; d++) {
            m[d] /= k;
            sd[d] = Math.sqrt(Math.max(1e-3, q[d] / k - m[d] * m[d]));
        }
        const D2 = DIM * 2,
            F = new Float32Array(n * D2);
        for (let i = 0; i < n; i++) {
            F[i * D2] = Math.max(-5, (c0[i] - hi) / 4);
            for (let d = 1; d < DIM; d++) F[i * D2 + d] = Math.max(-5, Math.min(5, (C[i * DIM + d] - m[d]) / sd[d]));
        }
        for (let i = 0; i < n; i++)
            for (let d = 0; d < DIM; d++) {
                const g = (j) => F[Math.max(0, Math.min(n - 1, j)) * D2 + d];
                F[i * D2 + DIM + d] = (g(i + 1) - g(i - 1) + 2 * (g(i + 2) - g(i - 2))) / 5;
            }
        return F;
    }
    /* ---- the match: finds the best path through the sounds of the whole surah; the reader may stop and repeat words ---- */
    function load(m) {
        const N = m.st.length,
            K = m.k,
            D = DIM * 2,
            g = new Float32Array(N * K),
            mu = Float32Array.from(m.mu),
            iv = Float32Array.from(m.iv),
            id = {};
        m.st.forEach((x, i) => (id[x] = i));
        for (let i = 0; i < N * K; i++) {
            let a = 0;
            for (let d = 0; d < D; d++) a += Math.log(iv[i * D + d]);
            g[i] = Math.log(m.w[i]) + 0.5 * a;
        }
        return { N, K, mu, iv, g, id };
    }
    function scorer(M, shift) {
        const { N, K, mu, iv, g } = M,
            D = DIM * 2,
            at = new Int32Array(N).fill(-1),
            val = new Float32Array(N);
        const mus = mu.slice();
        if (shift)
            for (let i = 0; i < N; i++)
                for (let k = 0; k < K; k++) for (let d = 0; d < D; d++) mus[(i * K + k) * D + d] += shift[i * D + d];
        return (F, t, s) => {
            if (at[s] == t) return val[s];
            at[s] = t;
            let b = -1e9;
            const o = t * D;
            for (let k = 0; k < K; k++) {
                const c = (s * K + k) * D;
                let q = 0;
                for (let d = 0; d < D; d++) {
                    const z = F[o + d] - mus[c + d];
                    q += z * z * iv[c + d];
                }
                q = g[s * K + k] - 0.5 * q;
                if (q > b) b = q;
            }
            return (val[s] = b);
        };
    }
    function chain(M, texts, n) {
        const st = [],
            word = [],
            kind = [],
            first = [],
            W = [],
            verseStart = [],
            sil = M.id.sil0,
            starts = [];
        const addSil = () => {
                st.push(sil);
                word.push(-1);
                kind.push(1);
            },
            add = (v, list) =>
                list.forEach((p, i) => {
                    if (!p.length) return;
                    const w = W.length;
                    W.push([v, i, 0]);
                    first.push(st.length);
                    for (const x of p)
                        for (let k = 0; M.id[x + k] != null; k++) {
                            st.push(M.id[x + k]);
                            word.push(w);
                            kind.push(0);
                        }
                    W[w][2] = st.length;
                    addSil();
                });
        addSil();
        const lead = [];
        starts.push([0, n == 1 || n == 9 ? -40 : -60]);
        add(-2, verse(ISTI));
        if (n != 1 && n != 9) {
            starts.push([st.length - 1, 0]);
            add(-1, verse(BASM));
        }
        starts.push([st.length - 1, n == 1 || n == 9 ? 0 : -160]);
        texts.forEach((t, v) => {
            verseStart.push(st.length);
            add(v, verse(t));
        });
        return { st: Int32Array.from(st), word: Int32Array.from(word), kind: Uint8Array.from(kind), first, W, starts, verseStart };
    }
    const BEAM = 420,
        REP = 70;
    /* fixed: {verse index: frame}, set by a person; upto: stop after this many frames (for getting used to the voice) */
    function* decode(M, C, F, shift, o) {
        const T0 = F.length / DIM / 2,
            T = o && o.upto ? Math.min(T0, o.upto) : T0,
            S = C.st.length,
            ll = scorer(M, shift);
        let d = new Float64Array(S).fill(-1e18),
            e = new Float64Array(S).fill(-1e18),
            k = new Int32Array(S).fill(-1),
            q = new Int32Array(S).fill(-1);
        /* links: [frame, word, earlier link]; cleaned now and then so that hours of audio fit */
        let lt = new Int32Array(1 << 16),
            lw = new Int32Array(1 << 16),
            lp = new Int32Array(1 << 16),
            ln = 0;
        const link = (t, w, p) => {
            if (ln == lt.length) {
                const g = (a) => {
                    const b = new Int32Array(a.length * 2);
                    b.set(a);
                    return b;
                };
                lt = g(lt);
                lw = g(lw);
                lp = g(lp);
            }
            lt[ln] = t;
            lw[ln] = w;
            lp[ln] = p;
            return ln++;
        };
        const fix = Object.entries((o && o.fixed) || {}).map(([v, f]) => [C.verseStart[v], f]);
        let lo = 0,
            hi = 0;
        for (const [j, c] of C.starts) {
            d[j] = c + ll(F, 0, C.st[j]);
            hi = Math.max(hi, j);
            const w = C.word[j + 1];
            d[j + 1] = c + ll(F, 0, C.st[j + 1]);
            k[j + 1] = link(0, w, -1);
            hi = Math.max(hi, j + 1);
        }
        let clean = 60000,
            seen = null;
        for (let t = 1; t < T; t++) {
            const H = Math.min(S - 1, hi + 2);
            let best = -1e18;
            for (let j = lo; j <= H; j++) {
                let b = d[j],
                    p = k[j];
                if (j > 0) {
                    const isNew = C.word[j] >= 0 && C.word[j] != C.word[j - 1];
                    if (d[j - 1] > b) {
                        b = d[j - 1];
                        p = isNew ? -2 : k[j - 1];
                    }
                    if (j > 1 && C.kind[j - 1] && d[j - 2] > b) {
                        b = d[j - 2];
                        p = -3;
                    }
                }
                if (b < -1e17) {
                    e[j] = -1e18;
                    continue;
                }
                if (p == -2) p = link(t, C.word[j], k[j - 1]);
                else if (p == -3) p = link(t, C.word[j], k[j - 2]);
                b += ll(F, t, C.st[j]);
                e[j] = b;
                q[j] = p;
                if (b > best) best = b;
            }
            /* after a stop the reader may go back up to 12 words in the same verse */
            for (let j = Math.max(lo, 1); j <= hi; j++)
                if (C.kind[j] && d[j] > best - BEAM + REP) {
                    const w = C.word[j - 1];
                    if (w < 0) continue;
                    for (let b = 0; b < 12 && w - b >= 0 && C.W[w - b][0] == C.W[w][0]; b++) {
                        const f = C.first[w - b],
                            c = d[j] - REP - b + ll(F, t, C.st[f]);
                        if (c > e[f] || f < lo) {
                            if (f < lo) {
                                for (let i = f; i < lo; i++) e[i] = -1e18;
                                lo = f;
                            }
                            if (c > e[f]) {
                                e[f] = c;
                                q[f] = link(t, w - b, k[j]);
                                if (c > best) best = c;
                            }
                        }
                    }
                }
            for (const [j, f] of fix) {
                if (t == f + 35) for (let i = lo; i < j && i <= H; i++) e[i] = -1e18;
                if (t < f - 35) for (let i = j; i <= H; i++) e[i] = -1e18;
            }
            let a = -1,
                z = -1;
            const cut = best - BEAM;
            for (let j = lo; j <= H; j++) {
                if (e[j] >= cut) {
                    if (a < 0) a = j;
                    z = j;
                } else e[j] = -1e18;
            }
            if (a < 0) return null;
            for (let j = lo; j <= H; j++) d[j] = -1e18;
            [d, e] = [e, d];
            [k, q] = [q, k];
            lo = a;
            hi = z;
            if (ln > clean) {
                const keep = new Int32Array(ln).fill(-1),
                    used = new Uint8Array(ln);
                for (let j = lo; j <= hi; j++) if (d[j] > -1e17) for (let i = k[j]; i >= 0 && !used[i]; i = lp[i]) used[i] = 1;
                let m = 0;
                for (let i = 0; i < ln; i++)
                    if (used[i]) {
                        keep[i] = m;
                        lt[m] = lt[i];
                        lw[m] = lw[i];
                        lp[m] = lp[i] < 0 ? -1 : keep[lp[i]];
                        m++;
                    }
                ln = m;
                for (let j = lo; j <= hi; j++) if (k[j] >= 0) k[j] = keep[k[j]];
                clean = ln + 60000;
            }
            if (t % 3000 == 0) yield t / T;
        }
        let j = -1;
        if (!(o && o.upto)) {
            j = d[S - 1] > d[S - 2] ? S - 1 : S - 2;
            if (d[j] < -1e17) j = -1;
        }
        const end = j >= 0;
        if (j < 0) for (let i = lo; i <= hi; i++) if (j < 0 || d[i] > d[j]) j = i;
        const ev = [];
        for (let i = k[j]; i >= 0; i = lp[i]) ev.push([lt[i], lw[i]]);
        ev.reverse();
        return { ev, end, score: d[j] / T };
    }
    /* moves the listener's idea of each sound towards this reader's voice */
    function adapt(M, C, F, ev, T, old) {
        const D = DIM * 2,
            sum = new Float64Array(M.N * D),
            cnt = new Float64Array(M.N),
            all = new Float64Array(D);
        let na = 0;
        const ll = scorer(M, old);
        for (let i = 0; i < ev.length; i++) {
            const [a, w] = ev[i],
                b = i + 1 < ev.length ? ev[i + 1][0] : T,
                s = C.first[w],
                e = C.W[w][2] + 1,
                n = e - s,
                L = b - a;
            if (L < n - 1) continue;
            let d = new Float64Array(n).fill(-1e18);
            const bp = new Uint8Array(L * n);
            d[0] = ll(F, a, C.st[s]);
            for (let t = 1; t < L; t++)
                for (let j = n - 1; j >= 0; j--) {
                    let v = d[j],
                        p = 0;
                    if (j && d[j - 1] > v) {
                        v = d[j - 1];
                        p = 1;
                    }
                    d[j] = v < -1e17 ? -1e18 : v + ll(F, a + t, C.st[s + j]);
                    bp[t * n + j] = p;
                }
            let j = n - 1;
            if (d[j - 1] > d[j]) j--;
            for (let t = L - 1; t >= 0; t--) {
                const st = C.st[s + j];
                let bk = 0,
                    bv = 1e18;
                for (let k = 0; k < M.K; k++) {
                    let z = 0;
                    for (let x = 0; x < D; x++) {
                        const y = F[(a + t) * D + x] - M.mu[(st * M.K + k) * D + x] - (old ? old[st * D + x] : 0);
                        z += y * y * M.iv[(st * M.K + k) * D + x];
                    }
                    if (z < bv) {
                        bv = z;
                        bk = k;
                    }
                }
                cnt[st]++;
                for (let x = 0; x < D; x++) {
                    const y = F[(a + t) * D + x] - M.mu[(st * M.K + bk) * D + x];
                    sum[st * D + x] += y;
                    if (st != M.id.sil0) all[x] += y;
                }
                if (st != M.id.sil0) na++;
                j -= bp[t * n + j];
            }
        }
        const sh = new Float32Array(M.N * D),
            TAU = 25;
        for (let i = 0; i < M.N; i++)
            for (let x = 0; x < D; x++) sh[i * D + x] = (sum[i * D + x] + TAU * (i == M.id.sil0 || !na ? 0 : all[x] / na)) / (cnt[i] + TAU);
        return sh;
    }
    /* everything together; yields its progress from 0 to 1, returns [[seconds, verse, word], ...] */
    function* follow(M, cep, texts, n, fixed) {
        const F = features(cep),
            T = F.length / DIM / 2,
            C = chain(M, texts, n);
        let sh = null;
        const few = Math.min(T, FPS * 240),
            fx = {};
        for (const v in fixed || {}) fx[v] = Math.round(fixed[v] * FPS);
        const run = function* (o, a, b) {
            const g = decode(M, C, F, sh, o);
            let r;
            while (!(r = g.next()).done) yield a + (b - a) * r.value;
            return r.value;
        };
        for (let i = 0; i < 2; i++) {
            const r = yield* run({ upto: few < T ? few : 0, fixed: fx }, i * 0.08, i * 0.08 + 0.08);
            if (!r || r.ev.length < 3) break;
            sh = adapt(M, C, F, few < T ? r.ev.slice(0, -3) : r.ev, few < T ? r.ev[r.ev.length - 3][0] : T, sh);
        }
        const r = yield* run({ fixed: fx }, 0.16, 1);
        if (!r) return null;
        return {
            ev: r.ev.filter((x) => C.W[x[1]][0] >= 0).map((x) => [+(x[0] / FPS).toFixed(2), C.W[x[1]][0], C.W[x[1]][1]]),
            end: r.end,
            score: r.score,
        };
    }
    /* cuts an mp3 into pieces of about a minute that can be decoded one at a time: [byte from, byte to, seconds at from, lead seconds] */
    function pieces(u) {
        const BR = [
                [0, 32, 40, 48, 56, 64, 80, 96, 112, 128, 160, 192, 224, 256, 320],
                [0, 8, 16, 24, 32, 40, 48, 56, 64, 80, 96, 112, 128, 144, 160],
            ],
            SR = { 3: [44100, 48000, 32000], 2: [22050, 24000, 16000], 0: [11025, 12000, 8000] };
        let i = 0;
        if (u[0] == 73 && u[1] == 68 && u[2] == 51) i = 10 + ((u[6] << 21) | (u[7] << 14) | (u[8] << 7) | u[9]);
        const fr = [];
        let t = 0,
            skip = 0;
        while (i + 4 < u.length) {
            const v = (u[i + 1] >> 3) & 3,
                l = (u[i + 1] >> 1) & 3,
                b = u[i + 2] >> 4,
                r = (u[i + 2] >> 2) & 3;
            if (u[i] != 255 || (u[i + 1] & 224) != 224 || v == 1 || l != 1 || b == 0 || b == 15 || r == 3) {
                i++;
                if (++skip > 200000) return null;
                continue;
            }
            const sr = SR[v][r],
                spf = v == 3 ? 1152 : 576,
                len = Math.floor(((spf / 8) * BR[v == 3 ? 0 : 1][b] * 1000) / sr) + ((u[i + 2] >> 1) & 1);
            skip = 0;
            fr.push(i, t);
            t += spf / sr;
            i += len;
        }
        if (fr.length < 40) return null;
        const out = [],
            N = fr.length / 2,
            at = (k) => fr[2 * k],
            tm = (k) => fr[2 * k + 1];
        let k = 0;
        while (k < N) {
            let e = k;
            while (e < N && tm(e) - tm(k) < 60) e++;
            const s = Math.max(0, k - 4);
            out.push([at(s), e < N ? at(e) : u.length, tm(k), tm(k) - tm(s)]);
            k = e;
        }
        out.total = t;
        return out;
    }
    root.ALIGN = { RATE, HOP, DIM, FPS, verse, sounds, ISTI, BASM, cepstra, features, pieces, load, follow };
})(typeof window == 'undefined' ? globalThis : window);
