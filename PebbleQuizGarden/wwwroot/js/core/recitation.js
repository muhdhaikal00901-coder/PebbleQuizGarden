/* Recitation MP3 files that a parent adds */

/* ---- Al-Quran: a real reciter's file per surah, never a computer voice; the tune stops meanwhile ---- */
const au = document.createElement('audio');
au.controls = true;
au.preload = 'metadata';
let auN = 0;
const stopRec = () => {
    if (!hold) au.pause();
};
au.addEventListener('play', () => {
    hush();
    light(-1);
});
/* a parent can add recitation files; they stay in this browser */
const store = (mode, f) =>
    new Promise((ok, no) => {
        try {
            const q = indexedDB.open('pebble-quran', 1);
            q.onupgradeneeded = () => q.result.createObjectStore('mp3');
            q.onerror = no;
            q.onsuccess = () => {
                const t = q.result.transaction('mp3', mode),
                    x = f(t.objectStore('mp3'));
                t.oncomplete = () => {
                    ok(x.result);
                    q.result.close();
                };
                t.onerror = t.onabort = no;
            };
        } catch (e) {
            no(e);
        }
    });
store('readonly', (o) => o.getAllKeys())
    .then((k) => {
        k.forEach((n) => typeof n == 'number' && mine.add(n));
        if (/^(quran|surah)$/.test(screen) && !popup) draw();
    })
    .catch(() => {});
const plays = (f) =>
    new Promise((ok) => {
        const a = document.createElement('audio'),
            u = URL.createObjectURL(f),
            end = (x) => {
                clearTimeout(t);
                a.removeAttribute('src');
                URL.revokeObjectURL(u);
                ok(x);
            },
            t = setTimeout(() => end(false), 15000);
        a.preload = 'metadata';
        a.onloadedmetadata = () => end(true);
        a.onerror = () => end(false);
        a.src = u;
    });
function addRec() {
    const i = document.createElement('input');
    i.type = 'file';
    i.accept = 'audio/*,.mp3';
    i.multiple = true;
    i.onchange = async () => {
        const fs = [...i.files],
            one = screen == 'surah' && fs.length == 1 ? sr.n : 0;
        let bad = 0,
            k = 0;
        for (const f of fs) {
            qmsg = xt(8, ++k, fs.length);
            const m = $('#qmsg');
            if (m) m.textContent = qmsg;
            const n = one || (f.name.match(/\d+/g) || []).map(Number).find((n) => n > 0 && n < 115);
            if (!n || !(await plays(f))) {
                bad++;
                continue;
            }
            delete timing[n];
            store('readwrite', (o) => o.delete('t' + n)).catch(() => {});
            try {
                await store('readwrite', (o) => o.put(f, n));
                held.delete(n);
            } catch (e) {
                held.set(n, f);
            }
            mine.add(n);
            if (auN == n) auN = 0;
        }
        qmsg = bad ? xt(9, bad) : '';
        if (/^(quran|surah)$/.test(screen)) draw();
    };
    i.click();
}
