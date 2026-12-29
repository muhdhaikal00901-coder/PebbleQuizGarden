/* Makes the ten questions of a round */

/* ---- questions ---- */
const THINGS = ['red-apple', 'lady-beetle', 'strawberry', 'star', 'fish', 'duck', 'balloon', 'cookie'];
function num(p, right, fact, step = 1, min = 0) {
    const o = [right],
        off = step == 100 ? [100, -100, 200, -200, -300, -100, 100, 200, -200, -300] : [step, -step, 1, -1, 2, -2, 2 * step, 3, 4, 5];
    let k = 0;
    while (o.length < 4) {
        const v = right + off[k < 60 ? rnd(7) : k % 10];
        k++;
        if (v >= min && !o.includes(v)) o.push(v);
    }
    return { p, o: o.map(String), f: fact };
}
const pick = (p, f, ...o) => ({ p, o: o.map(String), f, key: o[0] });
function things(n) {
    const i = rnd(8);
    return { ...num(F('n.count', list('things')[i]), n, F('n.countF', n), 1, 1), pic: THINGS[i], many: n, key: n };
}
function counting(l, s) {
    const k = s % 3;
    if (l == 1) {
        if (k != 2) return things(between(1, 10));
        const a = between(1, 9);
        return num(F('n.after', a), a + 1, F('n.afterF', a, a + 1), 1, 1);
    }
    if (l == 2) {
        if (!k) return things(between(8, 16));
        if (k == 1) {
            const a = between(10, 49);
            return rnd(2)
                ? num(F('n.before', a), a - 1, F('n.beforeF', a, a - 1))
                : num(F('n.between', a, a + 2), a + 1, `${a}, ${a + 1}, ${a + 2}.`, 2);
        }
        const v = new Set();
        while (v.size < 4) v.add(between(10, 60));
        const o = [...v].sort((a, b) => a - b),
            big = rnd(2);
        if (big) o.reverse();
        return pick(T(big ? 'n.big' : 'n.small'), F(big ? 'n.bigF' : 'n.smallF', o[0]), ...o);
    }
    if (!k) {
        const st = [2, 3, 4, 5, 10, 100][rnd(6)],
            a = st * between(1, 6);
        return num(`${T('n.next')}  ${a}, ${a + st}, ${a + 2 * st}, ...`, a + 3 * st, F('n.nextF', st), st);
    }
    if (k == 1) {
        const a = between(2, 9);
        let b = between(1, 9);
        if (a == b) b = b == 9 ? 1 : b + 1;
        const t = rnd(2),
            n = a * 10 + b;
        return num(F(t ? 'n.tens' : 'n.ones', n), t ? a : b, F('n.placeF', n, a, b));
    }
    const even = rnd(2),
        e = between(5, 45) * 2 + (even ? 0 : 1);
    return pick(T(even ? 'n.even' : 'n.odd'), T(even ? 'n.evenF' : 'n.oddF'), e, e + 1, e - 1, e + 3);
}
function sum(l, s) {
    const k = s % 3;
    let a, b;
    const q = (x, o, y, r) => `${x} ${o} ${y} = ${r}`;
    if (l == 1) {
        if (k != 2) {
            a = between(1, 6);
            b = between(1, 10 - Math.max(a, 5));
            return num(q(a, '+', b, '?'), a + b, F('s.add', a, b, q(a, '+', b, a + b)));
        }
        a = between(2, 9);
        b = between(1, a - 1);
        return num(q(a, '−', b, '?'), a - b, F('s.sub', a, b, q(a, '−', b, a - b)));
    }
    if (l == 2) {
        if (!k) {
            a = between(6, 15);
            b = between(3, Math.max(3, 20 - a));
            return num(q(a, '+', b, '?'), a + b, F('s.swap', q(a, '+', b, a + b), `${b} + ${a}`));
        }
        if (k == 1) {
            a = between(11, 20);
            b = between(2, 9);
            return num(q(a, '−', b, '?'), a - b, F('s.check', q(a - b, '+', b, a)));
        }
        a = between(2, 10);
        b = between(2, 9);
        return num(q(a, '+', '?', a + b), b, F('s.miss', a, a + b, b));
    }
    if (!k) {
        a = between(2, 10);
        b = between(2, 10);
        return num(q(a, '×', b, '?'), a * b, F('s.mul', a, b, a * b), a);
    }
    if (k == 1) {
        a = between(2, 10);
        b = between(2, 9);
        return num(q(a * b, '÷', a, '?'), b, F('s.div', q(a, '×', b, a * b), q(a * b, '÷', a, b)));
    }
    a = between(12, 58);
    b = between(11, 39);
    return rnd(2) ? num(q(a, '+', b, '?'), a + b, T('s.two'), 10) : num(q(a + b, '−', b, '?'), a, F('s.check', q(a, '+', b, a + b)), 10);
}
function round(t, l) {
    let r = [];
    if (t == 'count' || t == 'sums') {
        const used = new Set();
        let guard = 0;
        while (r.length < 10 && guard++ < 5000) {
            const q = (t == 'count' ? counting : sum)(l, r.length),
                k = q.p + (q.key ?? '');
            if (!used.has(k)) {
                used.add(k);
                r.push(q);
            }
        }
    } else {
        const bank = D.q[t == 'words' ? 'en' : code()][t]
                .map((x, i) => ({ i, l: +x[0], p: x[1], pic: x[2][0] == ':' ? x[2].slice(1) : null, o: x.slice(3, 7), f: x[7] }))
                .filter((q) => q.l == l),
            k = code() + t + l,
            old = seen[k] || (seen[k] = new Set());
        const fresh = shuffle(bank.filter((q) => !old.has(q.i))),
            rest = shuffle(bank.filter((q) => old.has(q.i)));
        if (fresh.length < 10) old.clear();
        r = [...fresh, ...rest].slice(0, 10);
        r.forEach((q) => old.add(q.i));
        shuffle(r);
    }
    return r.map((q) => {
        const right = q.o[0],
            o = shuffle([...q.o]);
        return { ...q, o, right: o.indexOf(right) };
    });
}
