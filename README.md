# OpenSteps

> [!WARNING]
> OpenSteps is an early Windows beta. It is usable for day-to-day recording, but review every screenshot and video before you share a guide.

<p align="center"><strong>A local Windows recorder that turns what you do into step-by-step guides and exact repro steps — with screenshots, a full video and a keystroke timeline.</strong></p>

OpenSteps is a modern replacement for Windows Steps Recorder. Press Record, do the task, press Stop, and you get an editable guide: one step per click or key press, each with a screenshot, plus a video of the whole session and a timestamped log of every click, key, shortcut and the text you typed. Export it as one HTML file with the screenshots and video inside, or as Markdown or HTML in a folder you can zip up and attach to a ticket.

Everything stays on your computer. No account, no cloud, no telemetry, and no administrator rights needed to install or run it.

<p align="center">
  <img src="img/initial.png" alt="The OpenSteps recorder bar" width="720" />
  <br />
  <em>The recorder bar</em>
</p>

<p align="center">
  <img src="img/guide.png" alt="The OpenSteps guide editor" width="720" />
  <br />
  <em>Editing a captured guide</em>
</p>

## Who it's for

- **Process documentation** – SOPs, onboarding notes, training material and IT how-tos.
- **Bug reports and QA** – exact steps to reproduce an issue, with the video and every keystroke to prove it.
- **Support** – customer and internal walkthroughs.

## What's new in 1.10.1

- **Guides keep the date they were created.** Saved guides shows and sorts by each guide's created date, and opening a guide no longer makes it look recently edited.

## What's new in 1.10

- **Start with Windows.** Turn on **Start OpenSteps when you sign in to Windows** in Settings, and the recorder bar is ready when you sign in. It's a per-user setting, so no administrator rights are needed.

## What's new in 1.9

- **A settings window.** The cog (⚙) on the recorder bar opens Settings, with the theme, text size, recording options, wait steps and update checks in one place, each with a line on what it does.

## What's new in 1.8

- **Crop to click.** One click crops a step's screenshot to the window that was clicked, or to the area around the click in a big window. Do it for one step, every ticked step, or in the step editor, and undo it with Ctrl+Z.

## What's new in 1.7

- **Find and replace across steps.** Ctrl+F finds text in every step's title and description, outlines the steps that have it and selects each match in turn. Replace one at a time or all at once, and undo it with Ctrl+Z.

## What's new in 1.6

- **Undo in the guide editor.** Ctrl+Z and Ctrl+Y, or the arrows at the top of the editor, undo and redo deleting, merging, moving, duplicating and adding steps, and changes to titles and descriptions.

## What's new in 1.5

- **Page address on web steps.** Steps in Edge, Chrome, Firefox and other Chromium browsers note the page they happened on. The editor shows it under the step as a link, exports include it, and parts that are usually secret, such as sign-in codes and tokens, are left out.

## What's new in 1.4

- **Scroll and wait steps.** Scrolling becomes a *Scroll down in …* step with a screenshot of where the page stopped. When nothing happens for 10 seconds or more, a *Wait about 20 seconds* step goes before the next step. Change the length or turn it off under **Wait steps** in settings (⚙).

## What's new in 1.3

- **Voice notes.** Turn on **Voice notes** and talk while you record: what you say becomes the description of the step you were about to take. Windows turns it into text on your PC, and no audio is kept.

## What's new in 1.2

- **Export a guide as one file.** The new default export is a single .html with the screenshots and video inside, so the person you send it to just double-clicks it. Export options shows how big it will be and warns when it's too big to email.

## What's new in 1.1

- **OpenSteps blue.** Buttons, ticks and focus use the blue of the OpenSteps icon, the same on every PC, instead of the Windows accent colour.
- **A quieter guide editor.** Titles and descriptions read as text until you click them, and each step's buttons appear when you point at it.
- **Tidier recorder bar and Saved guides:** a red Record button, no empty gap on the bar, and guide cards that keep their size.
- Text boxes line up their text properly, and the text size panel works from the keyboard.

## What's new in 1.0

- **A Windows 11 look.** OpenSteps uses your Windows accent colour, the Mica background on Windows 11 22H2 and later, and Windows 11 buttons, menus, check boxes, lists and scroll bars, in the light, dark and high-contrast themes.
- **Saved guides:** press Enter to open the chosen guide.
- Screen readers announce every button on the recorder bar by its name.
- The descriptions in **Export options** wrap at larger text sizes instead of being cut off.

## What's new in 0.8

- **A tidier Capture menu.** All monitors, each monitor, **Region…** and **Window**. Point at (or click) **Window** and a list of your open windows slides out, with *Active window* and *Pick a window by clicking it…*.
- **Make the recorder bar bigger or smaller.** Drag the grip in its bottom-right corner; the size is remembered.
- **Text size.** The new settings cog (⚙) on the recorder bar sets the text size in every OpenSteps window, from Small (90%) to Largest (150%).
- Menus, including the Cut / Copy / Paste menu in text boxes, follow the light, dark and high-contrast themes.

## What's new in 0.7

Full release history: [CHANGELOG.md](CHANGELOG.md).

- **Steps are named after what you clicked.** Instead of "Click in Justice Portfolio" you get `Click "Offenses"` or `Click "Save"`: the name of the button, link, menu item or row under the pointer.
- **It works in apps that hide their controls.** When an app won't say what a control is called, OpenSteps reads the label under the pointer with the text recognition built into Windows, on your PC, from the moment you pressed the button.
- **Guides open with the recording.** Exported guides start with the video and input timeline, then the environment, then the screenshots and steps.
- The input-timeline filter labels are readable in the dark theme.

## What's new in 0.6

Full release history: [CHANGELOG.md](CHANGELOG.md).

- **OpenSteps keeps itself up to date.** Once a day it checks its releases page. When a newer version is out it shows **what changed between your version and that one** and offers to install it: click **Update now** and OpenSteps downloads the release, verifies it, saves your work, closes, replaces itself and starts again. No administrator rights, no uninstall first.
- **You stay in charge.** **Later** asks again tomorrow, **Skip this version** drops that one for good, and **Check for updates daily** turns the whole thing off. The button next to the theme button checks whenever you want and turns blue when a version is waiting.
- **It never interrupts a recording**, and an IT department can switch updates off centrally with the `DisableUpdateChecks` policy.

## What's new in 0.5

Full release history: [CHANGELOG.md](CHANGELOG.md).

- **The keyboard is only listened to when you ask for it.** The **Keyboard** option (formerly *Typed text*) now controls the keyboard hook itself. With it off, paused, or blocked by IT, no keystroke reaches OpenSteps.
- **A fuller step editor.** A **Select** tool moves and resizes any edit, **Text** adds labels, and seven colours can be used for new edits or to recolour a selected one.
- **Work on several steps at once.** Tick steps to delete them together or merge them into one, and duplicate a step with one click.
- **Recordings survive a crash.** The guide is saved every few seconds while you record. If OpenSteps closes unexpectedly, the next start offers the guide back.
- **Dark and high-contrast themes.** OpenSteps follows the Windows app mode and contrast theme; the button next to Close switches between Match Windows, Light and Dark.
- **A searchable library.** Search saved guides by title or tag, add tags, and rename guides without opening them.
- **Screen-reader names** on every button and field, **one running copy** at a time, and **safer upgrades** that never interrupt a recording.

## What's new in 0.4

- **A step editor.** Click the pencil on any step to crop its screenshot, add numbered callouts, boxes, arrows, highlights and blur, and edit its title and description, all in one window. Callouts number themselves and close up when one is removed. Right-click an edit to remove it; undo and redo work throughout.
- **Your original capture is never changed.** Edits are saved as a list and drawn onto a copy, so you can open a step again later and move on from where you left off, remove a single arrow, change the crop, or choose **Reset to original**.
- **Shorter, plainer step titles.** `Click "Save"` instead of `Click the 'Save' button`, `Type "invoice 1042" in "Search"`, `Open the "Home" tab`, `Select "Documents"`, `Press Ctrl+S to save`, and `Click in Excel` instead of the whole window title. Labels lose shortcut hints and trailing "…", and long ones are shortened. The step editor offers the suggested title if you've changed it and want it back.

## What's new in 0.3

- **Record a screen region.** Choose **Region…** in the Capture menu and drag a rectangle over the part of the screen you want. Screenshots and video show only that area; a dashed outline (which doesn't appear in the recording) marks it while you record.
- **Click markers that say what happened.** Every screenshot marks the click point with a ring and a label: red **Click**, blue **Right-click**, purple **Double-click**, green **Middle-click**. The video shows the same colours as an animated ring.
- **Cursor highlight.** A soft yellow halo follows the mouse pointer in the video so viewers can see where it is. Turn it off with **Highlight cursor** on the recorder bar.
- **Password and sensitive fields are covered at capture time.** Password fields, and fields named like PIN, CVV, card number, SSN or security code, are blacked out in screenshots and in every video frame before anything is saved. The original pixels are never written to disk.

## What's new in 0.2

- **Session video.** An MP4 of all your monitors, a single monitor, or whichever monitor you're working on, with the cursor and a highlight on every click. Paused time is cut out.
- **Record a single monitor.** Pick one monitor to record; activity on your other monitors is left out of the screenshots, video and timeline.
- **Record a single window.** Choose an open window (say, an Excel workbook) and the screenshots and video show only that window, wherever it is moved.
- **Keystroke and mouse timeline.** Every key and shortcut (Ctrl+F, Alt+Tab, F5, Win+R…), the text you typed, clicks, scrolls, drags and middle clicks — each with a timestamp and the window it went to.
- **Video & timeline review.** Watch the video next to the timeline. Click any row to jump to that moment; the current row highlights as it plays. Every step has a button that opens the video at that step.
- **Typed text in steps.** Steps now read like `Type 'invoice 1042' into the 'Search' field`. Backspace corrections are applied.
- **Password masking.** Password fields, and fields that look like secrets (PIN, CVV, card number, security code…), are always masked and never stored.
- **On-screen Pause / Stop / Cancel bar** while recording. It never takes focus from the app you're recording and never appears in screenshots or the video. Cancel throws away everything since you pressed Record.
- **Bug-report details.** Windows version and build, displays and scaling, language, keyboard layout and time zone — never user or computer names.
- **Richer exports.** HTML embeds the video with a clickable timeline and "Watch at 0:12" links on each step. Markdown gets the input log. Optional single .zip for tickets.
- **IT deployment without admin rights.** A per-user install script for Intune, Configuration Manager or a logon script, plus policies to turn typed-text capture or video off. See [docs/deployment.md](docs/deployment.md).
- Shortcuts are no longer limited to a handful of keys, and the recorder bar now shows the screenshot mode by name.

## Install

Download `OpenSteps-<version>-win-x64.zip` from [Releases](https://github.com/ericchantry/StepsRecorder/releases), extract it, and double-click **`install.cmd`**.

- Installs for the current user only, to `%LOCALAPPDATA%\Programs\OpenSteps`. **No administrator rights needed.**
- Adds a Start Menu shortcut and an entry in **Settings > Apps** (uninstall from there or with `uninstall.cmd`).
- Self-contained: no .NET runtime to install. You can also run `OpenSteps.App.exe` straight from the extracted folder.
- Requires Windows 10 version 1809 or later, x64.

**For IT departments:** `install.cmd -Quiet` installs silently from the package, a file share or GitHub, and is safe to run at every logon. Typed-text capture and video can be disabled by policy. The [deployment guide](docs/deployment.md) covers Intune, Configuration Manager, Group Policy, policies, and what to plan for (code signing, AppLocker, execution policy).

OpenSteps is not code-signed yet. SmartScreen may warn on first launch, and security software may flag the keyboard hook.

## Using it

1. **Choose what to capture** on the recorder bar:
   - **Capture** – what the screenshots and video cover. Click it to open the menu:
     - *All monitors* – everything.
     - *Left / Middle / Right monitor* (or *Monitor 1, 2…* when they aren't side by side) – just that monitor. Clicks and typing on your other monitors are ignored, so nothing from them ends up in the guide or the timeline.
     - *Region…* – a rectangle you draw: drag over the area (Esc cancels, Enter keeps the current one), and screenshots and the video show only that area. Clicks outside it, and typing in windows that don't overlap it, are ignored. The region is remembered (the menu shows its size, e.g. *Region · 1280×720…*) until you draw a new one.
     - *Window* – point at it, or click it, and a list slides out:
       - *Active window* – screenshots show only the window you're working in, and the video follows whichever monitor that window is on.
       - Each open window, e.g. *Q3 Budget.xlsx - Excel* – screenshots and the video show only that window, following it if you move or resize it (pop-up menus and dialogs show where they overlap it). Clicks and typing in other apps still become steps, but their screenshots show the chosen window.
       - *Pick a window by clicking it…* – click the window you want; it's outlined so you can confirm.
   - **Video** – record a video of the session.
   - **Keyboard** – record what you type, plus keys and shortcuts (password fields are always masked). When it is off, OpenSteps does not listen to the keyboard at all.
   - **Highlight cursor** – show a yellow halo around the pointer in the video. Clicks are always marked, in screenshots and video, with a colour and label for each kind of click.
   - **Voice notes** – talk through what you are doing, and what you say becomes the description of the step you were about to take ("now open the Options menu and pick Advanced"). Windows turns speech into text on your PC. Off by default.

   **Settings** (⚙ on the recorder bar) has all of these in one window, with a description of each, plus the theme, the text size, wait steps, update checks and **Start OpenSteps when you sign in to Windows** (a per-user setting; no admin needed).
2. **Press Record** (●). The recorder bar hides and a small bar appears at the bottom of the screen:
   - **Pause / Resume** – nothing is recorded while paused, and the pause is cut from the video.
   - **Stop** – finish and open the guide editor.
   - **Cancel** – discard this recording (asks first).

   The tray icon has the same controls, plus **Record keyboard** so you can switch it off before typing something private.
3. **Do the task.** Each click, double-click, right-click, Enter/Tab/Escape, function key and shortcut becomes a step with a screenshot. Typing is grouped into one step per field, and scrolling into one *Scroll down in …* step, with a screenshot of where the page stopped. When nothing happens for 10 seconds or more, while something installs or loads, a *Wait about 20 seconds* step goes before the next step. Change that length, or turn wait steps off, under **Wait steps** in settings (⚙). Steps in Edge, Chrome, Firefox and other Chromium browsers also note the address of the page they happened on.
4. **Edit the guide.** Rename it, edit step titles and descriptions, reorder, delete or insert steps, and replace screenshots by capturing, importing or pasting. **Ctrl+Z** and **Ctrl+Y** (or the arrows at the top) undo and redo deleting, merging, moving, duplicating and adding steps, changes to titles and descriptions, and crops. **Crop to click** (the crop button on a step, or for every ticked step at once) shows just the window that was clicked, or the area around the click in a big window, which makes screenshots of a wide desktop readable. **Ctrl+F** (or the magnifier) finds text in every step's title and description, and replaces it in one step or all of them. Click the pencil on a step to open the step editor:
   - **Crop** – drag over the part to keep. The rest is dimmed, not deleted; **Remove crop** brings it back. **Crop to click** crops to the clicked window or the area around the click in one go.
   - **Callout** – click to drop a numbered circle (1, 2, 3…). Removing one renumbers the rest.
   - **Box**, **Arrow**, **Highlight**, **Blur**, **Circle** – drag to draw.
   - Right-click any edit to remove it, Ctrl+Z / Ctrl+Y to undo and redo, **Reset to original** to start again.
   - Edit the title and description beside the screenshot, or click **Suggested** to use OpenSteps' title.

   Edits are kept separately from the original capture, so steps can be re-edited at any time. Click **Video & timeline** to review the recording.
5. **Export** as a single HTML file, or as Markdown and/or HTML in a folder, optionally with the video, the input timeline, system details and a .zip.

## Export

**Single HTML file** (the default) – one `.html` with the screenshots and the video inside it. Double-click it to open it in any browser; there is nothing else to keep beside it. Export options shows how big it will be, and warns when it is too big to email (over 20 MB); share bigger ones from OneDrive, SharePoint or Teams. The video is part of the page itself, with no script needed to show it, so a big file takes a moment to open: in testing, a 10 MB guide opened in under half a second in Edge, and a 200 MB one (a 5-minute video) in about 3 seconds in Chrome.

The other formats make a portable folder that does not link back to your local session:

```text
My Guide/
  guide.md
  guide.html
  images/
    step-001.png
    step-002.png
  videos/
    recording-1.mp4
```

- **HTML** – opens in any browser. Includes the video player beside a clickable timeline that highlights as the video plays, a "Watch at" link on each step, and a system details table.
- **Markdown** – portable and version-controllable. Includes the input timeline as a table and links to the video.
- **.zip** – the whole folder in one file, for attaching to a ticket or email.

Video, the input timeline and system details can each be left out.

## Privacy

OpenSteps only records while you have pressed Record, and shows the recording bar and a tray icon the whole time. Recordings stay on your computer in:

```text
%LOCALAPPDATA%\OpenSteps\Sessions
```

Each session holds a `session.json` (steps, input timeline, system details), its screenshots and its videos. You can reopen, rename, edit, export or delete sessions.

- **Typed text** is on by default so repro steps show exactly what was entered. Characters typed into password fields, or fields named like PIN, CVV, card number or security code, are never stored. Turn **Keyboard** off on the recorder bar or from the tray and OpenSteps stops listening to the keyboard completely: its keyboard hook is removed, so no typed text, keys or shortcuts are recorded. The hook is also removed while a recording is paused. IT can force it off.
- **Password and sensitive fields are covered** in screenshots and in the video as they are captured, so their contents never reach the disk. OpenSteps finds them with Windows UI Automation: password fields, and fields whose name looks like a secret (PIN, CVV, card number, SSN, security code, API key…). It reads where these fields are and what they are called, never what is in them.
- **The video records everything else visible on screen**, including text in ordinary fields. Pause before showing anything private, and review the video before you share an export.
- **Screenshots** can contain private data too. Use crop and redaction, or Active Window mode, and review every step.
- **System details** never include your user name, computer name or network details.
- **Page addresses** of web steps are read from the browser's address bar. Parts that are usually secret, such as sign-in codes, tokens, passwords and signatures, are left out. Remove an address from a step in the guide editor with the × beside it.
- **Voice notes** use the microphone only while you are recording with **Voice notes** on, and not while paused. Windows' own speech recognizer turns what you say into text on your PC: nothing is sent anywhere and no audio is kept, only the words, which you can edit or delete in the guide editor. IT can turn it off.

## Build from source

Requirements: Windows 10 or later and the .NET 8 SDK. No admin needed — `dotnet-install.ps1 -Channel 8.0 -InstallDir $env:LOCALAPPDATA\Microsoft\dotnet` installs it into your profile.

```powershell
dotnet build OpenSteps.sln
dotnet run --project src\OpenSteps.App\OpenSteps.App.csproj
dotnet test OpenSteps.sln
```

The real screen-recording test only runs in an interactive session with `OPENSTEPS_RUN_SCREEN_TESTS=1` set.

Build the release package (self-contained zip with the install scripts, plus its SHA-256):

```powershell
.\build\Publish-OpenSteps.ps1
```

Pushing a version tag (for example `v0.4.0`) runs the GitHub Actions release workflow, which builds, tests and publishes the zip to Releases.

Project layout:

| Folder | What's in it |
|---|---|
| `src/OpenSteps.Core` | Models, timeline, title generation, export, storage |
| `src/OpenSteps.Capture` | Keyboard/mouse hooks, UI Automation, screenshots, video recorder |
| `src/OpenSteps.App` | WPF app: recorder bar, recording bar, editor, review window |
| `tests/OpenSteps.Tests` | xUnit tests |
| `deploy/` | Per-user install and uninstall scripts |
| `build/` | Release packaging script |
| `docs/` | Deployment guide and manual smoke test |

## Known limits

- Without admin rights, Windows does not let OpenSteps see clicks or keys in apps running as administrator.
- The UAC prompt and lock screen can't be captured; the video shows the last visible frame.
- Typed text is rebuilt from key presses. Backspace is applied, but edits made by moving the cursor, accents typed with dead keys, and IME input may not come out exactly; the raw key sequence is kept on the timeline.
- In *All monitors* mode the video puts every monitor in one frame, scaled down to fit 3840×2160 on very wide desktops; pick a single monitor for a sharper video. In *Active window* mode the video switches monitors as you move between them, with black bars when monitors differ in size. Screenshot crop and redaction don't apply to the video.
- Some apps expose little UI Automation information, so their step titles fall back to the window name. Such apps can also hide a password field from OpenSteps, in which case it isn't covered; the characters typed into it are still masked when Windows reports the field as a password field.
- Sensitive-field covering follows a field about five times a second in the video, so a field in a window that is being dragged can briefly show at its edge. Fields are found in the window you're working in (and the chosen window in *Window* mode), not in windows behind it.
- Active-window screenshots fall back to the monitor you clicked on when Windows can't report usable window bounds.
- Full-screen and DRM-protected content may not be captured.
- Windows only.

## Roadmap

- Manual redaction for video.
- More reliable capture around unusual shell surfaces.
- Better generated titles from UI Automation metadata.
- Richer HTML export styling.

## Contributing

See [AGENTS.md](AGENTS.md) for repository guidelines. Keep changes focused, add tests for core behavior, and include manual verification notes for capture or WPF UI changes ([docs/manual-smoke-test.md](docs/manual-smoke-test.md)).

## License

MIT. See [LICENSE](LICENSE).
