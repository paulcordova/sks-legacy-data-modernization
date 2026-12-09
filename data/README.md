# data/

`Orders.db` is **not committed**: it belongs to the public sample application and is third-party material.

## Get it

From the original repository:

```powershell
pwsh ../data/prepare-data.ps1
```

Or copy it from a local clone of the sample:

```powershell
pwsh ../data/prepare-data.ps1 -Source "D:\path\to\SKSWinForms\Upgraded\Orders.db"
```

The file is copied to `data/Orders.db`, which is gitignored. The test project copies it to the output
folder on build.