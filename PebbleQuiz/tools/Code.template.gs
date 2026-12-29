/**
 * Pebble's Quiz Garden: Google Translate helper.
 *
 * The game asks this script for a language. The first time, Google Translate translates the game's text and
 * the result is kept in this Google Sheet, one tab per language. After that the saved text is used.
 * You can correct any translation in column B of its tab. Players get it the next time the game updates.
 *
 * It only translates the game's own text, so nobody can use your address to translate other things.
 *
 * @OnlyCurrentDoc
 */
var VERSION = /*VERSION*/;
var LANGUAGES = /*LANGUAGES*/;
var PART = 150;         // texts sent to the game at a time

function onOpen() {
  SpreadsheetApp.getUi().createMenu('Pebble')
    .addItem('Test Google Translate', 'testTranslate')
    .addItem('Translate a language now', 'translateNow')
    .addToUi();
}

function testTranslate() {
  SpreadsheetApp.getUi().alert('Google Translate says: ' + LanguageApp.translate('What does a panda eat most?', 'en', 'ms'));
}

function translateNow() {
  var ui = SpreadsheetApp.getUi();
  var r = ui.prompt('Which language code?', 'For example: vi, ja, ko, fr', ui.ButtonSet.OK_CANCEL);
  if (r.getSelectedButton() !== ui.Button.OK) return;
  var lang = r.getResponseText().trim();
  if (LANGUAGES.indexOf(lang) < 0) { ui.alert('The game does not have that code. It has: ' + LANGUAGES.join(', ')); return; }
  for (var p = 0; p * PART < TEXTS.length; p++) getPart(lang, p);
  ui.alert('Done. Look at the tab named ' + lang + '.');
}

function doGet(e) {
  var q = (e && e.parameter) || {};
  var out;
  if (!q.lang) out = 'Pebble translator is working.';
  else if (LANGUAGES.indexOf(q.lang) < 0) out = 'ERROR unknown language';
  else if (q.v !== VERSION) out = 'ERROR different version';
  else {
    var parts = Math.ceil(TEXTS.length / PART), part = parseInt(q.part, 10);
    if (!(part >= 0 && part < parts)) out = 'ERROR no such part';
    else {
      try { out = ['PEBBLE', VERSION, part, parts].join(' ') + '\n' + getPart(q.lang, part).join('\n'); }
      catch (err) { out = 'ERROR ' + String(err).replace(/\s+/g, ' '); }
    }
  }
  return ContentService.createTextOutput(out).setMimeType(ContentService.MimeType.TEXT);
}

/** Saved translations for one part. Missing ones are translated and saved first. */
function getPart(lang, part) {
  var from = part * PART, english = TEXTS.slice(from, from + PART);
  var done = readPart(lang, from, english);
  if (done.indexOf('') < 0) return done;
  var lock = LockService.getScriptLock();
  lock.waitLock(60000);       // two players may ask for a new language at the same moment
  try {
    done = readPart(lang, from, english);
    var need = [];
    for (var i = 0; i < done.length; i++) if (done[i] === '') need.push(i);
    if (need.length) {
      var result = translateAll(need.map(function (n) { return english[n]; }), lang);
      need.forEach(function (n, k) { done[n] = result[k]; });
      var cells = english.map(function (t, n) { return [safe(t), safe(done[n])]; });
      var range = tab(lang).getRange(from + 2, 1, cells.length, 2);
      range.setNumberFormat('@');         // plain text, so nothing turns into a date or a formula
      range.setValues(cells);
      SpreadsheetApp.flush();
    }
    return done;
  } finally { lock.releaseLock(); }
}

function safe(t) { return /^[=+\-@']/.test(t) ? "'" + t : t; }

function tab(lang) {
  var book = SpreadsheetApp.getActiveSpreadsheet(), s = book.getSheetByName(lang);
  if (!s) {
    s = book.insertSheet(lang);
    if (s.getMaxRows() < TEXTS.length + 1) s.insertRowsAfter(s.getMaxRows(), TEXTS.length + 1 - s.getMaxRows());
    s.getRange(1, 1, 1, 2).setValues([['English (do not change)', 'Translation (you can correct this)']]);
    s.setFrozenRows(1); s.setColumnWidth(1, 420); s.setColumnWidth(2, 420);
  }
  return s;
}

function readPart(lang, from, english) {
  var s = SpreadsheetApp.getActiveSpreadsheet().getSheetByName(lang);
  if (!s) return english.map(function () { return ''; });
  var rows = s.getRange(from + 2, 1, english.length, 2).getValues();
  return english.map(function (t, i) {        // a changed English text is translated again
    var was = String(rows[i][0]).replace(/^'/, ''), now = String(rows[i][1]).replace(/^'/, '');
    return was === t.replace(/^'/, '') ? now.replace(/\s*[\r\n]+\s*/g, ' ').trim() : '';
  });
}

/** Sends many short texts in one go, because Google limits the number of calls per day. */
function translateAll(texts, lang) {
  var out = [], i = 0;
  while (i < texts.length) {
    if (/\{\d\}/.test(texts[i])) { out.push(withBlanks(texts[i], lang)); i++; continue; }
    var group = [], size = 0;
    while (i + group.length < texts.length && group.length < 25 && size < 2000 && !/\{\d\}/.test(texts[i + group.length])) {
      size += texts[i + group.length].length; group.push(texts[i + group.length]);
    }
    var lines = LanguageApp.translate(group.join('\n'), 'en', lang).split(/\r?\n/).map(function (x) { return x.trim(); });
    if (lines.length !== group.length || lines.indexOf('') >= 0)
      lines = group.map(function (t) { return LanguageApp.translate(t, 'en', lang).replace(/\s+/g, ' ').trim() || t; });
    out = out.concat(lines); i += group.length;
  }
  return out;
}

/** Texts such as "Score {0}" keep their {0}, which the game fills in. */
function withBlanks(t, lang) {
  var html = t.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/\{\d\}/g, '<span translate="no" class="notranslate">$&</span>');
  var r = LanguageApp.translate(html, 'en', lang, { contentType: 'html' });
  return r.replace(/<[^>]*>/g, '').replace(/&lt;/g, '<').replace(/&gt;/g, '>').replace(/&quot;/g, '"').replace(/&#0?39;/g, "'").replace(/&nbsp;/g, ' ').replace(/&amp;/g, '&').replace(/\s+/g, ' ').trim();
}

var TEXTS = /*TEXTS*/;
