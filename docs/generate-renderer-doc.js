const {
    Document, Packer, Paragraph, TextRun, Table, TableRow, TableCell,
    Header, Footer, AlignmentType, HeadingLevel, BorderStyle, WidthType,
    ShadingType, VerticalAlign, PageNumber, LevelFormat, ExternalHyperlink,
    PageBreak
} = require("docx");
const fs = require("fs");

// ── Colour palette ────────────────────────────────────────────────────────────
const BLUE_DARK  = "1F3864";
const BLUE_MID   = "2E75B6";
const BLUE_LIGHT = "D5E8F0";
const GREY_LIGHT = "F2F2F2";
const GREEN_FILL = "E2EFDA";
const AMBER_FILL = "FFF2CC";
const WHITE      = "FFFFFF";

// ── Border helpers ────────────────────────────────────────────────────────────
const thinBorder  = { style: BorderStyle.SINGLE, size: 1,  color: "CCCCCC" };
const thickBorder = { style: BorderStyle.SINGLE, size: 4,  color: BLUE_MID  };
const allThin  = { top: thinBorder,  bottom: thinBorder,  left: thinBorder,  right: thinBorder  };
const allThick = { top: thickBorder, bottom: thickBorder, left: thickBorder, right: thickBorder };
const noBorder = { style: BorderStyle.NONE, size: 0, color: "FFFFFF" };
const noBorders = { top: noBorder, bottom: noBorder, left: noBorder, right: noBorder };

// ── DXA constants  (1440 DXA = 1 inch, page = 12240, margins = 2×1080) ───────
const PAGE_W    = 12240;
const MARGIN    = 1080;
const CONTENT_W = PAGE_W - 2 * MARGIN;  // 10080

// ── Reusable paragraph builders ───────────────────────────────────────────────
function h1(text) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_1,
        spacing: { before: 320, after: 160 },
        children: [new TextRun({ text, font: "Arial", size: 28, bold: true, color: BLUE_DARK })]
    });
}

function h2(text) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_2,
        spacing: { before: 240, after: 120 },
        children: [new TextRun({ text, font: "Arial", size: 24, bold: true, color: BLUE_MID })]
    });
}

function h3(text) {
    return new Paragraph({
        heading: HeadingLevel.HEADING_3,
        spacing: { before: 180, after: 80 },
        children: [new TextRun({ text, font: "Arial", size: 22, bold: true, color: BLUE_DARK })]
    });
}

function body(text, bold = false, italic = false) {
    return new Paragraph({
        spacing: { before: 60, after: 80 },
        children: [new TextRun({ text, font: "Arial", size: 20, bold, italic })]
    });
}

function spacer() {
    return new Paragraph({ spacing: { before: 60, after: 60 }, children: [new TextRun("")] });
}

function bullet(text, bold = false) {
    return new Paragraph({
        numbering: { reference: "bullets", level: 0 },
        spacing: { before: 40, after: 40 },
        children: [new TextRun({ text, font: "Arial", size: 20, bold })]
    });
}

function subBullet(text) {
    return new Paragraph({
        numbering: { reference: "bullets", level: 1 },
        spacing: { before: 30, after: 30 },
        children: [new TextRun({ text, font: "Arial", size: 20, italic: true })]
    });
}

function note(text) {
    return new Paragraph({
        spacing: { before: 80, after: 80 },
        indent: { left: 360 },
        border: { left: { style: BorderStyle.SINGLE, size: 12, color: BLUE_MID, space: 8 } },
        children: [new TextRun({ text, font: "Arial", size: 20, italic: true, color: "444444" })]
    });
}

function code(text) {
    return new Paragraph({
        spacing: { before: 40, after: 40 },
        shading: { fill: "F0F0F0", type: ShadingType.CLEAR },
        children: [new TextRun({ text, font: "Courier New", size: 18 })]
    });
}

function pageBreak() {
    return new Paragraph({ children: [new PageBreak()] });
}

// ── Section-title banner ──────────────────────────────────────────────────────
function sectionBanner(text) {
    return new Table({
        width: { size: CONTENT_W, type: WidthType.DXA },
        columnWidths: [CONTENT_W],
        rows: [new TableRow({
            children: [new TableCell({
                borders: noBorders,
                width: { size: CONTENT_W, type: WidthType.DXA },
                shading: { fill: BLUE_DARK, type: ShadingType.CLEAR },
                margins: { top: 120, bottom: 120, left: 200, right: 200 },
                children: [new Paragraph({
                    alignment: AlignmentType.LEFT,
                    children: [new TextRun({ text, font: "Arial", size: 24, bold: true, color: WHITE })]
                })]
            })]
        })]
    });
}

// ── Two-column key-value table ────────────────────────────────────────────────
function kvTable(rows, col1W = 2800) {
    const col2W = CONTENT_W - col1W;
    return new Table({
        width: { size: CONTENT_W, type: WidthType.DXA },
        columnWidths: [col1W, col2W],
        rows: rows.map((r, i) => new TableRow({
            children: [
                new TableCell({
                    borders: allThin,
                    width: { size: col1W, type: WidthType.DXA },
                    shading: { fill: i === 0 ? BLUE_MID : GREY_LIGHT, type: ShadingType.CLEAR },
                    margins: { top: 80, bottom: 80, left: 120, right: 120 },
                    children: [new Paragraph({
                        children: [new TextRun({
                            text: r[0], font: "Arial", size: 20,
                            bold: true, color: i === 0 ? WHITE : BLUE_DARK
                        })]
                    })]
                }),
                new TableCell({
                    borders: allThin,
                    width: { size: col2W, type: WidthType.DXA },
                    shading: { fill: i === 0 ? BLUE_LIGHT : WHITE, type: ShadingType.CLEAR },
                    margins: { top: 80, bottom: 80, left: 120, right: 120 },
                    children: [new Paragraph({
                        children: [new TextRun({ text: r[1], font: "Arial", size: 20 })]
                    })]
                })
            ]
        }))
    });
}

// ── Change-summary table (round, what changed, benefit) ──────────────────────
function changeTable(rows) {
    const w = [900, 4000, 5180];
    return new Table({
        width: { size: CONTENT_W, type: WidthType.DXA },
        columnWidths: w,
        rows: [
            new TableRow({
                tableHeader: true,
                children: ["Round", "What Changed", "Benefit"].map((h, i) =>
                    new TableCell({
                        borders: allThin,
                        width: { size: w[i], type: WidthType.DXA },
                        shading: { fill: BLUE_DARK, type: ShadingType.CLEAR },
                        margins: { top: 80, bottom: 80, left: 120, right: 120 },
                        children: [new Paragraph({
                            children: [new TextRun({ text: h, font: "Arial", size: 20, bold: true, color: WHITE })]
                        })]
                    })
                )
            }),
            ...rows.map((r, i) => new TableRow({
                children: r.map((cell, ci) => new TableCell({
                    borders: allThin,
                    width: { size: w[ci], type: WidthType.DXA },
                    shading: { fill: i % 2 === 0 ? WHITE : GREY_LIGHT, type: ShadingType.CLEAR },
                    margins: { top: 80, bottom: 80, left: 120, right: 120 },
                    children: [new Paragraph({
                        children: [new TextRun({ text: cell, font: "Arial", size: 19 })]
                    })]
                }))
            }))
        ]
    });
}

// ── Code block table (monospaced, shaded) ────────────────────────────────────
function codeBlock(lines) {
    return new Table({
        width: { size: CONTENT_W, type: WidthType.DXA },
        columnWidths: [CONTENT_W],
        rows: [new TableRow({
            children: [new TableCell({
                borders: allThin,
                width: { size: CONTENT_W, type: WidthType.DXA },
                shading: { fill: "1E1E1E", type: ShadingType.CLEAR },
                margins: { top: 120, bottom: 120, left: 200, right: 200 },
                children: lines.map(l => new Paragraph({
                    spacing: { before: 20, after: 20 },
                    children: [new TextRun({ text: l, font: "Courier New", size: 17, color: "D4D4D4" })]
                }))
            })]
        })]
    });
}

// ─────────────────────────────────────────────────────────────────────────────
//  DOCUMENT
// ─────────────────────────────────────────────────────────────────────────────
const doc = new Document({
    numbering: {
        config: [
            {
                reference: "bullets",
                levels: [
                    { level: 0, format: LevelFormat.BULLET, text: "•", alignment: AlignmentType.LEFT,
                      style: { paragraph: { indent: { left: 720, hanging: 360 } } } },
                    { level: 1, format: LevelFormat.BULLET, text: "◦", alignment: AlignmentType.LEFT,
                      style: { paragraph: { indent: { left: 1080, hanging: 360 } } } }
                ]
            }
        ]
    },
    styles: {
        default: { document: { run: { font: "Arial", size: 20 } } },
        paragraphStyles: [
            { id: "Heading1", name: "Heading 1", basedOn: "Normal", next: "Normal", quickFormat: true,
              run: { size: 28, bold: true, font: "Arial", color: BLUE_DARK },
              paragraph: { spacing: { before: 320, after: 160 }, outlineLevel: 0 } },
            { id: "Heading2", name: "Heading 2", basedOn: "Normal", next: "Normal", quickFormat: true,
              run: { size: 24, bold: true, font: "Arial", color: BLUE_MID },
              paragraph: { spacing: { before: 240, after: 120 }, outlineLevel: 1 } },
            { id: "Heading3", name: "Heading 3", basedOn: "Normal", next: "Normal", quickFormat: true,
              run: { size: 22, bold: true, font: "Arial", color: BLUE_DARK },
              paragraph: { spacing: { before: 180, after: 80 }, outlineLevel: 2 } },
        ]
    },
    sections: [{
        properties: {
            page: {
                size: { width: 12240, height: 15840 },
                margin: { top: MARGIN, right: MARGIN, bottom: MARGIN, left: MARGIN }
            }
        },
        headers: {
            default: new Header({
                children: [new Paragraph({
                    border: { bottom: { style: BorderStyle.SINGLE, size: 6, color: BLUE_MID, space: 4 } },
                    children: [
                        new TextRun({ text: "DigisureERP – ReportRenderer", font: "Arial", size: 18, bold: true, color: BLUE_DARK }),
                        new TextRun({ text: "  |  Change Log & Usage Guide", font: "Arial", size: 18, color: "666666" })
                    ]
                })]
            })
        },
        footers: {
            default: new Footer({
                children: [new Paragraph({
                    alignment: AlignmentType.RIGHT,
                    border: { top: { style: BorderStyle.SINGLE, size: 6, color: BLUE_MID, space: 4 } },
                    children: [
                        new TextRun({ text: "Page ", font: "Arial", size: 18, color: "666666" }),
                        new TextRun({ children: [PageNumber.CURRENT], font: "Arial", size: 18, color: "666666" }),
                        new TextRun({ text: " of ", font: "Arial", size: 18, color: "666666" }),
                        new TextRun({ children: [PageNumber.TOTAL_PAGES], font: "Arial", size: 18, color: "666666" })
                    ]
                })]
            })
        },
        children: [

            // ══════════════════════════════════════════════════════════════
            //  COVER
            // ══════════════════════════════════════════════════════════════
            new Table({
                width: { size: CONTENT_W, type: WidthType.DXA },
                columnWidths: [CONTENT_W],
                rows: [new TableRow({ children: [new TableCell({
                    borders: noBorders,
                    width: { size: CONTENT_W, type: WidthType.DXA },
                    shading: { fill: BLUE_DARK, type: ShadingType.CLEAR },
                    margins: { top: 600, bottom: 600, left: 400, right: 400 },
                    children: [
                        new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 120 }, children: [
                            new TextRun({ text: "DigisureERP", font: "Arial", size: 48, bold: true, color: WHITE })
                        ]}),
                        new Paragraph({ alignment: AlignmentType.CENTER, spacing: { after: 80 }, children: [
                            new TextRun({ text: "ReportRenderer Library", font: "Arial", size: 36, bold: false, color: "A9C4E4" })
                        ]}),
                        new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 240 }, children: [
                            new TextRun({ text: "Change Log & Developer Usage Guide", font: "Arial", size: 24, italic: true, color: "C8D8E8" })
                        ]}),
                        new Paragraph({ alignment: AlignmentType.CENTER, spacing: { before: 200 }, children: [
                            new TextRun({ text: "Prepared: June 2026", font: "Arial", size: 20, color: "A0B8CC" })
                        ]})
                    ]
                })]})]
            }),

            spacer(),
            spacer(),

            // ══════════════════════════════════════════════════════════════
            //  SECTION 1 – Overview
            // ══════════════════════════════════════════════════════════════
            sectionBanner("1. Overview"),
            spacer(),

            body("The ReportRenderer is a standalone C# class library (net8.0) within DigisureERP that generates reports in PDF, Excel, plain-text, and HTML formats from either a DataTable or a typed List<T>."),
            spacer(),
            body("This document covers:"),
            bullet("All improvements applied across five rounds of refactoring"),
            bullet("The current architecture of the library"),
            bullet("Step-by-step instructions for using the renderer inside the DigisureERP.UI project"),
            spacer(),

            kvTable([
                ["Property",          "Value"],
                ["Target Framework",  "net8.0"],
                ["Nullable",          "enable"],
                ["PDF Engine",        "Syncfusion.Pdf.Net.Core v33.2"],
                ["Excel Engine",      "Syncfusion.XlsIO.Net.Core v33.2"],
                ["DI Registration",   "builder.Services.AddReportRenderer()"],
            ]),

            spacer(),
            pageBreak(),

            // ══════════════════════════════════════════════════════════════
            //  SECTION 2 – Change Log
            // ══════════════════════════════════════════════════════════════
            sectionBanner("2. Change Log – What Was Improved and Why"),
            spacer(),

            changeTable([
                ["1", "Added List<T> / IEnumerable<T> input support via generic Render<T>() overload", "Callers no longer need to convert typed lists to DataTable manually; DataTableConverter caches reflection per type."],
                ["2", "Fixed memory leak in ReportProgressStore", "Jobs now carry a CreatedAt timestamp; ReportProgressCleanupService (BackgroundService) evicts stale entries every 60 s; Remove() allows immediate cleanup after download."],
                ["3", "Eliminated nullable violations, magic numbers, missing validation", "ValueSelector / KeySelector marked required; string properties default to \"\"; ReportDefinition.Validate() called at the top of every Generate(); Action<int,string>? parameters made nullable."],
                ["4", "Replaced O(n) FirstOrDefault per cell with O(1) dictionary lookup", "BuildColumnMap() pre-computes Dictionary<(Serial,Line),ReportColumn> once per render; all 13 call sites converted to TryGetValue; all GPMS namespace remnants removed."],
                ["5", "Removed Controller coupling; deleted dead code", "IReportRenderer now returns ReportResult (byte[], ContentType, FileName) – zero MVC dependency in the library. GROUP_LABEL_WIDTH=0 (no-op) and commented AutofitColumns deleted."],
            ]),

            spacer(),
            spacer(),

            // ── Round 1 detail ────────────────────────────────────────────
            h2("Round 1 – List<T> Input Support"),
            spacer(),

            body("Previously every caller had to build a DataTable by hand. The following additions make typed lists the primary API:"),
            spacer(),

            bullet("DataTableConverter.cs", true),
            subBullet("Reflection cache: ConcurrentDictionary<Type, PropertyInfo[]> avoids repeated GetProperties() calls for the same type."),
            subBullet("Filters to public, instance, readable properties only."),
            bullet("ReportColumnBuilder.cs  (new)", true),
            subBullet("Static factory For<T>() creates a ReportColumn with a strongly-typed Func<T, object?> selector."),
            subBullet("Eliminates DataRow casts at every call site."),
            bullet("IReportRenderer / ReportHelper", true),
            subBullet("Render<T>() overload delegates to DataTableConverter.ToDataTable() then calls the DataTable overload."),
            subBullet("Renderers themselves remain DataTable-based – no changes needed inside each engine."),

            spacer(),

            // ── Round 2 detail ────────────────────────────────────────────
            h2("Round 2 – Memory Leak Fix in ReportProgressStore"),
            spacer(),

            body("The in-process job store (ConcurrentDictionary) had no eviction strategy. A long-running server would accumulate unbounded entries."),
            spacer(),

            bullet("ReportProgressInfo now carries CreatedAt (DateTime.UtcNow at registration)."),
            bullet("ReportProgressStore.Remove(jobId) – call this in the download action after File() is returned so confirmed-delivered jobs are freed immediately."),
            bullet("ReportProgressStore.Cleanup(TimeSpan maxAge) – iterates the dictionary and removes entries older than maxAge."),
            bullet("ReportProgressStore.ActiveJobCount – read-only count, used by the cleanup service for logging."),
            bullet("ReportProgressCleanupService – BackgroundService registered via AddReportRenderer(); scans every 60 s, evicts jobs older than 10 min."),

            spacer(),

            // ── Round 3 detail ────────────────────────────────────────────
            h2("Round 3 – Nullable Violations, Magic Numbers, Missing Validation"),
            spacer(),

            bullet("ReportColumn: Header = \"\", Format = \"\", ValueSelector marked required."),
            bullet("GroupDefinition: GroupName = \"\", KeySelector marked required, PageBreakSelector nullable."),
            bullet("PageSettings / ReportTextLine / CaptionSetting: all non-nullable string properties defaulted to \"\"."),
            bullet("ReportDefinition.Validate() checks for zero columns and any column missing a ValueSelector; called at the top of every renderer’s Generate() method."),
            bullet("All Action<int,string> progress-callback parameters changed to Action<int,string>? so null is a valid no-op."),
            bullet("ReportFormat enum (new): Excel=1, Pdf=2, Text=3, Html=4 replaces the int renderingType magic number throughout."),

            spacer(),

            // ── Round 4 detail ────────────────────────────────────────────
            h2("Round 4 – Performance, Namespace, Encapsulation"),
            spacer(),

            body("The inner render loop previously called FirstOrDefault() on Columns for every cell of every row, making it O(rows × columns)."),
            spacer(),

            bullet("ReportDefinition.GetLogicalColumns() – returns columns where DetailLineNumber == 1, ordered by ColumnSerial. Computed once per Generate() call."),
            bullet("ReportDefinition.BuildColumnMap() – returns Dictionary<(ColumnSerial, DetailLineNumber), ReportColumn>. All 13 FirstOrDefault call sites across four renderers replaced with columnMap.TryGetValue()."),
            bullet("TextReportRenderer stores _masterColumns and _columnMap as instance fields, reset at the top of each Render() call; all helper methods share them without parameters."),
            bullet("All four renderer files and two helper files had namespace DigisureERP.ReportRenderer; GPMS remnants fully removed."),
            bullet("Redundant self-imports removed from HtmlTableRenderer and TextReportRenderer."),

            spacer(),

            // ── Round 5 detail ────────────────────────────────────────────
            h2("Round 5 – Dead Code & Architectural Decoupling"),
            spacer(),

            bullet("ReportResult (new model): sealed class with required byte[] Bytes, string ContentType, string FileName."),
            bullet("IReportRenderer.Render() / Render<T>() now return ReportResult instead of FileContentResult. The Controller parameter is removed entirely."),
            bullet("ReportRenderer.csproj no longer needs any Microsoft.AspNetCore.Mvc reference."),
            bullet("GROUP_LABEL_WIDTH = 0 constant in TextReportRenderer removed; the PadRight(0) call it caused was a no-op."),
            bullet("Two commented-out AutofitColumns lines in SyncfusionExcelReportRenderer deleted."),

            spacer(),
            note("Final build result after all five rounds: 0 Warnings, 0 Errors for both ReportRenderer.csproj and DigisureERP.UI.csproj."),

            spacer(),
            pageBreak(),

            // ══════════════════════════════════════════════════════════════
            //  SECTION 3 – Architecture
            // ══════════════════════════════════════════════════════════════
            sectionBanner("3. Library Architecture"),
            spacer(),

            body("The library is structured into four layers. All public types live in the DigisureERP.ReportRenderer namespace."),
            spacer(),

            kvTable([
                ["Folder / File",                    "Responsibility"],
                ["Models/ReportDefinition",          "Top-level definition: columns, grouping, page settings, headers, footers. Carries Validate(), GetLogicalColumns(), BuildColumnMap()."],
                ["Models/ReportColumn",              "Single column: header, width, alignment, format, multi-line header, ValueSelector (required Func<object,object?>)."],
                ["Models/ReportFormat",              "Enum: Excel=1, Pdf=2, Text=3, Html=4."],
                ["Models/ReportResult",              "Return type from IReportRenderer: Bytes, ContentType, FileName."],
                ["Models/ReportProgressStore",       "Static ConcurrentDictionary of in-flight jobs. Thread-safe Update / Remove / Cleanup / ActiveJobCount."],
                ["Interfaces/IReportRenderer",       "Entry point. Two overloads: Render(DataTable) and Render<T>(IEnumerable<T>). Returns ReportResult."],
                ["Interfaces/IPdfReportRenderer",    "Contract for the Syncfusion PDF engine."],
                ["Interfaces/IExcelReportRenderer",  "Contract for the Syncfusion Excel engine."],
                ["Interfaces/ITextReportRenderer",   "Contract for the plain-text engine."],
                ["Interfaces/IHtmlReportRenderer",   "Contract for the HTML engine."],
                ["Helpers/ReportHelper",             "Implements IReportRenderer. Routes to the correct engine, builds ReportResult."],
                ["Helpers/ReportColumnBuilder",      "Static For<T>() factory. Creates typed ReportColumn instances without DataRow casts."],
                ["Helpers/DataTableConverter",       "ToDataTable<T>(): reflection with per-type caching via ConcurrentDictionary."],
                ["Renderers/SyncfusionPdfRenderer",  "Generates PDF bytes. Calls def.Validate() then uses BuildColumnMap() / GetLogicalColumns() for O(1) cell lookup."],
                ["Renderers/SyncfusionExcelRenderer","Generates XLSX bytes via ExcelReportRendererHelper."],
                ["Renderers/TextReportRenderer",     "Generates fixed-width plain text. Stores _masterColumns / _columnMap as instance fields."],
                ["Renderers/HtmlTableRenderer",      "Generates self-contained HTML table string."],
                ["ReportProgressCleanupService",     "BackgroundService: evicts jobs older than 10 min every 60 s."],
                ["ReportRendererServiceExtensions",  "AddReportRenderer() extension registers all five services + the cleanup background service."],
            ], 3200),

            spacer(),
            pageBreak(),

            // ══════════════════════════════════════════════════════════════
            //  SECTION 4 – How to Use in DigisureERP.UI
            // ══════════════════════════════════════════════════════════════
            sectionBanner("4. How to Use the Renderer in DigisureERP.UI"),
            spacer(),

            // ── 4.1 Registration ─────────────────────────────────────────
            h2("4.1  Register Services (Program.cs)"),
            spacer(),

            body("One extension method registers all renderers and the background cleanup service:"),
            spacer(),

            codeBlock([
                "// DigisureERP.UI/Program.cs",
                "using DigisureERP.ReportRenderer;",
                "",
                "var builder = WebApplication.CreateBuilder(args);",
                "",
                "// ... other registrations ...",
                "",
                "builder.Services.AddReportRenderer();   // <-- add this line",
                "",
                "var app = builder.Build();",
            ]),
            spacer(),

            body("AddReportRenderer() registers:"),
            bullet("IPdfReportRenderer   → SyncfusionPdfReportRenderer   (Singleton)"),
            bullet("IExcelReportRenderer → SyncfusionExcelReportRenderer  (Singleton)"),
            bullet("ITextReportRenderer  → TextReportRendererHelper       (Singleton)"),
            bullet("IHtmlReportRenderer  → HtmlReportRenderer             (Singleton)"),
            bullet("IReportRenderer      → ReportHelper                   (Singleton)"),
            bullet("ReportProgressCleanupService                             (HostedService)"),

            spacer(),

            // ── 4.2 Inject ───────────────────────────────────────────────
            h2("4.2  Inject IReportRenderer into a Controller"),
            spacer(),

            codeBlock([
                "using DigisureERP.ReportRenderer;",
                "using Microsoft.AspNetCore.Mvc;",
                "",
                "public class SalesController : Controller",
                "{",
                "    private readonly IReportRenderer _renderer;",
                "",
                "    public SalesController(IReportRenderer renderer)",
                "    {",
                "        _renderer = renderer;",
                "    }",
                "}",
            ]),
            spacer(),

            // ── 4.3 Build a ReportDefinition ─────────────────────────────
            h2("4.3  Build a ReportDefinition with Typed Columns"),
            spacer(),

            body("Use ReportColumnBuilder.For<T>() to create columns with compile-time-safe selectors. The selector receives your model type directly – no DataRow or casting."),
            spacer(),

            codeBlock([
                "// Example model returned by your API call",
                "public class SalesRow",
                "{",
                "    public string CustomerName { get; set; } = \"\";",
                "    public string Region       { get; set; } = \"\";",
                "    public decimal Amount      { get; set; }",
                "    public DateTime SaleDate   { get; set; }",
                "}",
                "",
                "private ReportDefinition BuildSalesReportDef()",
                "{",
                "    var def = new ReportDefinition",
                "    {",
                "        Headers = [ new ReportTextLine { Text = \"Sales Report\",    Align = TextAlign.Center },",
                "                    new ReportTextLine { Text = \"Acme Corporation\", Align = TextAlign.Center } ],",
                "        DetailLinesPerRecord = 1,",
                "        PageSettings = new PageSettings",
                "        {",
                "            ShowGrandTotal    = true,",
                "            ShowGroupTotal    = true,",
                "            ShowColumnSeparator = true,",
                "        }",
                "    };",
                "",
                "    def.Columns.Add(ReportColumnBuilder.For<SalesRow>(",
                "        header:   \"Customer\",",
                "        width:    30,",
                "        align:    TextAlign.Left,",
                "        selector: r => r.CustomerName));",
                "",
                "    def.Columns.Add(ReportColumnBuilder.For<SalesRow>(",
                "        header:   \"Region\",",
                "        width:    15,",
                "        align:    TextAlign.Left,",
                "        selector: r => r.Region));",
                "",
                "    def.Columns.Add(ReportColumnBuilder.For<SalesRow>(",
                "        header:   \"Amount\",",
                "        width:    15,",
                "        align:    TextAlign.Right,",
                "        selector: r => r.Amount,",
                "        format:   \"#,##0.00\",",
                "        isTotal:  true));",
                "",
                "    def.Columns.Add(ReportColumnBuilder.For<SalesRow>(",
                "        header:   \"Date\",",
                "        width:    12,",
                "        align:    TextAlign.Center,",
                "        selector: r => r.SaleDate.ToString(\"dd/MM/yyyy\")));",
                "",
                "    def.GroupBy.Add(new GroupDefinition",
                "    {",
                "        GroupName   = \"Region\",",
                "        KeySelector = row => ((SalesRow)row).Region",
                "    });",
                "",
                "    return def;",
                "}",
            ]),
            spacer(),

            // ── 4.4 Controller Action ────────────────────────────────────
            h2("4.4  Controller Action – Render and Return the File"),
            spacer(),

            body("The Render<T>() overload accepts any IEnumerable<T> directly. The renderer converts it to a DataTable internally. Call ReportProgressStore.Remove() after returning the file to release the job slot immediately."),
            spacer(),

            codeBlock([
                "public async Task<IActionResult> DownloadSalesReport(",
                "    ReportFormat format,",
                "    string       dateRange,",
                "    string       jobId)",
                "{",
                "    // 1. Fetch data from API / service layer",
                "    List<SalesRow> rows = await _salesService.GetSalesRowsAsync();",
                "",
                "    // 2. Build report definition",
                "    var def = BuildSalesReportDef();",
                "",
                "    // 3. Render – returns plain ReportResult (no MVC dependency in library)",
                "    ReportResult result = _renderer.Render<SalesRow>(",
                "        format:    format,",
                "        data:      rows,",
                "        def:       def,",
                "        dateRange: dateRange,",
                "        fileName:  \"SalesReport\",",
                "        jobId:     jobId);",
                "",
                "    // 4. Free the progress slot immediately after file is delivered",
                "    ReportProgressStore.Remove(jobId);",
                "",
                "    // 5. Return the file to the browser",
                "    return File(result.Bytes, result.ContentType, result.FileName);",
                "}",
            ]),
            spacer(),

            // ── 4.5 Progress Tracking ────────────────────────────────────
            h2("4.5  Tracking Progress (Long-Running Reports)"),
            spacer(),

            body("For large reports that run in a background task, the renderer writes progress to ReportProgressStore using the jobId. Poll from the browser with an AJAX endpoint:"),
            spacer(),

            codeBlock([
                "// Register a job before starting background work",
                "string jobId = Guid.NewGuid().ToString();",
                "ReportProgressStore.Register(jobId);",
                "",
                "// Poll endpoint – returns { percent, message, isComplete, fileBytes }",
                "[HttpGet(\"report-progress/{jobId}\")]",
                "public IActionResult GetProgress(string jobId)",
                "{",
                "    var info = ReportProgressStore.Get(jobId);",
                "    if (info == null) return NotFound();",
                "    return Json(new { info.Percent, info.Message, info.IsComplete });",
                "}",
                "",
                "// After the background task finishes, store the bytes:",
                "ReportProgressStore.SetFileBytes(jobId, result.Bytes);",
                "",
                "// Download endpoint – called by browser once IsComplete == true",
                "[HttpGet(\"report-download/{jobId}\")]",
                "public IActionResult Download(string jobId)",
                "{",
                "    var info = ReportProgressStore.Get(jobId);",
                "    if (info?.FileBytes == null) return NotFound();",
                "    ReportProgressStore.Remove(jobId);   // free immediately",
                "    return File(info.FileBytes, \"application/pdf\", \"Report.pdf\");",
                "}",
            ]),
            spacer(),
            note("The ReportProgressCleanupService automatically evicts any job that has not been removed within 10 minutes. You do not need to manage this yourself."),

            spacer(),

            // ── 4.6 DataTable overload ───────────────────────────────────
            h2("4.6  Using a DataTable Directly (Optional)"),
            spacer(),

            body("If your data source already produces a DataTable (e.g., Dapper with ExecuteReader), use the DataTable overload of Render() and set ValueSelector via column name:"),
            spacer(),

            codeBlock([
                "// Column using DataRow selector",
                "def.Columns.Add(new ReportColumn",
                "{",
                "    Header        = \"Customer\",",
                "    Width         = 30,",
                "    Align         = TextAlign.Left,",
                "    ValueSelector = row => ((DataRow)row)[\"CustomerName\"]",
                "});",
                "",
                "// Render with DataTable",
                "ReportResult result = _renderer.Render(",
                "    format:    ReportFormat.Excel,",
                "    dt:        dataTable,",
                "    def:       def,",
                "    dateRange: \"April 2026\",",
                "    fileName:  \"CustomerReport\",",
                "    jobId:     jobId);",
            ]),
            spacer(),

            // ── 4.7 Format Enum Reference ────────────────────────────────
            h2("4.7  ReportFormat Values"),
            spacer(),

            kvTable([
                ["Enum Value",       "Output"],
                ["ReportFormat.Excel", "XLSX spreadsheet  (application/vnd.openxmlformats-officedocument.spreadsheetml.sheet)"],
                ["ReportFormat.Pdf",   "PDF document      (application/pdf)"],
                ["ReportFormat.Text",  "Plain text file   (text/plain, UTF-8)"],
                ["ReportFormat.Html",  "HTML table        (text/html, UTF-8)"],
            ]),

            spacer(),
            pageBreak(),

            // ══════════════════════════════════════════════════════════════
            //  SECTION 5 – Remaining Recommendations
            // ══════════════════════════════════════════════════════════════
            sectionBanner("5. Remaining Security Recommendations (Not Yet Addressed)"),
            spacer(),

            body("The following items were identified during the full codebase review but are outside the scope of the ReportRenderer work. They should be addressed before the application is deployed to production."),
            spacer(),

            kvTable([
                ["Severity",  "Issue"],
                ["Critical",  "SA credentials and JWT signing key stored in plain text inside appsettings.json. Move to environment variables, Azure Key Vault, or the Secrets Manager."],
                ["Critical",  "Welcome email sends the user’s plaintext password. Use a one-time password-reset link instead."],
                ["High",      "Password reset tokens are GUIDs (predictable entropy). Use RandomNumberGenerator.GetBytes(32) and store a hash."],
                ["High",      "No rate limiting on the login endpoint. Add ASP.NET Core rate-limiting middleware or a per-IP lockout policy."],
                ["Medium",    "Account deactivation check returns the same error as wrong password, which leaks whether an account exists. Return a generic message for all failed login attempts."],
            ], 1500),

            spacer(),
            note("These issues affect DigisureERP.API and DigisureERP.Infrastructure, not the ReportRenderer library."),
        ]
    }]
});

Packer.toBuffer(doc).then(buffer => {
    fs.writeFileSync("D:/Claude Projects/DigisureERP/docs/ReportRenderer-ChangeLog-UsageGuide.docx", buffer);
    console.log("Document written successfully.");
}).catch(err => {
    console.error("Error:", err);
    process.exit(1);
});
