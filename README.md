# FutharkTrainer

![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-lightgrey)
![.NET 10](https://img.shields.io/badge/.NET-10-lightgrey)
![Installable web app](https://img.shields.io/badge/PWA-installable-lightgrey)
[![License: MIT](https://img.shields.io/badge/license-MIT-blue)](LICENSE)
[![GitHub stars](https://img.shields.io/github/stars/kreaton/FutharkTrainer?style=flat&logo=github&color=yellow)](https://github.com/kreaton/FutharkTrainer/stargazers)

⭐ If FutharkTrainer helps you read a rune stone, [star it on GitHub](https://github.com/kreaton/FutharkTrainer). It's free, made by one developer, and stars are how other people find it. I'd also be grateful if you [buy me a coffee ☕](https://www.buymeacoffee.com/phejndorf) to show your appreciation.

![FutharkTrainer: a longship whose shields are the runes, above the first lesson](images/banner.png)

**Learn to read and carve runes: the Elder Futhark, the Viking Age Younger Futhark and the medieval runes.**

▶️ **Try it:** <https://kreaton.github.io/FutharkTrainer/>

It is a Blazor WebAssembly app (.NET 10) that runs entirely in the browser, with no server or backend. Your progress is saved in the browser.

## What's in it

| Row | Period | Runes |
|---|---|---|
| **Older** | c. 150–750 | 24, the Elder Futhark |
| **Later** | c. 800–1100 | 16, the Younger Futhark, in Danish long-branch or Swedish and Norwegian short-twig form |
| **Medieval** | c. 1100–1500 | 26, with dotted runes for the sounds the Viking Age row lacked |

- **Learn** introduces the runes a few at a time, each with its name, meaning, sound and a memory hint, and asks about the weak ones most. Every rune is a shield on the ship; learn it and the shield is painted, yellow and black in turn as on the Gokstad ship.
- **Read** shows a word or an inscription in runes to type in letters; **Carve** does the opposite, on a keyboard of runes.
- **Runes** lists each row, compares the shapes through the ages and has a printable sheet per row.
- **Inscriptions** has lines from the golden horn of Gallehus, the Jelling and Rök stones, the Bergen rune sticks and Codex Runicus.
- **Your name** spells a name in runes, sound by sound.

## Caveats

- The names of the older runes are reconstructions, and the memory hints describe the shapes; they are not historical explanations.
- The transliterations were not checked line by line against a scholarly edition. Lines marked “spelling evened out” are regularised.
- Real carvers varied their runes far more than a font can show.

## Project layout

```
FutharkTrainer.slnx
src/FutharkTrainer/
  Data/              Rune rows, inscriptions, lesson logic, name spelling, saved progress
  Components/        The longship, row picker, keyboard and rune facts
  Pages/             Trainer (Home), Runes, Inscriptions, Your name, printable sheet
  wwwroot/           Styling, fonts, wood textures, icons
tests/FutharkTrainer.Tests/  Console tests of the data and the lesson logic
art/icon.svg         Source of the app icon
tools/
  make-wood.py       Draws the wood textures (Python with numpy and Pillow)
  make-icons.ps1     Renders the icons from art/icon.svg
  make-banner.ps1    Takes the README banner from the running app
```

## Running locally

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run --project src/FutharkTrainer
```

Then open http://localhost:5153. Stop the app before building it again.

## Tests

```bash
dotnet run --project tests/FutharkTrainer.Tests
```

## Publishing

Pushing to `main` runs the tests, builds the app and deploys it to GitHub Pages (<https://kreaton.github.io/FutharkTrainer/>) with [`.github/workflows/deploy.yml`](.github/workflows/deploy.yml). The version is `1.0.<run number>`, set in [`Directory.Build.props`](Directory.Build.props).

## Icons and banner

```bash
powershell -File tools/make-icons.ps1
powershell -File tools/make-banner.ps1   # with the app running on localhost:5153
```

## Changelog

See [CHANGELOG.md](https://github.com/kreaton/FutharkTrainer/blob/changelog/CHANGELOG.md) for what changed in each deployed version. It is rebuilt from the commit history after every deploy (`.github/workflows/changelog.yml`).

## License & Authorship

This project is distributed under the terms of the [MIT License](LICENSE).

**AI authorship note:** Most of the source code in this repository was generated with AI coding agents (Claude Code), under my direction and review. Purely AI-generated material may not be eligible for copyright protection in some jurisdictions. To the extent any part of this project is protected by copyright, it is licensed under the MIT License, and the license's warranty and liability disclaimers apply to the project as a whole.

<!-- notices:start -->
### Independent development

FutharkTrainer is an independent, personal project developed by Per Hejndorf. It is not affiliated with, endorsed by or sponsored by the font authors, museums, Microsoft or any other rights holder. Product names and logos are trademarks of their respective owners and are used only to identify the services and tools the project works with.

### Third-party notices and asset provenance

[THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) lists every third-party library, font and text source the project uses, with version, licence, source and whether it was modified. All fonts are under the SIL Open Font License. It also records where the icons and images came from and how they are licensed.
<!-- notices:end -->
