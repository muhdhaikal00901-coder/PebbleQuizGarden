/* Runs the matching away from the page, so that the page stays smooth */
importScripts('align.js');
let M,
    cep = null,
    held = 0;
onmessage = (e) => {
    const m = e.data;
    if (m.model) {
        M = ALIGN.load(m.model);
        return;
    }
    if (m.begin) {
        held = m.n;
        cep = new Float32Array(Math.ceil(m.seconds * ALIGN.FPS + 8) * ALIGN.DIM);
        for (let i = 0; i < cep.length; i += ALIGN.DIM) cep[i] = -60;
        return;
    }
    if (m.pcm) {
        const c = ALIGN.cepstra(m.pcm),
            o = Math.round(m.at * ALIGN.FPS) * ALIGN.DIM;
        cep.set(o + c.length > cep.length ? c.subarray(0, cep.length - o) : c, o);
        postMessage({ n: m.n, got: 1 });
        return;
    }
    if (m.texts) {
        if (held != m.n) return postMessage({ n: m.n, need: 1 });
        const g = ALIGN.follow(M, cep, m.texts, m.n, m.fixed);
        let r,
            p = 0;
        while (!(r = g.next()).done) {
            const q = Math.round(r.value * 100);
            if (q != p) postMessage({ n: m.n, pct: (p = q) });
        }
        postMessage({ n: m.n, out: r.value });
    }
};
