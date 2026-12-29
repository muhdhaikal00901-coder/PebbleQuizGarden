/* Topics, stickers and languages */

const TOPICS = [
    ['animals', 'lion', '#c96a10', '#93480a'],
    ['shapes', 'artist-palette', '#d6437f', '#9e2457'],
    ['count', 'lady-beetle', '#2e9c5b', '#1c6f3e'],
    ['sums', 'abacus', '#2580c3', '#155a8d'],
    ['space', 'rocket', '#5a4bb5', '#3c3088'],
    ['body', 'tooth', '#16918a', '#0b6660'],
    ['food', 'strawberry', '#db4b40', '#a02c23'],
    ['words', 'open-book', '#8a4fbf', '#63338f'],
];
const STICKERS =
    'teddy-bear cupcake rocket unicorn t-rex rainbow racing-car parrot robot crown mermaid ghost castle violin peacock magic-wand flying-saucer dragon-face carousel-horse gem-stone desert-island fairy ferris-wheel trophy'.split(
        ' ',
    );
const LANGS = [
    ['en', 'English', 'English', 'en'],
    ['ms', 'Bahasa Melayu', 'Malay', 'ms'],
    ['id', 'Bahasa Indonesia', 'Indonesian', 'id'],
    ['zh', '简体中文', 'Chinese', 'zh'],
    ['th', 'ไทย', 'Thai', 'th'],
    ['hi', 'हिन्दी', 'Hindi', 'hi'],
    ['ta', 'தமிழ்', 'Tamil', 'ta'],
    ['ar', 'العربية', 'Arabic', 'ar'],
    ['jawi', 'بهاس ملايو', 'Jawi', 'ms-Arab'],
];
const rtl = () => code() == 'ar' || code() == 'jawi';
