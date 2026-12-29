/* Music and sound effects */

/* ---- sound: the same tune and effects as the Windows game, made from maths ---- */
let ac,
    gainM,
    fx = {};
const hz = (m) => 440 * 2 ** ((m - 69) / 12);
function note(b, at, f, len, vol, v) {
    const s = Math.floor(at * 22050),
        n = Math.floor(len * 22050);
    for (let i = 0; i < n; i++) {
        const t = i / 22050,
            w = 2 * Math.PI * f * t,
            x =
                v == 0
                    ? Math.sin(w) * Math.exp(-5 * t) + 0.35 * Math.sin(4 * w) * Math.exp(-16 * t)
                    : v == 1
                      ? (Math.sin(w) + 0.25 * Math.sin(2 * w)) * Math.exp(-2.2 * t)
                      : Math.sin(w) * Math.exp(-3.5 * t) + 0.3 * Math.sin(2.76 * w) * Math.exp(-7 * t);
        b[(s + i) % b.length] += x * vol * Math.min(1, i / 90) * Math.min(1, (n - i) / 400);
    }
}
function buffer(sec, notes) {
    const a = ac.createBuffer(1, Math.floor(sec * 22050), 22050),
        b = a.getChannelData(0);
    notes.forEach((n) => note(b, ...n));
    return a;
}
function audio() {
    if (ac) {
        if (ac.state == 'suspended') ac.resume().catch(() => {});
        return;
    }
    try {
        ac = new (window.AudioContext || window.webkitAudioContext)();
    } catch (e) {
        return;
    }
    fx = {
        click: buffer(0.12, [[0, hz(76), 0.1, 0.35, 0]]),
        right: buffer(
            0.9,
            [72, 76, 79, 84].map((m, i) => [i * 0.09, hz(m), 0.5, 0.35, 2]),
        ),
        wrong: buffer(0.8, [
            [0, hz(67), 0.4, 0.22, 2],
            [0.15, hz(72), 0.6, 0.22, 2],
        ]),
        star: buffer(0.7, [
            [0, hz(84), 0.6, 0.35, 2],
            [0.06, hz(91), 0.6, 0.3, 2],
        ]),
        hint: buffer(
            0.6,
            [0, 1, 2, 3].map((i) => [i * 0.06, hz(79 + i * 3), 0.3, 0.25, 2]),
        ),
        cheer: buffer(
            1.8,
            [67, 72, 76, 79, 76, 79, 84].map((m, i) => [[0, 0.13, 0.26, 0.39, 0.58, 0.71, 0.84][i], hz(m), 0.9, 0.3, 2]),
        ),
    };
    const tune = [
            76, 0, 79, 0, 81, 79, 76, 0, 74, 0, 76, 0, 72, 0, 0, 0, 69, 0, 72, 0, 74, 72, 69, 0, 67, 0, 69, 72, 74, 0, 0, 0, 76, 0, 79, 0,
            84, 81, 79, 0, 81, 0, 79, 0, 76, 0, 74, 0, 72, 0, 74, 76, 74, 0, 69, 0, 72, 0, 0, 0, 0, 0, 67, 69, 72, 0, 72, 74, 76, 0, 74, 0,
            72, 0, 69, 0, 67, 0, 0, 0, 69, 0, 69, 72, 74, 0, 72, 0, 76, 0, 74, 0, 74, 0, 0, 0, 79, 0, 76, 0, 81, 0, 79, 76, 74, 0, 76, 0,
            72, 0, 69, 0, 67, 0, 72, 0, 76, 0, 74, 0, 72, 0, 0, 0, 0, 0, 0, 0,
        ],
        bass = [48, 45, 41, 43, 48, 45, 41, 48, 48, 45, 41, 43, 48, 45, 43, 48],
        st = 60 / 104 / 2,
        N = [];
    tune.forEach((m, i) => m && N.push([i * st, hz(m), 0.7, 0.17, 0]));
    bass.forEach((m, b) => {
        const t = b * 8 * st,
            third = m + 12 + (m == 45 ? 3 : 4);
        N.push([t, hz(m), 0.9, 0.2, 1], [t + 4 * st, hz(m + 7), 0.7, 0.13, 1]);
        for (const k of [2, 6]) N.push([t + k * st, hz(third), 0.3, 0.06, 0], [t + k * st, hz(m + 19), 0.3, 0.06, 0]);
    });
    gainM = ac.createGain();
    gainM.gain.value = 0;
    gainM.connect(ac.destination);
    const m = ac.createBufferSource();
    m.buffer = buffer(st * tune.length, N);
    m.loop = true;
    m.connect(gainM);
    m.start();
    music();
}
const play = (n) => {
    if (!ac || !S.sounds || !fx[n]) return;
    const s = ac.createBufferSource();
    s.buffer = fx[n];
    s.connect(ac.destination);
    s.start();
};
const music = () => {
    if (gainM)
        gainM.gain.setTargetAtTime(
            !S.music || document.hidden || /^(quran|juz|surah|iqra|iqlevel)$/.test(screen) ? 0 : talking ? 0.14 : 0.6,
            ac.currentTime,
            0.1,
        );
};
document.addEventListener('visibilitychange', music);
