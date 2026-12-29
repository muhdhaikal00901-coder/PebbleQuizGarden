/* Quran and Iqra labels, and the text of each juz */

/* Al-Quran: the title-screen name, then the line shown while a surah has no recitation file */
const QT = {
    en: ['Al-Quran', 'Recitation for this surah has not been added yet.'],
    ms: ['Al-Quran', 'Bacaan untuk surah ini belum ditambah.'],
    id: ["Al-Qur'an", 'Bacaan untuk surah ini belum ditambahkan.'],
    zh: ['古兰经', '这一章还没有添加诵读录音。'],
    th: ['อัลกุรอาน', 'ยังไม่ได้เพิ่มเสียงอ่านของซูเราะฮ์นี้'],
    hi: ['क़ुरआन', 'इस सूरह की तिलावत अभी नहीं जोड़ी गई है।'],
    ta: ['குர்ஆன்', 'இந்த சூராவின் ஓதல் இன்னும் சேர்க்கப்படவில்லை.'],
    ar: ['القرآن الكريم', 'لم تُضف تلاوة هذه السورة بعد.'],
    jawi: ['القرءان', 'باچاءن اونتوق سوره اين بلوم دتمبه.'],
};
/* meanings and Iqra lessons are written in Malay, Indonesian and English; the other languages show English */
const M3 = () => ({ ms: 'ms', jawi: 'ms', id: 'id' })[code()] || 'en',
    MT = {
        ms: [
            'Cara baca',
            'Dengar semua',
            'Maksud',
            'Dengar maksud',
            'Tambah MP3 bacaan',
            'Untuk ibu bapa: pilih fail MP3 bacaan guru atau qari. Fail disimpan pada peranti ini sahaja.',
            'Fail ini tidak dapat dimainkan.',
            'Tukar MP3',
        ],
        id: [
            'Cara baca',
            'Dengar semua',
            'Arti',
            'Dengar arti',
            'Tambah MP3 bacaan',
            'Untuk orang tua: pilih file MP3 bacaan guru atau qari. File hanya disimpan di perangkat ini.',
            'File ini tidak bisa diputar.',
            'Ganti MP3',
        ],
        en: [
            'How to read it',
            'Hear all',
            'Meaning',
            'Hear the meaning',
            'Add a recitation MP3',
            'For parents: choose an MP3 of a teacher or reciter. It is kept on this device only.',
            'This file could not be played.',
            'Change MP3',
        ],
    },
    mt = (i) => MT[M3()][i];
/* 30 juz: the text of each juz is its own file, loaded when it is opened */
const XT = {
        ms: [
            'Juzuk',
            'Surah pendek dengan maksud',
            'Sambung baca',
            'Tambah MP3 bacaan',
            '{0} daripada 114 surah ada bacaan pada peranti ini.',
            'Audio bermula dari ayat 1.',
            'Memuatkan...',
            'Teks tidak dapat dimuatkan. Cuba lagi.',
            'Menambah {0} / {1}...',
            '{0} fail tidak dapat ditambah.',
            'Untuk ibu bapa: pilih semua fail MP3 sekali gus. Nombor pada nama fail ialah nombor surah, contohnya 036.mp3. Fail kekal pada peranti ini sahaja.',
            'Ayat',
            'Menyediakan penunjuk... {0}%',
            'Penunjuk tidak dapat disediakan untuk fail ini.',
            'Betulkan penunjuk',
            'Mainkan audio. Tekan setiap ayat tepat ketika sheikh mula membacanya.',
            'Siap',
            'Set semula',
            'Ikut bacaan',
        ],
        id: [
            'Juz',
            'Surah pendek dengan arti',
            'Lanjut baca',
            'Tambah MP3 bacaan',
            '{0} dari 114 surah punya bacaan di perangkat ini.',
            'Audio mulai dari ayat 1.',
            'Memuat...',
            'Teks tidak bisa dimuat. Coba lagi.',
            'Menambah {0} / {1}...',
            '{0} file tidak bisa ditambah.',
            'Untuk orang tua: pilih semua file MP3 sekaligus. Nomor pada nama file adalah nomor surah, misalnya 036.mp3. File hanya disimpan di perangkat ini.',
            'Ayat',
            'Menyiapkan penunjuk... {0}%',
            'Penunjuk tidak bisa disiapkan untuk file ini.',
            'Perbaiki penunjuk',
            'Putar audio. Tekan setiap ayat tepat saat syekh mulai membacanya.',
            'Selesai',
            'Atur ulang',
            'Ikuti bacaan',
        ],
        en: [
            'Juz',
            'Short surahs with meaning',
            'Continue reading',
            'Add recitation MP3s',
            '{0} of 114 surahs have a recitation on this device.',
            'The audio starts from verse 1.',
            'Loading...',
            'The text did not load. Try again.',
            'Adding {0} / {1}...',
            '{0} files could not be added.',
            'For parents: choose all the MP3 files at once. The number in the file name is the surah number, for example 036.mp3. Files stay on this device only.',
            'Verses',
            'Preparing the pointer... {0}%',
            'The pointer could not be prepared for this file.',
            'Correct the pointer',
            'Play the audio. Press each verse just as the sheikh starts it.',
            'Done',
            'Reset',
            'Follow the voice',
        ],
    },
    xt = (i, ...a) => XT[M3()][i].replace(/\{(\d)\}/g, (m, n) => a[n]);
let jz = 1,
    sr = { n: 1, from: 1, to: 7, j: 0 },
    qmsg = '';
const juzText = {},
    loadJuz = (j) =>
        juzText[j] ||
        (juzText[j] = fetch(`quran/juz-${String(j).padStart(2, '0')}.json`)
            .then((r) => {
                if (!r.ok) throw 0;
                return r.json();
            })
            .then((t) => (juzText[j] = t))
            .catch((e) => {
                delete juzText[j];
                throw e;
            }));
let iq = { l: 0, p: 0 },
    lit = -1,
    seq = false;
const mine = new Set(),
    held = new Map();
