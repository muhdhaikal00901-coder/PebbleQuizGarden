# Pebble's Quiz Garden

A quiz game for children: ASP.NET Core Razor Pages, .NET 8, SQL Server.

## Open it in Visual Studio

1. Double-click `PebbleQuizGarden.sln`, next to this project's folder.
2. Wait until Visual Studio has downloaded the packages. The first time needs internet.
3. Press F5. The game opens in the browser.

The first start creates the database `PebbleQuizGarden` in SQL Server LocalDB and fills it with the questions.
Without a database the game still works, but questions cannot be changed.

## Change questions

1. In `appsettings.json`, under `Admin`, type your own password between the empty quotes.
2. Start the game and go to `/Question`, for example http://localhost:5321/Question
3. Sign in with the username `admin` and your password.

Remove the password before you give the code to someone else.
A new or changed sentence has no recorded voice. Each level keeps at least ten questions, because a round has ten.

## Where things are

| Folder | What is in it |
|---|---|
| `Data` | `AppDbContext.cs`, `DatabaseSetup.cs`, and the first questions, button words, Quran and Iqra lists as JSON |
| `Documents` | The PDF list of questions |
| `Helpers` | Base classes of the pages, the list of languages and topics, and paging |
| `Migrations` | Creates the `Questions` table |
| `Models` | One class for each kind of data |
| `Pages` | One folder for each part: `Question` and `Login` for you, the others for the game |
| `Pages/Shared` | `_Layout.cshtml` for managing questions, `_GameLayout.cshtml` for the game |
| `Services` | Prepares the questions and the game data |
| `wwwroot` | `css`, `images`, `js`, `lib`, and the game's `fonts`, `voice` and `quran` |

`wwwroot/js/pages` and `wwwroot/css` have one file for each game folder in `Pages`.
Once the database exists, change questions on the Question page. The files in `Data/Questions` only fill a new database.

## Put it online

Publish from Visual Studio to a host that supports .NET 8 and SQL Server. Set `DefaultConnection` and
the admin password in the settings of the host.

Keep `LICENSES.txt` with the game. No sheikh's recitation is included.
