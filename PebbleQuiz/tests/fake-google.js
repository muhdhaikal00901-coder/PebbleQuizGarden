// Runs the real google-translate/Code.gs with pretend Google services, so the whole path can be tested without the internet.
// Usage: node tests/fake-google.js 8123     then: PEBBLE_TEST_SERVER=http://127.0.0.1:8123/exec ./build.sh test
const fs = require('fs'), vm = require('vm'), http = require('http'), path = require('path');
const sheets = {}; let calls = 0;
const swap = { vi: 'aạeểiịoộuựdđ', ru: 'aаbбcцdдeеfфgгhхiиjйkкlлmмnнoоpпqкrрsсtтuуvвwвxхyыzз', ja: 'aあbびcちdどeえfふgがhはiいjじkかlるmまnんoおpぱqくrりsさtたuうvぶwわxすyやzざ',
  ko: 'a아b브c시d드e에f프g그h흐i이j지k크l르m므n느o오p프q크r르s스t트u우v브w우x스y이z즈', bn: 'aাbবcচdদeেfফgগhহiিjজkকlলmমnনoোpপqকrরsসtতuুvভwওxক্ষyযzজ', th: 'aาbบcคdดeเfฟgกhหiิjจkกlลmมnนoอpปqคrรsสtตuุvวwวxซyยzซ' };
function fake(t, lang) {
  const m = {}; if (swap[lang]) { const c = [...swap[lang]]; for (let i = 0; i < c.length; i++) if (/[a-z]/.test(c[i])) { let o = ''; while (c[i + 1] && !/[a-z]/.test(c[i + 1])) o += c[++i]; m[c[i - o.length === undefined ? i : i - [...o].length]] = o; } }
  const word = s => swap[lang] ? s.toLowerCase().replace(/[a-z]/g, x => m[x] || x) : s + '·';
  return t.replace(/<[^>]*>|&\w+;|\{\d\}|[A-Za-z']+/g, x => /^[<&{]/.test(x) ? x : word(x));
}
const sheet = n => ({ rows: [], getMaxRows() { return 5000; }, setFrozenRows() {}, setColumnWidth() {}, insertRowsAfter() {},
  getRange(r, c, h) { const me = this; return { setNumberFormat() {}, setValues(v) { v.forEach((x, i) => me.rows[r + i] = x.slice()); }, getValues() { return Array.from({ length: h }, (_, i) => me.rows[r + i] || ['', '']); } }; } });
const book = { getSheetByName: n => sheets[n] || null, insertSheet: n => sheets[n] = sheet(n) };
const box = { SpreadsheetApp: { getActiveSpreadsheet: () => book, flush() {} }, LockService: { getScriptLock: () => ({ waitLock() {}, releaseLock() {} }) },
  LanguageApp: { translate(t, a, b) { calls++; return fake(t, b); } },
  ContentService: { MimeType: { TEXT: 1 }, createTextOutput: t => ({ text: t, setMimeType() { return this; } }) } };
vm.createContext(box); vm.runInContext(fs.readFileSync(path.join(__dirname, '../google-translate/Code.gs'), 'utf8'), box);
http.createServer((q, a) => {
  const u = new URL(q.url, 'http://x');
  if (u.pathname === '/exec') { a.writeHead(302, { Location: '/answer' + u.search }); return a.end(); }     // Google redirects like this too
  if (u.pathname === '/calls') return a.end(JSON.stringify({ calls, tabs: Object.keys(sheets) }));
  a.setHeader('Content-Type', 'text/plain; charset=utf-8'); setTimeout(() => a.end(box.doGet({ parameter: Object.fromEntries(u.searchParams) }).text), 40);
}).listen(+process.argv[2] || 8123, '127.0.0.1');
