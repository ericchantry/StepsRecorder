# Changelog

All notable changes to OpenSteps. Versions follow [semantic versioning](https://semver.org/); each release's zip is on the [Releases](https://github.com/ericchantry/StepsRecorder/releases) page.

## [1.10.1] - 2026-12-07

### Fixed
- **A guide keeps the date it was created.** **Saved guides** now shows each guide's created date and lists the newest first by that date. Point at the date to see when it was last changed.
- **Opening a guide no longer re-dates it.** A guide's last-changed date only moves when something in it changes, and its saved file isn't rewritten when nothing has.
- **A new guide is dated when you first record it**, not when OpenSteps was opened, and so is its default title ("OpenSteps Guide 2026-12-07 14.30").
- **Opening OpenSteps without recording no longer leaves an empty folder** in `%LOCALAPPDATA%\OpenSteps\Sessions`.

## [1.10.0] - 2026-12-07

### Added
- **Start with Windows.** Turn on **Start OpenSteps when you sign in to Windows** in Settings, and the recorder bar is ready when you sign in, without taking the keyboard from whatever you open first.
  - It's a value in your own Windows account (`HKCU\Software\Microsoft\Windows\CurrentVersion\Run`), so no administrator rights are needed.
  - Uninstalling OpenSteps removes it.

## [1.9.0] - 2026-12-07

### Added
- **A settings window.** The cog (⚙) on the recorder bar now opens **Settings**, with every option in one place and a line on what each does:
  - **Appearance**: theme (Match Windows, Light or Dark) and text size.
  - **Recording**: video, keyboard, highlight cursor, voice notes and wait steps.
  - **Updates**: look for new versions once a day, with **Check now** and the version you have.

  Changes apply straight away and are saved. Options IT has turned off are greyed out and say why. The recorder bar keeps its quick switches.

### Removed
- The small settings panel that opened from the cog. Its text size and wait step choices are in the settings window.

## [1.8.0] - 2026-12-07

### Added
- **Crop to click.** One click crops a step's screenshot to the window that was clicked. In a window bigger than about 1280 by 800 (more at higher display scaling), it crops to that much of the window around the click. A screenshot of two or three monitors becomes the part that matters.
  - Use the new crop button on a step, **Crop to click** in the bar that appears when steps are ticked (for many steps at once), or **Crop to click** in the step editor.
  - Your boxes, arrows and blur are kept, and the whole screenshot is still there; **Remove crop** in the step editor brings it back.

### Changed
- **Undo covers crops too.** Crop to click and crops made in the step editor can be undone with Ctrl+Z in the guide editor. Replacing a step's screenshot (import or paste) starts a fresh undo history.

## [1.7.0] - 2026-12-07

### Added
- **Find and replace across steps.** Press Ctrl+F (or Ctrl+H, or the magnifier at the top of the guide editor) to search every step's title and description.
  - Steps that contain the text are outlined, and the count shows how many matches there are.
  - Enter, F3 and the arrows go to the next match and select it in its step, ready to read or type over. Shift goes back.
  - **Replace** changes the match shown and moves on, and Enter keeps replacing. **Replace all** changes every match at once.
  - **Match case** is optional, and Esc closes the bar.
  - Replacing can be undone with Ctrl+Z.

## [1.6.0] - 2026-12-07

### Added
- **Undo in the guide editor.** Ctrl+Z and Ctrl+Y (or Ctrl+Shift+Z), or the new undo and redo buttons at the top, take back and redo:
  - deleting, merging, moving, duplicating and adding steps;
  - changes to the guide title and to step titles and descriptions, including those made in the step editor;
  - removing a page address.

  In a title or description box, Ctrl+Z first undoes your typing there, as usual. The buttons' tooltips say what will be undone. Screenshots and their edits aren't part of it (the step editor has its own undo and **Reset to original**), and recording more steps or opening another guide starts a fresh history. The last 100 changes are kept.

## [1.5.0] - 2026-12-07

### Added
- **Page address on web steps.** Steps in Edge, Chrome, Firefox and other Chromium browsers note the address of the page they happened on. For a click it's read as the button goes down, so a link that opens another page still gets the page it was clicked on.
  - The guide editor shows it under the step. Click it to open the page, or remove it with the ×.
  - Exports show it under the step's heading as a link.
  - Parts of the address that are usually secret, such as sign-in codes, tokens, passwords and signatures, are left out.

## [1.4.0] - 2026-12-07

### Added
- **Scroll steps.** Scrolling with the mouse wheel or touchpad becomes a step, such as *Scroll down in Excel*, with a screenshot of where the page stopped. Scrolling in one window without doing anything else in between makes one step.
- **Wait steps.** When nothing happens for 10 seconds or more while recording, such as while something installs or loads, a *Wait about 20 seconds* step goes before the next step. Paused time doesn't count. Choose 5, 10 or 30 seconds, or turn wait steps off, under **Wait steps** in settings (⚙).

## [1.3.0] - 2026-12-07

### Added
- **Voice notes.** Turn on **Voice notes** on the recorder bar and talk through what you are doing while you record. What you say becomes the description of the step you were about to take, ready to edit in the guide editor.
  - Windows' own speech recognizer turns speech into text on the PC. Nothing is sent anywhere and no audio is kept.
  - The microphone is only used while recording, and not while paused.
  - IT can turn it off with the new `DisableVoiceNotes` policy.

## [1.2.0] - 2026-12-07

### Added
- **Export a guide as one HTML file.** The screenshots and the video are inside the file, so it opens in any browser with a double-click and there is nothing else to keep beside it. The video player, the clickable keyboard and mouse timeline and the "Watch at" links work as before.
  - It is the default in **Export options**. Markdown and HTML in a folder, and the .zip, are still there.
  - Export options shows how big the file will be, and warns when it is too big for most email (over 20 MB), so it can be shared from OneDrive, SharePoint or Teams instead.
  - The video is part of the page itself, with no script needed to show it.
  - **Open folder** on the export window shows the file selected, and **Copy path** copies the file's path.

### Fixed
- At larger text sizes the **Export complete** window cut off its Warnings box.

## [1.1.0] - 2026-12-07

### Changed
- **OpenSteps has its own accent colour.** Buttons, ticks, focus and the chosen item use the blue of the OpenSteps icon in the light and dark themes, the same on every PC, instead of the Windows accent colour. Exported HTML guides use it for the steps in the input timeline.
- **Guide editor**
  - The guide title, step titles and descriptions read as text until you point at or click them. An empty description says *Add a description*.
  - A step's buttons appear when you point at the step or reach it with the keyboard.
  - The step number appears once, beside the step.
- **Recorder bar:** the Record button is red, the handle for moving the bar looks like a gripper instead of a menu button, and the empty space after **Saved guides** is gone.
- **Saved guides:** cards keep the same size however many guides there are. Rename, tags and delete appear when you point at a card or choose it with the keyboard.
- Section labels are in sentence case instead of capitals.
- In **Recording review**, the times in the input timeline no longer crowd the text at larger text sizes.
- In the step editor, tools that are not chosen look like the other buttons.

### Fixed
- Text in text boxes started twice as far in as intended, so typed search text in **Saved guides** didn't line up with the *Search by title or tag* hint. Single-line fields are now the usual Windows 11 height.
- Tall text boxes, such as the step editor's description, drew the darker bottom-line colour down most of each side.
- The text size panel on the recorder bar can be used from the keyboard: opening it moves to the current size, and Esc closes it.
- The buttons on guide and step thumbnails (rename, tags, delete, view screenshot) disappeared against white screenshots in the light theme.
- **Recording review** left an empty line under each step in the input timeline.
- The **Edited** badge on a step was hard to read in the dark theme.
- Saved guides cards showed a double space in "10 steps".

## [1.0.0] - 2026-12-04

### Changed
- **OpenSteps looks like a Windows 11 app.**
  - Windows use the Mica background, tinted by your desktop, on Windows 11 22H2 and later. Earlier versions of Windows get a solid background.
  - Buttons, ticks, the chosen option and progress use your Windows accent colour, and change when you change it. Text on accent-coloured buttons is black or white, whichever is easier to read.
  - Greys, borders and shadows match Windows 11 in the light and dark themes. Corners are 4 px on controls and 8 px on cards, menus and pop-ups.
  - Buttons, text boxes (an accent underline shows which one you are typing in), check boxes, option buttons, drop-down lists, menus, tooltips, sliders, progress bars and scroll bars (thin until you point at them) are drawn the Windows 11 way.
  - Icons use Segoe Fluent Icons where Windows has them. Headings use Segoe UI Variable.
  - The focus outline appears only when you move around with the keyboard, not when you click.
  - The high-contrast themes keep the solid Windows system colours.
- **Saved guides:** press Enter to open the chosen guide. The chosen guide's card is outlined in the accent colour.

### Fixed
- Screen readers announced the recorder bar's icon buttons as a symbol instead of their name.
- Buttons with an icon and text (**Video & timeline**, **Export guide**, **Open folder**, **Pause**, **Stop**, **Cancel**) are announced by the text they show. **Pause** is announced as **Resume** while paused.
- The descriptions in **Export options** were cut off at larger text sizes instead of wrapping.

## [0.8.0] - 2026-12-04

### Added
- **Scale the recorder bar.** Drag the grip in the bar's bottom-right corner to make the whole bar bigger or smaller (75% to 200%). The size is remembered.
- **Text size.** A settings cog on the recorder bar opens a panel to choose the text size for every OpenSteps window: Small, Normal, Large, Larger or Largest (90% to 150%). It changes at once and is remembered.

### Changed
- **The Capture list is now a menu:** All monitors, each monitor, **Region…** and **Window**. Pointing at or clicking **Window** slides out a list with *Active window*, every open window and *Pick a window by clicking it…*. A tick marks the current choice. Choosing **Region…** draws a region; press Enter to keep the last one.
- Menus, including the Cut / Copy / Paste menu in text boxes, follow the light, dark and high-contrast themes.

## [0.7.1] - 2026-12-04

### Fixed
- In the dark theme, the selected value in the **Capture** list (and the other drop-down lists) was black.
- Tooltips, the position slider in the recording review and the update progress bar now follow the light, dark and high-contrast themes instead of always using the light Windows look.

## [0.7.0] - 2026-12-04

### Changed
- **Click steps are named after what you clicked, not the app.** "Click in Justice Portfolio" becomes `Click "Offenses"`, `Click "Save"`, `Click "Open case file"`.
  - When the app says what its controls are called (UI Automation), the name of the button, link, menu item, list or tree item, column header, or labelled text or picture is used. A click on the text of a link or button now names the link or button.
  - When the app does not say, or refuses to (Odyssey Navigator does), the label under the pointer is read off the screen with the text recognition built into Windows. The strip around the pointer is copied the moment the button goes down, before the app reacts, so a button that closes its window is still named correctly. Nothing is sent anywhere; only the label itself is kept, in the step.
  - A click on empty space still says "Click in" the app. Step titles can be edited as before.
- Exported guides (Markdown and HTML) now open with the **Recording** section — the video and the input timeline — followed by the environment details and then the screenshots and steps.

### Fixed
- The **All / Steps / Keyboard / Mouse** filter labels on the input timeline were black in the dark theme.

## [0.6.0] - 2026-11-12

### Added
- **OpenSteps updates itself.** No more uninstalling and reinstalling to move to a new version.
  - Once a day it looks at its own [releases page](https://github.com/ericchantry/StepsRecorder/releases) and, when a newer version is published, shows what changed between the version you have and the newest one — every release in between, not just the last one.
  - **Update now** downloads the release, checks it against the SHA-256 published with it, and hands it to the same per-user installer IT uses. OpenSteps saves your work, closes, is replaced and starts again. No administrator rights are needed.
  - **Later** asks again tomorrow; **Skip this version** never mentions that one again but still offers the next.
  - A button next to the theme button checks on demand and turns blue when a version is waiting. **Check for updates daily** on the update window turns the daily look on and off.
- The update check never runs, and no window appears, while a recording is in progress.
- If an update does not finish installing, the next start says so and points at `%LOCALAPPDATA%\OpenSteps\install.log`. Nothing is lost: a failed upgrade leaves the version you had in place.
- `DisableUpdateChecks` policy, so an IT department that deploys OpenSteps centrally can switch off both the daily check and the user's ability to update.

### Notes
- Only releases that ship the `OpenSteps-<version>-win-x64.zip` package are offered, and pre-releases are left out unless `IncludePrereleaseUpdates` is set in `settings.json`.
- A copy run from a build folder rather than an install will not replace its own files; it points at the releases page instead.
- The check reads one public GitHub page. Nothing about you, your machine or your guides is sent.

## [0.5.0] - 2026-11-12

### Changed
- **The keyboard hook is installed only when it is needed.** The **Keyboard** option (renamed from *Typed text*) now decides whether OpenSteps listens to the keyboard at all.
  - The hook exists only while a recording is running with **Keyboard** on.
  - It is removed when you pause, stop, switch **Keyboard** off, or when IT sets the `DisableTypedTextCapture` policy.
  - With **Keyboard** off, shortcuts and key presses are no longer recorded either. Before, only the typed characters were left out.
- The muted text colour is darker in the light theme so small labels are easier to read.

### Added
- **Step editor**
  - **Select** tool: click an edit to select it, drag to move it, drag a corner (or an arrow's end) to resize it, press Delete to remove it. Blur areas can be moved and resized too.
  - **Text** tool: click to add a text label. Double-click a label with Select to change its words.
  - **Colours**: red, orange, yellow, green, blue, purple and black for boxes, arrows, callouts and text. Choosing a colour with an edit selected recolours it.
- **Step list**
  - Tick boxes on each step, with a bar to **delete** the ticked steps or **merge** them into the first one (it keeps its screenshot and title and gains the others' text).
  - **Duplicate** a step. The copy has its own images, so editing one never changes the other.
- **Crash recovery.** While recording, the guide is saved every five seconds. If OpenSteps closes unexpectedly, the next start offers to open what was saved. A crash log is written to `%LOCALAPPDATA%\OpenSteps\logs`.
- **One running copy.** Starting OpenSteps a second time brings the running copy to the front.
- **Themes.** Dark and Windows high-contrast themes, following Windows by default, with a button on the recorder bar to choose Match Windows, Light or Dark. Title bars follow the theme.
- **Accessibility.** Every button and field has a name for screen readers; icon-only buttons take it from their tooltip.
- **Guide library.** Search by title or tag (`#tag` matches tags only), add and edit tags, rename a guide from its card, and click a tag to filter by it.
- **Installer**
  - Upgrades ask OpenSteps to save and close in any state, not only when its main bar is showing.
  - An upgrade is postponed (exit code `2`) while a recording is in progress. `-InterruptRecording` stops and saves the recording first instead.

### Notes
- Splitting one step into two is not included; duplicate the step and edit each copy.

## [0.4.0] - 2026-11-04

### Added
- **Step editor.** The pencil on each step opens one window for the whole step:
  - **Crop** – drag the area to keep. The rest is dimmed rather than deleted; **Remove crop** brings it back.
  - **Numbered callouts** – click to place 1, 2, 3… Removing one renumbers the rest.
  - **Box**, **Arrow**, **Highlight**, **Blur** and **Circle**.
  - **Title and description** beside the screenshot, with a one-click **Suggested** title.
  - Right-click an edit to remove it, Ctrl+Z / Ctrl+Y to undo and redo, Ctrl+S to save, and **Reset to original** to remove everything. Closing with unsaved changes asks first.
- An **Edited** badge on steps whose screenshot has edits.
- Lines and callouts are sized for the screenshot, so they stay visible on 4K captures.

### Changed
- **The original capture is never changed.** Edits are stored with the step and drawn onto a copy, so a step can be reopened and any edit changed or removed later. Before this, boxes and arrows weren't kept, reopening the editor drew on the already-edited image, and cropping replaced the original screenshot.
- **Shorter, plainer step titles:**
  - `Click "Save"` instead of `Click the 'Save' button`.
  - `Type "invoice 1042" in "Search"` instead of `Type 'invoice 1042' into the 'Search' field`.
  - `Click in Excel` instead of the full window title.
  - `Click on the screen` instead of screen coordinates.
- Titles use the verb that fits the control: `Open the "Home" tab`, `Select "Documents"`, `Choose "Save As"`, `Open the "Country" list`, `Click the "Remember me" checkbox`.
- Common shortcuts say what they do: `Press Ctrl+S to save`, `Press Alt+Tab to switch windows`, `Press Win+Shift+S to take a screenshot`.
- Labels lose keyboard-shortcut hints such as "(Ctrl+S)" and trailing "…", and labels over 40 characters are shortened at a word.
- The separate crop window has been folded into the step editor.

### Notes
- Steps edited with an earlier version keep their edited image until the screenshot is changed in the new editor, which then starts again from the original capture. The editor shows a notice for these steps.

## [0.3.0] - 2026-11-04

### Added
- **Screen region capture.** **Select a region…** in the Capture list lets you drag a rectangle over the screen.
  - Screenshots and video show only that area.
  - Clicks outside it, and typing in windows that don't overlap it, are ignored.
  - A dashed outline, which doesn't appear in the recording, marks the region while you record.
- **Click markers that say what happened.** Screenshots mark each click with a coloured ring and label: red Click, blue Right-click, purple Double-click. The video shows matching animated rings, tagged L, R, 2× or M.
- **Cursor highlight.** A yellow halo follows the pointer in the video. Turn it off with **Highlight cursor** on the recorder bar.
- **Password and sensitive fields are covered as they are captured.** Password fields, and fields named like PIN, CVV, card number, SSN or security code, are blacked out in screenshots and in every video frame before anything is saved. OpenSteps reads where these fields are, never what is in them.

## [0.2.1] - 2026-10-30

### Added
- **On-screen Pause / Stop / Cancel bar** while recording. It never takes focus and never appears in screenshots or the video. Cancel discards everything since you pressed Record.
- **Record a single monitor.** Monitors are named by position (Left / Middle / Right monitor), and activity on the others is left out of the screenshots, video and timeline.
- **Record a single window.** Pick an open window from the list or by clicking it. Screenshots and video show only that window, following it as it moves.

### Fixed
- **Active window** mode no longer records every monitor in the video. It now follows the monitor the active window is on.

## [0.2.0] - 2026-10-30

### Added
- **Session video.** A native MP4 synced to the steps, with the cursor and a highlight on every click. Paused time is cut out.
- **Keystroke and mouse timeline.** Keys, shortcuts, typed text, clicks, scrolls and drags, each with a timestamp and the window it went to.
- **Video & timeline review.** Click a row to jump to that moment in the video.
- **Typed text in steps**, with password and secret-looking fields always masked and never stored.
- **Bug-report details:** Windows version and build, displays and scaling, language, keyboard layout and time zone.
- **Richer exports.** HTML embeds the video with a clickable timeline, Markdown gets the input log, and there is an optional single .zip.
- **IT deployment without admin rights:**
  - A per-user install script for Intune, Configuration Manager or a logon script.
  - Policies to turn typed-text capture or video off.
  - See [docs/deployment.md](docs/deployment.md).

[0.5.0]: https://github.com/ericchantry/StepsRecorder/compare/382feb1...main
[0.4.0]: https://github.com/ericchantry/StepsRecorder/commit/382feb1
[0.3.0]: https://github.com/ericchantry/StepsRecorder/compare/729dc32...7bfb116
[0.2.1]: https://github.com/ericchantry/StepsRecorder/compare/729dc32...7634a85
[0.2.0]: https://github.com/ericchantry/StepsRecorder/commit/729dc32
