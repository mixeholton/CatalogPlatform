================================================================================
  YOU MUST EXTRACT THIS ZIP BEFORE OPENING IN VISUAL STUDIO
================================================================================

If you double-clicked the .sln file from inside the zip, Visual Studio cannot
find the project files (this is the "load failed" / "not found" error).

CORRECT STEPS:

  1. RIGHT-CLICK CatalogPlatform.zip in File Explorer
  2. Choose "Extract All..." (Windows) or "Extract Here" (most other tools)
  3. Pick a destination folder (e.g. C:\dev\CatalogPlatform)
  4. ONLY THEN, navigate into the extracted folder and double-click
     CatalogPlatform.sln

After extraction your folder should look like this:

  C:\dev\CatalogPlatform\
    ├── CatalogPlatform.sln       <-- open THIS
    ├── README.md
    ├── architecture.md
    ├── src\
    │   ├── Catalog.Api\
    │   ├── Catalog.Application\
    │   ├── Catalog.Domain\
    │   ├── Catalog.Helpers\
    │   ├── Catalog.Infrastructure\
    │   ├── Catalog.Shared\
    │   └── Catalog.Web\
    └── tests\
        └── Catalog.UnitTests\

If you still see "load failed" after a real extraction, see TROUBLESHOOTING.md.
================================================================================
