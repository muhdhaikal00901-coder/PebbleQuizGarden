/* Small helpers used by every file */

const $ = (s) => document.querySelector(s),
    ui = $('#ui'),
    rnd = (n) => Math.floor(Math.random() * n),
    between = (a, b) => a + rnd(b - a + 1);
/* sums and number rows always read left to right, also inside Arabic and Jawi */
const mx = (s) =>
        rtl()
            ? esc(s).replace(
                  /(?:\d+(?:,\d{3})*|\?)(?:\s*(?:[+−×÷=\/]|,(?=\s))\s*(?:\d+(?:,\d{3})*|\?))+(?:,\s*\.\.\.)?|\d+ °C/g,
                  (m) => `<bdi dir="ltr">${m}</bdi>`,
              )
            : esc(s),
    N123 = '<bdi dir="ltr">1 2 3</bdi>';
const esc = (s) => String(s).replace(/[&<>"]/g, (c) => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);
const shuffle = (a) => {
    for (let i = a.length - 1; i > 0; i--) {
        const j = rnd(i + 1);
        [a[i], a[j]] = [a[j], a[i]];
    }
    return a;
};
