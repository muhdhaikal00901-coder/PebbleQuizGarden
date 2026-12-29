# Pebble's Quiz Garden

A quiz game for children aged 4 to 9, written in C# (Windows Forms, .NET Framework 4.x).

## Build it

- **Quick way:** double-click `build.bat`. It uses the C# compiler that is already part of Windows 10 and 11. The game appears in `bin`.
- **Visual Studio:** open `PebbleQuiz.csproj` and press F5.

## Change the questions

Open a file in `data`, such as `data/en/animals.txt`. There is one folder per language. Each line is one question:

    level | question | picture | right answer | wrong | wrong | wrong | fun fact

- Level is 1, 2 or 3. Each level needs at least 10 questions.
- The right answer always comes first. The game mixes the order.
- A name that starts with `:` is a picture from `assets/icons`, such as `:lion`. Use `-` for no picture.
- Keep the same questions in the same order in every language.
- Save the file as UTF-8, then build again.

For a lasting change to any language except English, edit `tools/translations` and run the language tool below. The tool rewrites the other `data` folders.

Counting and Sums make their own questions in `src/Questions.cs`.

## Languages

| Code | Language | Code | Language |
|---|---|---|---|
| en | English | th | Thai |
| ms | Malay | hi | Hindi |
| id | Indonesian | ta | Tamil |
| zh | Chinese (Simplified) | | |

Buttons and messages are in `lang/<code>.txt`. The Words topic teaches English, so its questions stay in English in every language.

### Google Translate

With a script address in `google-translate.txt` (next to the exe), the game offers 43 languages. When a player picks one, `src/Google.cs` asks `google-translate/Code.gs`, which runs in your Google account and uses Google Translate. The result is saved in your Google Sheet and on the player's computer. `google-translate/SETUP-GUIDE.txt` has the steps.

- Built-in languages are used when Google cannot be reached.
- `Code.gs` is made by `tools/make_languages.py` from `tools/Code.template.gs`. If you change any English text, run the tool, paste the new `Code.gs`, deploy a new version, and send out the new game. The old and new versions do not work together.
- To test without the internet: `node tests/fake-google.js 8123`, then `PEBBLE_TEST_SERVER=http://127.0.0.1:8123/exec ./build.sh test`.

To change or add a language:

1. Edit or add `tools/translations/<code>.txt`. The top of `tools/make_languages.py` explains the format.
2. For a new language, add its code to `LANGS` in `tools/make_languages.py` and a line to `L.All` in `src/Lang.cs`. A new alphabet also needs a font in `tools/fonts`.
3. Run `pip install fonttools uharfbuzz pythainlp`, then `python tools/make_languages.py`.
4. Build the game.

## Add a topic

1. Make `data/en/mytopic.txt` and add its translation to each file in `tools/translations`.
2. Add a line for it to `Topic.All` in `src/Questions.cs`, and its name to each file in `tools/translations`. The topic screen fits 8 packets, so replace one or change the layout in `TopicScene`.
3. Add it to `TOPICS` in `tools/make_languages.py` and run that tool. It also updates `files.rsp` and `PebbleQuiz.csproj`.

New pictures (256 x 256 PNG) go in `assets/icons`. Run the tool afterwards.

## Where things are

| File | What it does |
|---|---|
| `src/Program.cs` | Starts the game, window, full screen |
| `src/Game.cs` | Moves between screens, mouse and keyboard |
| `src/Scenes.cs` | Every screen and pop-up |
| `src/Session.cs` | Rules, score, stars, saving |
| `src/Questions.cs` | Topics, question files, number questions |
| `src/Lang.cs` | Languages |
| `src/Google.cs` | Gets translations from Google Translate |
| `src/Garden.cs` | Pebble, flowers, confetti, background |
| `src/Draw.cs` | Colours, text, buttons |
| `src/Audio.cs` | Music, sound effects, reading aloud |
| `tests/Tests.cs` | Automatic checks |

Player progress is saved in `%AppData%\PebbleQuizGarden\save.txt`.
