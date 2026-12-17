# AGENTS.md - ICONzinho

Context for AI coding agents working on this repo. User docs are in `README.md`; this file covers how the project is built, what was decided and why, and what must not break.

## What it is

Windows app that turns images into anti-aliased multi-size `.ico` files and packs `.ico` files into resource-only `.dll` icon libraries (for the "Change Icon" dialog of shortcuts and folders). It also extracts the icons of any `.exe`/`.dll` back to `.ico`. Used from the right-click menu (classic and Windows 11 modern menu) and from the `iconz` command. Installer in Portuguese and English. Current version: 1.7.0 (2026-12-17, not released yet). MIT. Author shown everywhere: `frankinyu_SKETCH`.

Why it exists: common converters make the small sizes (16, 32) jagged. Compared against PNGs exported from Photoshop, Lanczos 3 was the closest match, so that is the filter used.

## Stack and layout

- C# on the .NET Framework 4 that ships with Windows, compiled with Windows' own `csc`. No dependencies.
- `src/` - one `.cs` file per area (converter, resampler, ICNS reader, icon library, CLI, installer, uninstaller...).
- `src/menu/` - the Windows 11 modern context menu: `IconzinhoMenu.cpp` (C++ DLL, compiled with the clang/MinGW bundled with Windhawk) plus an unsigned sparse MSIX package (`AppxManifest.xml`, `Pack.cs`) that gives it the package identity the modern menu requires.
- `dist/` - build output, gitignored. Executables ship as GitHub Release assets, never committed.
- Installs to `%LOCALAPPDATA%\Programs\ICONzinho` without admin. Only the modern-menu package needs admin. The menu package has its own version number, separate from the app, so updating the app does not ask for admin unless the menu changed.

## Build and test

- `src\build.ps1` builds `ICONzinho.exe`, `iconz.exe` and `ICONzinho-Setup.exe` into `dist`.
- `src\build.ps1 -Test` builds an isolated test version that installs under another name and does not touch the real install. Test there first.
- Silent uninstall: `ICONzinho-Setup.exe /S /uninstall`.
- The installer detects an existing install and offers Uninstall, Reinstall (also used to switch language) or Update.

## Behavior that must not break

- Non-square images are centered and scaled down, never stretched. SVG is rendered by a hidden Edge (or Chrome), about 2 s. Animated GIF/WebP use the first frame. JPG honors EXIF rotation.
- Size-named files merge into one `.ico`: `512.png`, `256.png` ... `16.png` selected together, or `logo-32.png`, `logo-16.png`. The number must be the real pixel size. A `logo.svg` next to them fills the missing sizes. Different base names make one `.ico` each.
- ICNS: uses the sizes stored inside and crops the transparent margin that macOS 11+ icons have (artwork fills about 80%). `--keep-margin` keeps it.
- Icon libraries (`.dll`):
  - icon order follows natural name sort (2 before 10);
  - never overwrite: a second library becomes `name (2).dll`;
  - **adding appends at the end and never reorders existing icons.** Shortcuts store only the `.dll` path and a 0-based index (`my.dll,3` is the 4th icon), so moving icons breaks every shortcut that points to the library;
  - a duplicate image is skipped even under another name;
  - only `.dll` files created by ICONzinho are modified.
- Replace: the user picks the library, types the 0-based index (the window reminds them it starts at 0) and sees the current and new icon side by side.
- Extract (`IconExtractor.cs`): loads the PE with `LoadLibraryEx` as data file + image resource (never runs it), walks `RT_GROUP_ICON` with `EnumResourceNames` and rebuilds each group as an `.ico` byte by byte (`IconLibrary.FromGroup`, shared with library reading). Output index = the index shown in "Change Icon" and stored in shortcuts (named groups first, then IDs ascending, the order Windows enumerates). One icon gives `name.ico`; several go to a `name - icons` subfolder as `name N.ico`. Works on 32- and 64-bit files and on `.ocx/.cpl/.scr/.mun`. The GUI falls back to the Desktop when the source folder is not writable (System32, Program Files); the CLI does not, it errors and the user passes `-o`.
- Modern menu: on `.ico` and `.icns` files the items live in their own "ICONzinho" submenu. Without it Windows grouped them under a blank-page icon.
- Reading/writing `.lnk` shortcuts: use the `IShellLink` API, not WScript. WScript silently returns an empty icon for names containing the fullwidth colon `：`.

## `iconz` CLI

| Command | Does |
|---|---|
| `iconz create` | Images to `.ico` |
| `iconz library` | `.ico` files to a `.dll` library |
| `iconz add` | Appends `.ico` files to the end of a library |
| `iconz list` | Shows each icon's index and sizes, in any `.exe`/`.dll` |
| `iconz replace lib.dll 114 new.ico` | Replaces the icon at index 114 |
| `iconz extract file.exe` | Icons of programs/libraries to `.ico` (`--index N` for one) |

Options: `-r` recurse, `-n` dry run, `--skip` skip existing, `--overwrite`, `-o` output, `--keep-margin` (ICNS), `--index` (extract).

Menu verbs: classic `ICONzinhoExtract` on `SystemFileAssociations\.exe/.dll/.ocx/.cpl/.scr/.mun` (`--queue-extract`); modern menu CLSID `...a75c` (test `...a75d`) with `--stdin-extract`. Adding it bumped `MenuVersion` to 1.7.0, so this update asks for admin once if the modern menu is installed.

## Release flow

1. Build and test the isolated `-Test` version.
2. The owner tests the real build and says it can be published. **Never push, tag, release or comment before that.**
3. Push the code, then `gh release create vX.Y.Z .\dist\ICONzinho-Setup.exe --title "ICONzinho X.Y.Z" --notes-file notes.md`. Release notes: English first, then Portuguese.
4. Check that the SHA-256 of the published installer equals the one in `dist`.

## Working rules

- Commit with the GitHub noreply e-mail, never a personal e-mail.
- Public text (README, release notes): English first, then Portuguese.
- Work only in this clone. Copies of this folder elsewhere (cloud mirror, other PC) are one-way sync targets: never edit them, changes travel through git.
- Git Bash can turn arguments that start with `/` into paths (`/ai-review` became `C:/Program Files/Git/ai-review`). Use PowerShell or `MSYS_NO_PATHCONV=1`.

## Known limits

- The modern menu was only tested with Windows Developer Mode on.
- Not code-signed: downloads may show a SmartScreen warning.

## History

- 2026-11-24: started as Png2Ico, became ICONzinho. 1.1.0 modern menu + MIT, first public release. 1.2.0 `.dll` libraries, 1.3.0 add to library, 1.3.1 own submenu, 1.4.0 `iconz` command (menu package version split from app version).
- 2026-11-28: 1.5.0 replace in library.
- 2026-11-29: 1.6.0 macOS `.icns` with margin crop.
- 2026-12-17: 1.7.0 extract icons from `.exe`/`.dll` (menu, drag and drop, `iconz extract`), `iconz list` works on any PE.
- Shown in the PowerToys "Multi-Size Icon creator" suggestion (microsoft/PowerToys#24698) instead of opening a duplicate issue.
## Session handoff (_ANDAMENTO.md) and AGENTS.md updates

- Before ending a coding session (Carmack or any coding agent), update _ANDAMENTO.md in the repo root so **Carmack** (technical tracking) and **Maíra** (macro Notion summary) stay in sync.
- Rewrite this fixed header at the top of _ANDAMENTO.md every session:
  - STATUS | ÚLTIMA SESSÃO (date + agent) | FEITO | TESTADO (how) | TRAVADO | PRÓXIMO PASSO | DECISÃO PRO FRANK
- Below the header, keep a 1-line history per session (newest on top).
- Update this AGENTS.md when the owner asks or after major structural changes (architecture, folder layout, stack, or build/release rules).
- Keep _ANDAMENTO.md untracked via .gitignore so local progress notes never leak to public GitHub repos or PRs.
