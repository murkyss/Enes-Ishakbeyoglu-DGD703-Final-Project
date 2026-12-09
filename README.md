# Borsacı Paniği: Hisseleri Çökert!

> A first-person, PSX-style office game where you have to crash your own company's stock from $100 to $0 before the workday ends, without the Financial Police noticing.

Name: Enes İSHAKBEYOĞLU · Student No: 240404019 · GitHub: murkyss  
Unity version: 6000.6.7f1 (Built-in Render Pipeline)  
Figma board: https://www.figma.com/design/pz2JSEPNI48ZRpj4GyhNJ9  

## 1. Concept

It is 1999 in a tube-monitor stock exchange office. The CEO has fled on a private jet and left the company to an intern. You have until the end of the shift to sink the share price to $0. If it falls too fast, the Financial Police call it manipulation. If it falls too slowly, the shift ends. You sabotage, calm investors on the red phone and dodge the inspector, all inside one chaotic room. The campaign has four companies, each with its own map and one new rule.

## 2. Core Mechanic

- The player: walks around the office in first person, shreds secret files, writes fake news on computers, throws the water jug at servers, and answers investors on the red phone to control how fast the stock falls.
- Win when: the share price reaches $0 before the shift ends (stars: ★ crash it · ★★ stay 65% in the yellow zone · ★★★ company-specific mission).
- Lose when: the shift ends, the Financial Police alarm runs out (4 s in the red zone), or the inspector collects 3 suspicions (trading ban).

## 3. Controls

| Key / Input | Action |
|---------------|----------|
| W A S D / Shift | Walk / run |
| Mouse | Look |
| E | Pick up, use, sit at computer, answer phone |
| Left click | Throw / hit with wrench |
| 1 / 2 / 3 or mouse | Answer the investor on the phone |
| Q | Drop item |
| F | Flashlight |
| M | Mute |
| ESC | Pause (leaves the computer first if you are using one) |

## 4. UI Vision

- Feel: dark, tense and a little funny. A paper-and-CRT office world: manila folders, a pager, a corkboard, thermal fax paper, a newspaper front page.
- Inspirations: Papers, Please (documents and stamps as UI), Lethal Company (low-fi horror comedy), PSX-era games (dithered low resolution), DOS menus. From these I took: paper props as screens, rubber-stamp feedback, a low-res look.
- At a glance the player sees, on the pager: price, zone colour (green / yellow / red), a mini chart and the shift clock; three file icons show suspicion; the held item and the interaction prompt sit next to the object.

## 5. Style Guide

| | |
|---|---|
| Font(s) | Alfa Slab One and Anton (titles), Sofia Sans Extra Condensed (headlines), IBM Plex Mono and VT323 (terminal, body), Caveat (handwriting). All OFL, Turkish characters tested |
| Colours | #231A0B (ink / text), #B81C22 (stamp red), #D39B00 (amber), #47FF7A / #FFD23A / #FF4433 (green / yellow / red zones), #6A3DF0 (stars) |
| Button style | Menu rows inside a manila folder; the selected row is highlighted with phosphor green and black text. Pause is a DOS-style window |
| Reference resolution | 1920 × 1080, scaled by height |

## 6. Project Structure

Current layout (the game was built as a game jam project and keeps its own Turkish module names):

```
Assets/
  BorsaciPanigi/
    Sahne/       BorsaciPanigi (office), BorsaciPanigi_Atlas (Friday 17:57 map)
    Scripts/     game, HUD, audio, network (Ag/)
    Arayuz/      UI sprites, fonts, layout.json
    Editor/      scene and UI builders
    Prefablar/   Materyaller/ Modeller/ Meshler/ Sesler/ Resources/
```

- Scenes in Build order: 0 Splash (`Assets/Scenes/Splash.unity`) · 1 BorsaciPanigi (menu and game) · 2 BorsaciPanigi_Atlas
- The menu, settings, pause and end screens are drawn in the same scene by `Scripts/Hud.cs`.
- Detailed developer notes (rules, level data, build steps): [docs/DevNotes.md](docs/DevNotes.md)
- New files made for this course follow the template: `Assets/Scenes/Splash.unity`, `Assets/Scripts/SplashScreen.cs`, `Assets/Art/UI/UI_Bar_Fill.png`.
- The game's original files keep their game-jam names under `Assets/BorsaciPanigi/`. Moving them to `Scenes / Scripts / Art/UI / Fonts / Prefabs / Audio` with English PascalCase names is planned.

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|------------------|------------|----------|----------|
| 1 | Splash | Logo, loading bar | Main Menu (auto) | In Unity |
| 2 | Main Menu | Folder with title; Continue shift, Online mode, Settings, Credits, End shift | Company map, Settings, Quit | In Unity |
| 3 | Settings | Master / music / office volume sliders, speech toggle, PSX resolution, CRT, screen shake, flash, mouse sensitivity, invert | Main Menu / Pause | In Unity |
| 4 | Game HUD | Pager (price, zone, mini chart), shift clock, suspicion files, held item, prompts | Pause, Game Over | In Unity |
| 5 | Pause | Resume, Restart, Settings, Company map, Main Menu | Game, Settings, Main Menu | In Unity |
| 6 | Game Over / Win | Newspaper front page, market table, stars, Next company / Retry | Game, Main Menu | In Unity |

Extra screens: company map (corkboard), fax briefing, story documents, tutorial, Bahamas catalogue (shop), credits.

## 8. Juice List

Most screen animations use the project's own spring animator (`Scripts/Arayuz/Animasyon`). The main menu juice uses DOTween (`Scripts/Arayuz/MainMenuJuice.cs`).

| # | Where | Effect | Trigger | DOTween | Status |
|---|----------|---------|-----------|---------------|----------|
| 1 | Screen changes | Slide / scale in with spring | Screen opens | DOMove, DOScale | Done (own animator) |
| 2 | Main Menu rows | Selection animation | Selection changes | DOPunchScale | Done (own animator) |
| 3 | Settings rows and sliders | Row move, slider knob, tick mark | Selection / value change | DOMove, DOPunchScale | Done (own animator) |
| 4 | Pause menu | DOS window opens, row select | Esc | DOScale | Done (own animator) |
| 5 | Police alarm | Red/blue flash, "MALİ POLİS!" stamp | Alarm triggers | DOFade, DOPunchScale | Done |
| 6 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | Done |
| 7 | Main Menu folder (title) | Slow breathing | Always (loop) | DOScale + Yoyo | Done |
| 8 | Main Menu rows | Punch scale | Click / Enter | DOPunchScale | Done |

## 9. Playtest

(Filled in class on 17 December.)
- Tester:
- What confused them:
- What they liked:
- What I changed after the test:

## 10. AI Use

- **Claude (Anthropic):** fixing errors and bugs in the Unity C# scripts.
- **Higgsfield AI:** generating images (story scenes and newspaper photos).

## 11. Credits & Licences

- Fonts (SIL OFL, Google Fonts): Alfa Slab One, Anton, Sofia Sans Extra Condensed, Bitcount Single, Jersey 15, Handjet, Tinos, Black Ops One, Mansalva, IBM Plex Mono, VT323, Caveat, Abril Fatface, Old Standard TT, Courier Prime.
- PSX Style Opulent Office by valsekamerplant (`Assets/PSXOffice`): https://valsekamerplant.itch.io/psx-style-opulent-office · CC0.
- PSX Kitchen Pack by Punga (`Assets/PSXMutfak`): https://punga9.itch.io/psx-kitchen-pack · free for commercial and non-commercial use, attribution not required.
- Low Poly Office by Polygonal Mind (`Assets/PolygonalMind`): Unity Asset Store · Standard Unity Asset Store EULA.
- Fax, phone and coffee machine models (`Assets/BorsaciPanigi/Modeller/Cosmos`): Cosmos.
- DOTween (HOTween v2) by Demigiant: Unity Asset Store · free version.
- Facepunch.Steamworks: MIT.
- Story images (`Assets/BorsaciPanigi/Arayuz/Hikaye`) and newspaper photos: generated with Higgsfield AI.
- Sounds and music: synthesised in code (`Scripts/Ses.cs`, `Scripts/MuzikSentez.cs`, `Scripts/OyunMuzigi.cs`).
