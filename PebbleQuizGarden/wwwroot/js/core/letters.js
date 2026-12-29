/* ABC, picture cards, Arabic and Jawi letters */

const ABC = [
    ['Apple', 'red-apple'],
    ['Ball', 'soccer-ball'],
    ['Cat', 'cat'],
    ['Dog', 'dog-face'],
    ['Elephant', 'elephant'],
    ['Fish', 'fish'],
    ['Giraffe', 'giraffe'],
    ['House', 'house'],
    ['Ice cream', 'ice-cream'],
    ['Jewel', 'gem-stone'],
    ['Kite', 'kite'],
    ['Lion', 'lion'],
    ['Monkey', 'monkey'],
    ['Nose', 'nose'],
    ['Owl', 'owl'],
    ['Pig', 'pig'],
    ['Quack', 'duck'],
    ['Rabbit', 'rabbit'],
    ['Sun', 'sun'],
    ['Teddy', 'teddy-bear'],
    ['Umbrella', 'umbrella'],
    ['Violin', 'violin'],
    ['Whale', 'whale'],
    ['Fox', 'fox'],
    ['Yellow', 'c-yellow'],
    ['Zebra', 'zebra'],
];
let letter = 0,
    cnt = { n: 1, hit: [] };
/* picture cards for ages 1 to 3: ten pictures a set, words in the same order in every language */
const WEE = {
    animals: {
        p: 'cat-face dog-face cow-face duck fish rabbit lion monkey-face elephant frog',
        en: 'Cat|Dog|Cow|Duck|Fish|Rabbit|Lion|Monkey|Elephant|Frog',
        ms: 'Kucing|Anjing|Lembu|Itik|Ikan|Arnab|Singa|Monyet|Gajah|Katak',
        ar: 'قطة|كلب|بقرة|بطة|سمكة|أرنب|أسد|قرد|فيل|ضفدع',
        jawi: 'کوچيڠ|انجيڠ|لمبو|ايتيق|ايکن|ارنب|سيڠا|موڽيت|ݢاجه|کاتق',
        id: 'Kucing|Anjing|Sapi|Bebek|Ikan|Kelinci|Singa|Monyet|Gajah|Katak',
        zh: '猫|狗|牛|鸭子|鱼|兔子|狮子|猴子|大象|青蛙',
        th: 'แมว|หมา|วัว|เป็ด|ปลา|กระต่าย|สิงโต|ลิง|ช้าง|กบ',
        hi: 'बिल्ली|कुत्ता|गाय|बत्तख|मछली|खरगोश|शेर|बंदर|हाथी|मेंढक',
        ta: 'பூனை|நாய்|பசு|வாத்து|மீன்|முயல்|சிங்கம்|குரங்கு|யானை|தவளை',
    },
    shapes: {
        p: 'c-red c-blue c-green c-yellow c-purple s-circle s-square s-triangle s-star s-heart',
        en: 'Red|Blue|Green|Yellow|Purple|Circle|Square|Triangle|Star|Heart',
        ms: 'Merah|Biru|Hijau|Kuning|Ungu|Bulatan|Segi empat sama|Segi tiga|Bintang|Hati',
        ar: 'أحمر|أزرق|أخضر|أصفر|بنفسجي|دائرة|مربع|مثلث|نجمة|قلب',
        jawi: 'ميره|بيرو|هيجاو|کونيڠ|اوڠو|بولتن|سݢي امڤت سام|سݢي تيݢ|بينتڠ|هاتي',
        id: 'Merah|Biru|Hijau|Kuning|Ungu|Lingkaran|Persegi|Segitiga|Bintang|Hati',
        zh: '红色|蓝色|绿色|黄色|紫色|圆形|正方形|三角形|星形|心形',
        th: 'สีแดง|สีน้ำเงิน|สีเขียว|สีเหลือง|สีม่วง|วงกลม|สี่เหลี่ยมจัตุรัส|สามเหลี่ยม|ดาว|หัวใจ',
        hi: 'लाल|नीला|हरा|पीला|बैंगनी|गोला|वर्ग|त्रिभुज|तारा|दिल',
        ta: 'சிவப்பு|நீலம்|பச்சை|மஞ்சள்|ஊதா|வட்டம்|சதுரம்|முக்கோணம்|நட்சத்திரம்|இதயம்',
    },
    food: {
        p: 'red-apple banana tangerine grapes strawberry watermelon carrot bread egg glass-of-milk',
        en: 'Apple|Banana|Orange|Grapes|Strawberry|Watermelon|Carrot|Bread|Egg|Milk',
        ms: 'Epal|Pisang|Oren|Anggur|Strawberi|Tembikai|Lobak merah|Roti|Telur|Susu',
        ar: 'تفاحة|موزة|برتقالة|عنب|فراولة|بطيخ|جزرة|خبز|بيضة|حليب',
        jawi: 'ايڤل|ڤيسڠ|اورين|اڠݢور|ستراوبري|تمبيکاي|لوبق ميره|روتي|تلور|سوسو',
        id: 'Apel|Pisang|Jeruk|Anggur|Stroberi|Semangka|Wortel|Roti|Telur|Susu',
        zh: '苹果|香蕉|橙子|葡萄|草莓|西瓜|胡萝卜|面包|鸡蛋|牛奶',
        th: 'แอปเปิล|กล้วย|ส้ม|องุ่น|สตรอว์เบอร์รี|แตงโม|แครอท|ขนมปัง|ไข่|นม',
        hi: 'सेब|केला|संतरा|अंगूर|स्ट्रॉबेरी|तरबूज|गाजर|ब्रेड|अंडा|दूध',
        ta: 'ஆப்பிள்|வாழைப்பழம்|ஆரஞ்சு|திராட்சை|ஸ்ட்ராபெர்ரி|தர்பூசணி|கேரட்|ரொட்டி|முட்டை|பால்',
    },
};
/* Arabic and Jawi letters: Arabic names in Arabic, Jawi names in Rumi */
const HIJ = {
    ar: {
        get t() {
            return rtl() ? 'ألف باء تاء' : 'Alif Ba Ta';
        },
        v: 'ar',
        l: 'ا ب ت ث ج ح خ د ذ ر ز س ش ص ض ط ظ ع غ ف ق ك ل م ن ه و ي'.split(' '),
        w: 'ألف باء تاء ثاء جيم حاء خاء دال ذال راء زاي سين شين صاد ضاد طاء ظاء عين غين فاء قاف كاف لام ميم نون هاء واو ياء'.split(' '),
    },
    jawi: {
        t: 'Jawi',
        v: 'ms',
        l: 'ا ب ت ث ج چ ح خ د ذ ر ز س ش ص ض ط ظ ع غ ڠ ف ڤ ق ک ݢ ل م ن و ۏ ه ي ڽ'.split(' '),
        w: 'Alif Ba Ta Tsa Jim Ca Ha Kha Dal Zal Ra Zai Sin Syin Sad Dad Ta Za Ain Ghain Nga Fa Pa Qaf Kaf Ga Lam Mim Nun Wau Va Ha Ya Nya'.split(
            ' ',
        ),
    },
};
let hij = { s: 'ar', n: 0 };
const hijVoice = () => HIJ[hij.s].v;
let wee = { s: 'animals', n: 0 },
    nest = 'topics';
const weeWords = () => (WEE[wee.s][code()] || WEE[wee.s].en).split('|');
