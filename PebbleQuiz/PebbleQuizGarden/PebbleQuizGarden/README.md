# Pebble's Quiz Garden

A quiz game for children: ASP.NET Core Razor Pages, .NET 8. It uses no database and no extra packages.

## Run it

- **Visual Studio:** open `PebbleQuizGarden.slnx`, or `PebbleQuizGarden/PebbleQuizGarden.sln` in an older version, then press F5.
- **Command line:** in the `PebbleQuizGarden` folder, run `dotnet run`, then open http://localhost:5321

## Where things are

| Folder | What is in it |
|---|---|
| `Data` | Questions, button words, Quran and Iqra lists as JSON, and `AppDataContext.cs`, which reads them |
| `Models` | One class for each kind of data |
| `Services` | `GameDataService.cs` prepares the data for the game |
| `Helpers` | `GamePageModel.cs`, the base class of every page |
| `Pages` | One folder for each part of the game |
| `Pages/Shared` | `_Layout.cshtml` and the garden background |
| `wwwroot/css`, `wwwroot/js/pages` | One style file and one script for each folder in `Pages` |
| `wwwroot/js/core` | Sound, voices, the recitation pointer and other shared parts |
| `wwwroot/voice`, `wwwroot/quran` | Recorded voices, and the text of the 30 juz |

`js/site.js` changes the screen and handles clicks. Each page address, such as `/Quran`, opens the same game
at that screen, because music and voices would stop if the browser loaded a new page.

## Change a question

Open `Data/Questions/ms.json` (or another language), change it, save, and refresh the page.
On a live website, restart the website. If a sentence changes, its recorded voice no longer matches.

- `level`: 1 = ages 4 to 5, 2 = ages 6 to 7, 3 = ages 8 to 9
- `picture`: a name from `Data/pictures.json` with `:` in front, or `-` for none
- `wrong`: always three wrong answers

## Put it online

Run `dotnet publish -c Release`, then copy the `publish` folder to a host that supports .NET 8.

Keep `LICENSES.txt` with the game. No sheikh's recitation is included.
