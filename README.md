# ParamBatch

**Batch-generate Autodesk Inventor parts from a spreadsheet.**

ParamBatch is a small C# command-line tool that drives Autodesk Inventor through its COM API. You give it one parametric template part and a CSV of sizes. It creates one finished model per row, saves each under its part number, and writes a log showing what passed or failed.

It replaces the manual loop of *open template → edit parameters → Save As → repeat* that eats hours when a product family has dozens or hundreds of size variants.

---

## Features

- **One template, many parts.** Every CSV row becomes its own `.ipt` file, named by part number.
- **Spreadsheet-driven.** Engineers can manage sizes in Excel and export to CSV. They don't need to open Inventor.
- **Header-to-parameter mapping.** CSV column headers map directly to Inventor user parameters by name.
- **Unit-aware values.** Values like `1200 mm` or `2 in` go straight to Inventor, so mixed units work.
- **Fault-tolerant batches.** A bad row is logged as `FAIL` with the error message, and the run moves on to the next row instead of crashing.
- **Timestamped run logs.** Every run writes its own CSV log, so there's an audit trail of what was generated.
- **Silent operation.** Inventor dialogs are suppressed during the run, so it can process unattended.
- **Zero-install build.** Compiles with the C# compiler that ships with Windows (.NET Framework 4.x). Visual Studio and NuGet aren't required, which helps on locked-down corporate machines.

---

## Requirements

- Windows (64-bit)
- Autodesk Inventor (licensed and installed on the same machine)
- .NET Framework 4.x (included with Windows)
- `Autodesk.Inventor.Interop.dll` from your Inventor install

---

## Build

1. Copy the Inventor interop DLL into the project folder. Replace `20XX` with your Inventor version:

   ```powershell
   copy "C:\Program Files\Autodesk\Inventor 20XX\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll" .
   ```

2. Compile with the built-in C# compiler:

   ```powershell
   & "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /platform:x64 /out:ParamBatch.exe /reference:Autodesk.Inventor.Interop.dll ParamBatch.cs
   ```

Keep `Autodesk.Inventor.Interop.dll` in the same folder as `ParamBatch.exe`.

---

## Usage

```powershell
.\ParamBatch.exe "<template.ipt>" "<data.csv>" "<outputFolder>"
```

Example:

```powershell
.\ParamBatch.exe ".\templates\Bracket.ipt" ".\data\brackets.csv" ".\output"
```

The output folder is created automatically if it doesn't exist.

---

## Preparing the template

1. Create a part in Inventor.
2. Add **user parameters** (Manage → Parameters → Add Numeric), for example `Length`, `Width`, `Thickness`.
3. Drive your sketch dimensions and features with those parameter names instead of fixed numbers.
4. Change a parameter by hand to confirm the model updates, then save.

---

## CSV format

```csv
PartNumber,Length,Width,Thickness,HoleCount
BR-1001,1200 mm,300 mm,6 mm,4
BR-1002,900 mm,250 mm,6 mm,2
```

| Rule | Detail |
|---|---|
| First column | Output file name (part number) |
| Other headers | Must match template parameter names exactly (**case-sensitive**) |
| Values | Include units (`1200 mm`, `2 in`); unitless counts can be plain numbers |
| Commas | Keep commas out of values (simple CSV parser) |

---

## Output

Everything goes to the output folder:

- **Models:** `BR-1001.ipt`, `BR-1002.ipt`, …
- **Log:** `ParamBatch_log_YYYYMMDD_HHMMSS.csv`

Example log:

```csv
PartNumber,Result,Message
BR-1001,OK,C:\output\BR-1001.ipt
BR-1002,FAIL,Parameter 'Widht' not found in template
```

Progress also prints to the console as each row finishes, and the last line shows where the log was saved.

---

## Error handling

| Situation | Behavior |
|---|---|
| Missing arguments | Prints usage and exits |
| Template or CSV not found | Prints the bad path and exits before touching Inventor |
| CSV has no data rows | Exits with a message |
| Bad parameter name or value in a row | Row logged as `FAIL`; batch continues |

---

## Tech

- **Language:** C# (.NET Framework 4.x)
- **API:** Autodesk Inventor COM API
- **Threading:** STA, as required by Inventor's COM interop

---

## Roadmap

- [ ] Assembly (`.iam`) template support
- [ ] Optional drawing (`.idw`) and PDF/STEP export per row
- [ ] Quoted-value CSV parsing
- [ ] Read `.xlsx` directly without a CSV export

---
## Screenshots

**Generated parts:** same template, different sizes from the CSV

| Tested-001 (20 × 11 × 2.5 in) | Tested-002 (66 × 47 × 0.179 in) |
|---|---|
| ![Tested-001](docs/Images/tested-001.png) | ![Tested-002](docs/Images/tested-002.png) |

**Successful run:** one model per row, plus a timestamped log

![Successful run](docs/Images/success.png)

**Bad row handled:** the failed row is logged and the batch keeps going

![Failed row logged](docs/Images/fail.png)

---

Author Charles R

Autodesk automation developer and 3D modeler with 10+ years in Inventor and AutoCAD.

