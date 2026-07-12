# Troubleshooting

## "load failed" or "(not found)" next to every project

**Cause #1 — opening the .sln from inside a zip.**
Windows Explorer lets you browse a zip and double-click `CatalogPlatform.sln`, but only the .sln gets unpacked to a temp folder. The `src/` and `tests/` folders stay inside the zip, so Visual Studio can't find any of them.

**Fix:** Right-click the zip in File Explorer → **Extract All…** → pick a destination (e.g. `C:\dev\CatalogPlatform`). Then open the .sln from the *extracted* folder.

**Cause #2 — antivirus quarantining files.**
Some corporate AV solutions silently delete or block .csproj files extracted from a download.

**Fix:** Check Windows Security → Protection history for any blocked items. Add the destination folder to your AV exclusion list, then re-extract.

**Cause #3 — the .sln is in a OneDrive / SharePoint synced folder that hasn't fully downloaded.**
Files-on-demand can show .csproj files as cloud-only placeholders. Visual Studio sees them as missing.

**Fix:** Right-click the extracted folder → **Always keep on this device**, wait for the green checkmark on every file, then open the .sln.

---

## Verifying the extraction

Open a PowerShell or terminal in the extracted folder and run:

```powershell
Get-ChildItem -Recurse -Filter *.csproj
```

You should see exactly 8 files:

```
src\Catalog.Api\Catalog.Api.csproj
src\Catalog.Application\Catalog.Application.csproj
src\Catalog.Domain\Catalog.Domain.csproj
src\Catalog.Helpers\Catalog.Helpers.csproj
src\Catalog.Infrastructure\Catalog.Infrastructure.csproj
src\Catalog.Shared\Catalog.Shared.csproj
src\Catalog.Web\Catalog.Web.csproj
tests\Catalog.UnitTests\Catalog.UnitTests.csproj
```

If any are missing, the extraction was incomplete — re-extract.

---

## "NETSDK1141: Unable to resolve the .NET SDK version as specified in global.json"

**Cause:** `global.json` pinned a specific SDK version that isn't installed.

**Fix:** Open `global.json` at the repo root and either:

- Delete the file entirely (uses whatever SDK is installed — fine if you have .NET 8 or newer), or
- Set `rollForward` to `"latestMajor"` so any SDK ≥ 8 will be accepted:
  ```json
  {
    "sdk": {
      "version": "8.0.100",
      "rollForward": "latestMajor"
    }
  }
  ```

The shipped `global.json` already uses `latestMajor`, so this should be fine on .NET 8, 9, or 10.

---

## "Project loads but build fails with 'SDK not found' or similar"

**Cause:** .NET 8 SDK isn't installed.

**Fix:** Install it from <https://dotnet.microsoft.com/download/dotnet/8.0>. Verify with `dotnet --version` in a new terminal — it should print `8.0.x`.

If you have a newer SDK installed (.NET 9+) but not 8, the `global.json` at the repo root pins to 8 with `rollForward: latestFeature`. If you want to use whatever SDK is installed, delete or edit `global.json`.

---

## "NuGet packages cannot be restored"

**Cause:** Visual Studio hasn't restored packages yet, or the network is blocked.

**Fix:** Right-click the solution in Solution Explorer → **Restore NuGet Packages**. Or from a terminal in the repo root: `dotnet restore`.

---

## "After restore, I still get red squigglies in IntelliSense"

**Cause:** Visual Studio's IntelliSense cache is stale.

**Fix:** Close VS, delete the `.vs/` folder in the repo root, and any `bin/` or `obj/` folders. Then reopen the solution.
