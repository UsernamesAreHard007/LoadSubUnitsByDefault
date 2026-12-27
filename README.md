# LoadSubUnitsByDefault (AuroraPatch mod)

**Targets Aurora C# 3.3.1.** An update of **absolutlynofire**'s original *Load All Sub-Units* mod, rebuilt for 3.3.1 with zero Harmony patches and no `Lib` dependency.

Automatically ticks **Load All Sub-Units** by default whenever the **Naval Organisation** window opens. You can still untick it manually—it is only ticked once per window instance, and ticked again the next time a new window is created.

> [!CAUTION]
> **Do not report bugs on a modded save file.** Never submit bug reports to the Aurora developer using a save file created or played with this (or any other) mod installed.

## What problem it solves

In vanilla Aurora, **Load All Sub-Units** starts unticked each time you open the Naval Organisation window, which is easy to forget when reorganising fleets or ground formations. This mod checks the box for you automatically while still letting you turn it off whenever you want.

## Install (pre-built `.zip`)

1. Ensure **AuroraPatch** is already installed in your Aurora folder (providing `AuroraPatch.exe` and `0Harmony.dll`).
2. Download the release `.zip` and extract it into `<Aurora>\Patches\` so that `LoadSubUnitsByDefault.dll` sits inside `<Aurora>\Patches\LoadSubUnitsByDefault\`.
3. If you are updating from an older version, replace the old DLL (`Lib` is no longer required).
4. Launch Aurora via `AuroraPatch.exe` and check `AuroraPatch.log` for `Ticked Load All Sub-Units.` when you open the Naval Organisation window.

## Things worth knowing

- **Aurora 3.3 and AuroraPatch:** Aurora 3.3 includes checks that silently disable features in modded games. When launched through AuroraPatch (even with no mods), the Naval Organisation window can open with an empty fleet tree. This mod does not fix or bypass that—the third-party [NoModCheck](https://github.com/Imperator71/NoModCheck) mod does.
- **No Harmony patches:** This mod applies no Harmony patches at all, so it does not trigger Aurora's patched-method check on its own. Other mods that use Harmony can.
- **No database edits:** Purely a WinForms UI check—does not modify `AuroraDB.db` or any save data.
- **Changes for 3.3.1:**
  - Updated from absolutlynofire's original *Load All Sub-Units* mod.
  - Removed the dependency on `Lib`; the checkbox is now located by its control name (`chkLoadSubUnits`).
  - Removed unused references to Aurora's internal namespaces.
  - Added project file and readme.

## How it works (for the curious)

1. **Idle listener (`Loaded` / `OnIdle`):** Hooks `Application.Idle` instead of patching any Aurora methods with Harmony.
2. **One-time tick per window (`ConditionalWeakTable<Form, object>`):** Scans open visible forms for a `CheckBox` named `chkLoadSubUnits`. If the window has not been handled yet, it marks the form as handled and sets `box.Checked = true`, leaving you free to untick it afterwards.

## Building from source

If you prefer to compile the mod yourself:

1. Ensure the **.NET Framework 4.8 targeting pack** and **.NET SDK** are installed.
2. Open a terminal in the project folder and run:
   ```powershell
   dotnet build -c Release -p:AuroraRoot="C:\Path\To\Aurora"