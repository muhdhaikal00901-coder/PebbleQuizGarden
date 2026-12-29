/* Plants, Pebble the snail and confetti */

/* ---- the living garden: plants and Pebble ---- */
const NS = 'http://www.w3.org/2000/svg',
    life = $('#life'),
    SOIL = 50;
let W = innerWidth,
    H = 340;
const slot = (i) => {
    const w = Math.min(W, 1160),
        x0 = (W - w) / 2;
    return x0 + w * 0.12 + i * ((w * 0.86) / 10);
};
const leaf = (x, y, l, a) =>
    `<path transform="translate(${x} ${y}) rotate(${a})" fill="#43b96f" d="M0 0C${l * 0.25} ${-l * 0.45} ${l * 0.75} ${-l * 0.4} ${l} 0C${l * 0.75} ${l * 0.3} ${l * 0.25} ${l * 0.3} 0 0"/>`;
const flower = (k) => {
    const c = ['#fff', '#ff6fa5', '#ffc233', '#9b6be0', '#ff7a5c'][k % 5];
    if (k % 5 == 4) return `<path fill="${c}" d="M-19-24C-24 10-8 14 0 14S24 10 19-24L9-10 0-28-9-10z"/>`;
    if (k % 2)
        return (
            Array.from({ length: 5 }, (_, i) => {
                const a = i * 1.2566 - 1.5708;
                return `<circle cx="${14 * Math.cos(a)}" cy="${14 * Math.sin(a)}" r="12" fill="${c}"/>`;
            }).join('') + '<circle r="9" fill="#ffe27a"/>'
        );
    return (
        Array.from({ length: 10 }, (_, i) => `<ellipse cy="-17" rx="6.200" ry="11" fill="${c}" transform="rotate(${i * 36})"/>`).join('') +
        `<circle r="11" fill="${k % 5 ? '#7a4a22' : '#ffc233'}"/>`
    );
};
const back = (t) => {
    t = Math.max(0, Math.min(1, t)) - 1;
    return 1 + 2.7 * t * t * t + 1.7 * t * t;
};
let beds = [];
function scene() {
    const p = [];
    beds = [];
    if (screen == 'title') {
        const s = W > 700 ? [0.52, 0.57, 0.62, 0.9, 0.94, 0.98] : [0.06, 0.14, 0.22, 0.9, 0.97];
        s.forEach((x, i) => beds.push({ x: W * x, k: i, h: 80 + ((i * 37) % 30), ok: 1, at: performance.now() + i * 110 }));
        const sc = Math.min(1.45, W / 860, H / 235);
        snail.set(sc);
        snail.x = W > 700 ? W * 0.62 : -60;
        snail.go(W > 700 ? W * 0.76 : W * 0.55);
    } else if (screen == 'quiz' || screen == 'result') {
        snail.set(Math.min(0.5, W / 1500 + 0.12));
        if (screen == 'result') {
            snail.x = -60;
            snail.go(slot(0) - snail.w * 0.62);
        } else snail.x = -50;
    } else {
        snail.set(0.46);
        snail.x = -90;
        snail.go(W < 900 || /^(quran|juz|surah|iqra|iqlevel)$/.test(screen) || (rtl() && screen == 'hij') ? -90 : 76);
    }
    snail.mood = '';
}
function drawPlants(now) {
    let s = '';
    const small = Math.min(1, W / 900 + 0.15);
    if (screen == 'quiz' || screen == 'result') {
        for (let i = 0; i < 10; i++)
            s += `<ellipse cx="${slot(i)}" cy="${H - SOIL}" rx="${22 * small}" ry="7" fill="${screen == 'quiz' && i == Q.n ? '#9a6a80' : '#49303d'}"/>`;
    }
    const L =
        screen == 'title'
            ? beds
            : Q && (screen == 'quiz' || screen == 'result')
              ? Q.plants.map((p) => ({ x: slot(p.n), k: p.n, h: (p.ok ? 60 + ((p.n * 37) % 22) : 24) * small, ok: p.ok, at: p.at + 150 }))
              : [];
    for (const p of L) {
        const a = (now - p.at) / 1000;
        if (a <= 0) continue;
        const gr = Math.max(0, back(a / 0.55)),
            h = p.h * gr,
            sw = still ? 0 : 4 * Math.sin(now / 660 + p.x * 0.02),
            y = H - SOIL,
            sc = screen == 'title' ? 1.1 : 0.85 * small;
        s +=
            `<path d="M${p.x} ${y}C${p.x} ${y - h * 0.5} ${p.x + sw * 0.5} ${y - h * 0.7} ${p.x + sw} ${y - h}" fill="none" stroke="#1c6f3e" stroke-width="5" stroke-linecap="round"/>` +
            (p.ok
                ? leaf(p.x, y - h * 0.3, 20 * gr, -30) +
                  leaf(p.x, y - h * 0.42, 20 * gr, -150) +
                  (a > 0.3
                      ? `<g transform="translate(${p.x + sw} ${y - h}) scale(${Math.max(0, back((a - 0.3) / 0.5)) * sc})">${flower(p.k)}</g>`
                      : '')
                : leaf(p.x + sw, y - h, 22 * gr, -25) + leaf(p.x + sw, y - h, 22 * gr, -155));
    }
    $('#plants').innerHTML = s;
}
const still = matchMedia('(prefers-reduced-motion:reduce)').matches,
    swirl =
        'M' +
        Array.from({ length: 60 }, (_, i) => {
            const a = i * 0.21 + 0.4,
                r = 5 + i * 0.8;
            return `${(4 + r * Math.cos(a)).toFixed(1)} ${(-1 + r * Math.sin(a)).toFixed(1)}`;
        }).join('L');
$('#snail').innerHTML =
    `<ellipse cx="5" cy="2" rx="120" ry="9" fill="#3b2240" opacity=".18"/><g id="bod"><path id="s1" stroke="#efb45c" stroke-width="11" stroke-linecap="round"/><path id="s2" stroke="#ffd48a" stroke-width="11" stroke-linecap="round"/><path fill="#ffd48a" d="M-132 0C-90-8-60-34 0-34 40-34 52-60 56-90 60-138 140-138 142-88 142-40 128 0 84 0z"/><path fill="#efb45c" d="M-132 0C-90-6-40-12 20-12 60-12 100-14 112-8L84 0z"/><g id="shell"><path d="M-4-64L-2-88" stroke="#1c6f3e" stroke-width="6" stroke-linecap="round"/>${leaf(-2, -86, 30, -30)}${leaf(-2, -86, 30, -150)}<ellipse rx="70" ry="68" fill="#b83f2c"/><ellipse cy="-3" rx="66" ry="63" fill="#f2694f"/><path d="${swirl}" fill="none" stroke="#b83f2c" stroke-width="9" stroke-linecap="round"/><path d="M-51-26A52 52 0 0 1-24-51" fill="none" stroke="#fff" opacity=".45" stroke-width="8" stroke-linecap="round"/></g><g id="eyes"></g><g fill="#ff9c7a"><ellipse cx="78" cy="-72" rx="10" ry="7"/><ellipse cx="128" cy="-72" rx="9" ry="7"/></g><g id="mouth"></g></g>`;
const snail = {
    x: -60,
    to: -60,
    s: 0.5,
    w: 70,
    mood: '',
    hop: 0,
    go(x) {
        this.to = x;
    },
    set(s) {
        this.s = s;
        this.w = 142 * s;
    },
    step(dt, now) {
        const d = this.to - this.x,
            mv = Math.abs(d) > 1;
        this.x += Math.sign(d) * Math.min(Math.abs(d), dt * Math.max(60, Math.abs(d) * 2.2));
        this.hop = Math.max(0, this.hop - dt * 1.6);
        const t = still ? 1 : now / 1000,
            y = H - SOIL + 4,
            hop = Math.abs(Math.sin(this.hop * 6.283)) * this.hop * 60,
            st = 1 + (mv ? 0.05 * Math.sin(t * 9) : 0),
            s = this.s;
        $('#snail').setAttribute('transform', `translate(${this.x} ${y}) scale(${s})`);
        $('#bod').setAttribute('transform', `translate(0 ${-hop}) scale(${st} ${1 / st})`);
        const sw = 3 * Math.sin(t * 1.7),
            dr = this.mood == 'oops' ? 16 : 0,
            e = [
                [82 + sw - dr * 0.4, -164 + dr],
                [126 + sw + dr * 0.4, -158 + dr],
            ];
        $('#s1').setAttribute('d', `M88-104L${e[0]}`);
        $('#s2').setAttribute('d', `M108-104L${e[1]}`);
        $('#shell').setAttribute('transform', `translate(-20 -76) rotate(${2.5 * Math.sin(t * 2.1) + (mv ? 5 * Math.sin(t * 9) : 0)})`);
        const blink = t % 3.4 < 0.14;
        $('#eyes').innerHTML = e
            .map(([x, yy]) => {
                let r = `<circle cx="${x}" cy="${yy}" r="21" fill="#fff"/>`;
                if (this.mood == 'happy')
                    return (
                        r +
                        `<path d="M${x - 10} ${yy + 4}Q${x} ${yy - 12} ${x + 10} ${yy + 4}" fill="none" stroke="#3b2240" stroke-width="5" stroke-linecap="round"/>`
                    );
                if (blink) return r + `<path d="M${x - 10} ${yy + 2}h20" stroke="#3b2240" stroke-width="5" stroke-linecap="round"/>`;
                const dx = (mx0 - this.x) / s - x,
                    dy = (my - (innerHeight - SOIL)) / s - yy,
                    l = Math.max(1, Math.hypot(dx, dy)),
                    px = x + (dx / l) * 8,
                    py = yy + (dy / l) * 8;
                return (
                    r + `<circle cx="${px}" cy="${py}" r="11" fill="#3b2240"/><circle cx="${px + 3}" cy="${py - 4}" r="3.500" fill="#fff"/>`
                );
            })
            .join('');
        $('#mouth').innerHTML =
            this.mood == 'oops'
                ? '<ellipse cx="105" cy="-66" rx="7" ry="8" fill="#3b2240"/>'
                : this.mood == 'happy'
                  ? '<path d="M88-76a16 18 0 0 0 32 0z" fill="#8e2b34"/>'
                  : '<path d="M92-74Q104-60 117-74" fill="none" stroke="#3b2240" stroke-width="5" stroke-linecap="round"/>';
    },
};
let mx0 = innerWidth * 0.4,
    my = 200;
document.addEventListener('pointermove', (e) => {
    mx0 = rtl() ? innerWidth - e.clientX : e.clientX;
    my = e.clientY;
});

/* ---- confetti ---- */
const cv = $('#bits'),
    cx = cv.getContext('2d');
let bits = [];
const COL = ['#ffc233', '#ff6fa5', '#43b96f', '#4aa8e8', '#ff7a5c', '#9b6be0'];
const bit = (x, y, vx, vy, l, gr) => bits.push({ x, y, vx, vy, l, gr, s: 5 + Math.random() * 7, c: COL[rnd(6)], r: Math.random() * 8 - 4 });
function burst(x, y, n, p) {
    if (!still)
        for (let i = 0; i < n; i++) {
            const a = Math.random() * 6.283,
                v = p * (0.4 + 0.6 * Math.random());
            bit(x, y, v * Math.cos(a), v * Math.sin(a) - p * 0.5, 0.7 + Math.random() * 0.8, 420);
        }
}
function rain() {
    if (!still)
        for (let i = 0; i < 90; i++)
            bit(Math.random() * W, -20 - Math.random() * 400, Math.random() * 60 - 30, 60 + Math.random() * 120, 3.6, 84);
}
function size() {
    W = innerWidth;
    H = Math.min(340, innerHeight * 0.62);
    life.style.height = H + 'px';
    life.setAttribute('viewBox', `0 0 ${W} ${H}`);
    cv.width = W;
    cv.height = innerHeight;
}
addEventListener('resize', () => {
    size();
    if (!D) return;
    const x = screen;
    if (x == 'quiz') snail.go(slot(Q.n) - snail.w * 0.62);
    else scene();
});
