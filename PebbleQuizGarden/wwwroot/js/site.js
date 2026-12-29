/* Draws the screen, listens to clicks and keys, and starts the game */

let arg;
function draw() {
    const L = document.documentElement;
    L.lang = LANGS.find((l) => l[0] == code())[3];
    L.dir = rtl() ? 'rtl' : 'ltr';
    ui.innerHTML = V[screen]() + (popup ? `<div class="shade" role="dialog" aria-modal="true">${popup}</div>` : '');
    if (screen == 'surah') player();
}
function go(s) {
    popup = null;
    screen = s;
    if (s == 'topics' || s == 'little' || s == 'title') nest = s;
    stopRec();
    hush();
    draw();
    ui.scrollTop = 0;
    scene();
}
function open(n, a) {
    popup = P[n](a);
    draw();
    const f = ui.querySelector('.shade .b');
    if (f && kb) f.focus();
}

/* Buttons */
Object.assign(DO, {
    shut: () => {
        popup = null;
        draw();
    },
});

/* marks the tile or verse being spoken */
const light = (i) => {
    ui.querySelectorAll('.on[data-lit]').forEach((e) => e.classList.remove('on'));
    const e = i < 0 ? null : ui.querySelector(`[data-lit="${i}"]`);
    if (e) {
        e.classList.add('on');
        e.scrollIntoView({ block: 'nearest' });
    }
};
let kb = false;
const act = (s) => {
    const i = s.indexOf(':'),
        n = i < 0 ? s : s.slice(0, i);
    DO[n](i < 0 ? undefined : s.slice(i + 1));
};
document.addEventListener('click', (e) => {
    const b = e.target.closest('[data-do]');
    if (!b || b.disabled) return;
    audio();
    if (
        !/^(surah|juz|verse|fix|unfix|addrec|mean|iqsay|iqall|iqhow|answer|hint|abc|sayabc|saycount|tap|card|saycard|hij|sayhij|voice)/.test(
            b.dataset.do,
        )
    )
        play('click');
    act(b.dataset.do);
});
document.addEventListener('pointerdown', () => (kb = false));
document.addEventListener('keydown', (e) => {
    kb = true;
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    const k = e.key.toLowerCase();
    if (k == 'escape') {
        if ((popup && screen == 'quiz') || popup) return DO.shut();
        if (screen == 'quiz') return DO.stop();
        if (screen != 'title') {
            const to = screen == 'surah' && sr.j ? jz : undefined;
            return DO[
                screen == 'result'
                    ? 'topics'
                    : screen == 'surah'
                      ? sr.j
                          ? 'juz'
                          : 'quran'
                      : screen == 'juz'
                        ? 'quran'
                        : screen == 'iqlevel'
                          ? 'iqra'
                          : /^(abc|count|cards|hij)$/.test(screen)
                            ? nest
                            : 'title'
            ](to);
        }
        return;
    }
    if (screen == 'abc' && !popup && !e.repeat && /^[a-z]$/.test(k)) {
        audio();
        return DO.abc(k.charCodeAt(0) - 97);
    }
    if (popup || screen != 'quiz') return;
    if (k >= '1' && k <= '4' && !Q.done) {
        audio();
        answer(+k - 1);
    } else if (k == 'h') {
        audio();
        DO.hint();
    } else if (k == 'r') readQ();
    else if (k == 'enter' && Q.done && !e.target.closest('button')) {
        audio();
        DO.next();
    }
});

let last = performance.now();
function frame(now) {
    const dt = Math.min(0.05, (now - last) / 1000);
    last = now;
    if (screen == 'quiz' && S.timer && !Q.done && !popup) {
        Q.left -= dt;
        const b = $('#bar');
        if (b) {
            b.style.width = Math.max(0, Q.left * 4) + '%';
            if (Q.left < 6) b.style.background = 'var(--coral)';
        }
        if (Q.left <= 0) answer(-1);
    }
    drawPlants(now);
    snail.step(dt, now);
    cx.clearRect(0, 0, cv.width, cv.height);
    bits = bits.filter((b) => (b.l -= dt) > 0);
    for (const b of bits) {
        b.vy += b.gr * dt;
        b.x += b.vx * dt;
        b.y += b.vy * dt;
        const k = Math.min(1, b.l * 3);
        cx.save();
        cx.translate(b.x, b.y);
        cx.rotate(b.l * b.r);
        cx.fillStyle = b.c;
        cx.fillRect(-b.s * k, -b.s * k * 0.5, b.s * 2 * k, b.s * k);
        cx.restore();
    }
    requestAnimationFrame(frame);
}
fetch('?handler=GameData')
    .then((r) => r.json())
    .then((d) => {
        D = d;
        if (S.lang && !LANGS.some((l) => l[0] == S.lang)) S.lang = '';
        size();
        go(S.lang ? ui.dataset.start || 'title' : 'lang');
        if (S.lang) warm(S.lang, 'num');
        requestAnimationFrame(frame);
    })
    .catch(() => {
        ui.innerHTML = '<p style="margin:auto;font-size:24px;text-align:center">The questions did not load. Please reload the page.</p>';
    });
