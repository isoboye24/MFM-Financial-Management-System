using MFMFMS.Application.Features.FinancialSummaryMonthlyReports.Queries.GetFinancialSummaryMonthlyReportPDF;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace MFMFMS.Infrastructure.PDF;

public sealed class MonthlyServiceReportDocument : IDocument
{
    private readonly FinancialSummaryMonthlyReportPDFDTO _report;

    private const float BorderWidth = 0.6f;
    private const float BodyFontSize = 7.5f;
    private const float HeaderFontSize = 8.5f;

    private const float SubHeaderFontSize = 9f;
    private const float SectionTitleFontSize = 12f;
    private const float SummaryFontSize = 10f;
    private const float SignatureFontSize = 10f;

    // Brand colours
    private const string Navy = "#09285B";
    private const string Gold = "#F4C44E";
    private const string LightBlue = "#DCE8F8";
    private static readonly Color PaleBlue = Color.FromHex("#EAF2FF");
    private const string DarkText = "#172033";
    private const string BorderColour = "#AAB9D0";

    private static readonly CultureInfo GermanCulture =
        CultureInfo.GetCultureInfo("de-DE");

    private static readonly CultureInfo EnglishCulture =
        CultureInfo.GetCultureInfo("en-GB");

    public MonthlyServiceReportDocument(
        FinancialSummaryMonthlyReportPDFDTO report)
    {
        ArgumentNullException.ThrowIfNull(report);

        if (report.Month is < 1 or > 12)
            throw new ArgumentOutOfRangeException(nameof(report.Month));

        if (report.Year is < 1 or > 9999)
            throw new ArgumentOutOfRangeException(nameof(report.Year));

        _report = report;
    }

    private string MonthName =>
        new DateTime(_report.Year, _report.Month, 1)
            .ToString("MMMM yyyy", EnglishCulture);

    public DocumentMetadata GetMetadata() => new()
    {
        Title = $"Service Report - {MonthName}",
        Author = "The Kingdomites Church International",
        Subject = "Monthly Church Service and Financial Report"
    };

    public DocumentSettings GetSettings() => new();

    // =========================================================
    // ASSETS
    // =========================================================

    private static byte[] LoadAsset(string fileName)
    {
        var assetPath = Path.Combine(
            AppContext.BaseDirectory,
            "Assets",
            fileName);

        if (!File.Exists(assetPath))
        {
            throw new FileNotFoundException(
                $"PDF asset '{fileName}' was not found.",
                assetPath);
        }

        return File.ReadAllBytes(assetPath);
    }

    // =========================================================
    // DOCUMENT COMPOSITION
    // =========================================================
    public void Compose(IDocumentContainer container)
    {
        var churchLogo = LoadAsset("ChurchLogo.png");

        container.Page(page =>
        {
            page.Size(PageSizes.A4.Landscape());

            page.MarginTop(20);
            page.MarginHorizontal(20);
            page.MarginBottom(22);

            page.DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(BodyFontSize)
                .FontColor(DarkText));

            page.Content()
                .PaddingTop(10)
                .Column(column =>
                {
                    column.Spacing(9);

                    // REPORT HEADER - appears only once
                    column.Item()
                        .Element(container =>
                            ComposeHeader(container, churchLogo));

                    // SERVICE TABLE
                    column.Item()
                        .Element(ComposeServiceTable);

                    // EXPENDITURE TABLE
                    column.Item()
                        .Element(ComposeExpenditureTable);

                    // FINANCIAL SUMMARY
                    column.Item()
                        .Element(ComposeFinancialSummary);

                    // SIGNATURE SECTION
                    column.Item()
                        .Element(ComposeSignatureSection);
                });

            // FOOTER - appears on every page
            page.Footer()
                .PaddingTop(5)
                .AlignCenter()
                .Text(text =>
                {
                    text.DefaultTextStyle(style => style
                        .FontFamily("Lato")
                        .FontSize(6)
                        .FontColor("#64748B"));

                    text.Span(
                        "The Kingdomites Church International | Service Report | ");

                    text.Span(MonthName);

                    text.Span(" | Page ");
                    text.CurrentPageNumber();

                    text.Span(" of ");
                    text.TotalPages();
                });
        });
    }

    // =========================================================
    // HEADER
    // =========================================================

    private void ComposeHeader(IContainer container, byte[] churchLogo)
    {
        container
            .Background(Navy)
            .BorderBottom(3)
            .BorderColor(Gold)
            .PaddingHorizontal(12)
            .PaddingVertical(8)
            .Row(row =>
            {
                // Church logo
                row.ConstantItem(115)
                    .Height(90)
                    .Background(Colors.White)
                    .Padding(3)
                    .Image(churchLogo)
                    .FitArea();

                // Vertical divider
                row.ConstantItem(2)
                    .PaddingVertical(3)
                    .Background(Gold);

                // Church name and report information
                row.RelativeItem()
                    .PaddingLeft(12)
                    .Column(column =>
                    {
                        column.Item()
                            .AlignCenter()
                            .Text("THE KINGDOMITES CHURCH INTERNATIONAL")
                            .FontFamily("Lato")
                            .FontSize(23)
                            .Bold()
                            .FontColor(Colors.White);

                        column.Item()
                            .PaddingTop(7)
                            .Row(innerRow =>
                            {
                                innerRow.RelativeItem()
                                    .Background(Gold)
                                    .PaddingVertical(7)
                                    .PaddingHorizontal(10)
                                    .AlignCenter()
                                    .Text("SERVICE REPORT")
                                    .FontSize(14)
                                    .Bold()
                                    .FontColor(Navy);

                                innerRow.ConstantItem(12);

                                innerRow.RelativeItem()
                                    .Border(1)
                                    .BorderColor(Colors.White)
                                    .PaddingVertical(7)
                                    .AlignCenter()
                                    .Text(text =>
                                    {
                                        text.Span("MONTH: ")
                                            .FontSize(14)
                                            .Bold()
                                            .FontColor(Gold);

                                        text.Span(MonthName)
                                            .FontSize(14)
                                            .Bold()
                                            .FontColor(Colors.White);
                                    });
                            });
                    });
            });
    }

    // =========================================================
    // SERVICE AND INCOME TABLE
    // =========================================================

    private void ComposeServiceTable(IContainer container)
    {
        var services = _report.Services
            .OrderBy(x => x.Date)
            .ToList();

        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.ConstantColumn(20);       // #
                columns.ConstantColumn(32);       // Day
                columns.ConstantColumn(58);       // Date

                columns.RelativeColumn(2.5f);     // Message
                columns.RelativeColumn(1.8f);     // Minister

                columns.ConstantColumn(34);       // Male
                columns.ConstantColumn(34);       // Female
                columns.ConstantColumn(36);       // Children
                columns.ConstantColumn(38);       // Attendance total

                columns.RelativeColumn(1.0f);     // Offering
                columns.RelativeColumn(1.0f);     // Tithe
                columns.RelativeColumn(1.0f);     // Seed
                columns.RelativeColumn(1.25f);    // Other Income
                columns.RelativeColumn(1.0f);     // Income total
            });

            // Grouped header
            table.Header(header =>
            {
                header.Cell().RowSpan(2)
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("#");

                header.Cell().RowSpan(2)
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("DAY");

                header.Cell().RowSpan(2)
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("DATE");

                header.Cell().RowSpan(2)
                    .Element(c => HeaderCell(c, Navy))
                    .Text("MESSAGE");

                header.Cell().RowSpan(2)
                    .Element(c => HeaderCell(c, Navy))
                    .Text("MINISTER");

                header.Cell().ColumnSpan(4)
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("ATTENDANCE");

                header.Cell().ColumnSpan(5)
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("INCOME");

                // Second header row: attendance
                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("M");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("F");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("C");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("TOTAL");

                // Second header row: income
                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("Offering");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("Tithe");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("Seed");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("Other Income");

                header.Cell()
                    .Element(SubHeaderCell)
                    .Text("TOTAL");
            });

            // Service rows
            for (var index = 0; index < services.Count; index++)
            {
                var service = services[index];

                var background = index % 2 == 0 ? Colors.White : PaleBlue;

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .AlignCenter()
                    .Text(service.Number.ToString());

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .AlignCenter()
                    .Text(service.Date.ToString(
                        "ddd", EnglishCulture));

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .AlignCenter()
                    .Text(service.Date.ToString("dd.MM.yyyy"));

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .Text(service.Message);

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .Text(service.Minister);

                table.Cell()
                    .Element(c => NumberCell(c, background))
                    .Text(service.Male.ToString());

                table.Cell()
                    .Element(c => NumberCell(c, background))
                    .Text(service.Female.ToString());

                table.Cell()
                    .Element(c => NumberCell(c, background))
                    .Text(service.Children.ToString());

                table.Cell()
                    .Element(c => NumberCell(c, background))
                    .Text(service.TotalAttendance.ToString());

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(service.Offering));

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(service.Tithe));

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(service.Seed));

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(service.OtherIncome));

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(service.TotalIncome));
            }

            if (services.Count == 0)
            {
                table.Cell()
                    .ColumnSpan(14)
                    .Element(c => BodyCell(c, Colors.White))
                    .AlignCenter()
                    .Text("No services recorded for this month.");
            }
        });
    }

    // =========================================================
    // EXPENDITURE TABLE
    // =========================================================

    private void ComposeExpenditureTable(IContainer container)
    {
        var expenditures = _report.Expenditures
            .OrderBy(x => x.Date)
            .ToList();

        container.Table(table =>
        {
            table.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn(2.2f);
                columns.RelativeColumn(0.9f);
                columns.RelativeColumn(1.2f);
            });

            table.Header(header =>
            {
                header.Cell()
                    .Element(c => HeaderCell(c, Navy))
                    .Text("EXPENDITURE");

                header.Cell()
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("AMOUNT");

                header.Cell()
                    .Element(c => HeaderCell(c, Navy))
                    .AlignCenter()
                    .Text("DATE");
            });

            for (var index = 0; index < expenditures.Count; index++)
            {
                var expenditure = expenditures[index];

                var background = index % 2 == 0
                    ? Colors.White
                    : PaleBlue;

                table.Cell()
                    .Element(c => BodyCell(c, background))
                    .Text(expenditure.Summary);

                table.Cell()
                    .Element(c => MoneyCell(c, background))
                    .Text(FormatMoney(expenditure.Amount));

                table.Cell()
                    .Element(c => NumberCell(c, background))
                    .Text(FormatReportDate(expenditure.Date));
            }

            if (expenditures.Count == 0)
            {
                table.Cell()
                    .ColumnSpan(3)
                    .Element(c => BodyCell(c, Colors.White))
                    .AlignCenter()
                    .Text("No expenditures recorded for this month.");
            }

            // Total expenditure
            table.Cell()
                .Element(c => SummaryLabelCell(c, Gold))
                .AlignRight()
                .Text("Total Expenditure:");

            table.Cell()
                .Element(c => SummaryAmountCell(c, Gold))
                .Text(FormatMoney(_report.TotalExpenditure));

            table.Cell()
                .Element(c => SummaryAmountCell(c, Gold))
                .Text("");
        });
    }

    // =========================================================
    // FINANCIAL SUMMARY
    // =========================================================

    private void ComposeFinancialSummary(IContainer container)
    {
        var bibleImage = LoadAsset("Bible.png");

        container
            .Border(1)
            .BorderColor(Navy)
            .Row(row =>
            {
                // Bible illustration
                row.RelativeItem(1)
                    .MinHeight(85)
                    .Padding(5)
                    .AlignCenter()
                    .AlignMiddle()
                    .Image(bibleImage)
                    .FitArea();

                // Financial summary
                row.RelativeItem(1.15f)
                    .Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2.6f);
                            columns.RelativeColumn(1.0f);
                        });

                        AddFinancialSummaryRow(
                            table,
                            "Cash at hand: Balance brought forward from last month:",
                            _report.OpeningBalance);

                        AddFinancialSummaryRow(
                            table,
                            "Total income for this month:",
                            _report.TotalIncome);

                        AddFinancialSummaryRow(
                            table,
                            "Total income (Balance + this month):",
                            _report.OpeningBalance + _report.TotalIncome);

                        AddFinancialSummaryRow(
                            table,
                            "Total Expenditure for this month:",
                            _report.TotalExpenditure);

                        // Closing balance
                        table.Cell()
                            .Element(c => SummaryLabelCell(c, Navy))
                            .AlignRight()
                            .Text("BALANCE:")
                            .FontColor(Gold)
                            .Bold();

                        table.Cell()
                            .Element(c => SummaryAmountCell(c, Gold))
                            .AlignRight()
                            .Text(FormatMoney(_report.ClosingBalance))
                            .FontSize(10)
                            .Bold()
                            .FontColor(Navy);
                    });
            });
    }

    private static void AddFinancialSummaryRow(
        TableDescriptor table,
        string label,
        decimal amount)
    {
        table.Cell()
            .Element(c => BodyCell(c, Colors.White))
            .Text(label)
            .FontSize(7);

        table.Cell()
            .Element(c => MoneyCell(c, Colors.White))
            .Text(FormatMoney(amount))
            .Bold();
    }

    // =========================================================
    // SIGNATURE SECTION
    // =========================================================

    private void ComposeSignatureSection(IContainer container)
    {
        container.Row(row =>
        {
            row.RelativeItem()
                .Column(column =>
                {
                    column.Item()
                        .Element(SignatureHeading)
                        .Text("prepared by secretary's name and signature and date:")
                        .Italic()
                        .Bold();

                    column.Item()
                        .Element(SignatureWritingArea);
                });

            row.RelativeItem()
                .Column(column =>
                {
                    column.Item()
                        .Element(SignatureHeading)
                        .Text("pastor's name, signature and date:")
                        .Italic()
                        .Bold();

                    column.Item()
                        .Element(SignatureWritingArea);
                });
        });
    }

    // =========================================================
    // CELL STYLING
    // =========================================================

    private static IContainer HeaderCell(IContainer container, string background)
    {
        return container
            .Border(BorderWidth)
            .BorderColor(BorderColour)
            .Background(background)
            .PaddingHorizontal(5)
            .PaddingVertical(7)
            .AlignMiddle()
            .DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(HeaderFontSize)
                .Bold()
                .FontColor(Colors.White));
    }

    private static IContainer SubHeaderCell(IContainer container)
    {
        return container
            .Border(BorderWidth)
            .BorderColor(BorderColour)
            .Background(Gold)
            .PaddingHorizontal(4)
            .PaddingVertical(5)
            .AlignCenter()
            .AlignMiddle()
            .DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(SubHeaderFontSize)
                .Bold()
                .FontColor(Navy));
    }

    private static IContainer BodyCell(IContainer container, string background)
    {
        return container
        .Border(BorderWidth)
        .BorderColor(BorderColour)
        .Background(background)
        .PaddingHorizontal(4)
        .PaddingVertical(5)
        .AlignMiddle()
        .DefaultTextStyle(style => style
            .FontFamily("Lato")
            .FontSize(BodyFontSize)
            .FontColor(DarkText));
    }

    private static IContainer NumberCell(IContainer container, string background)
    {
        return BodyCell(container, background)
            .AlignCenter();
    }

    private static IContainer MoneyCell(IContainer container, string background)
    {
        return BodyCell(container, background)
            .AlignRight();
    }

    private static IContainer SummaryLabelCell(IContainer container, string background)
    {
        return container
            .Border(BorderWidth)
            .BorderColor(BorderColour)
            .Background(background)
            .Padding(4)
            .AlignMiddle()
            .DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(8)
                .Bold()
                .FontColor(background == Navy
                    ? Colors.White
                    : DarkText));
    }

    private static IContainer SummaryAmountCell(IContainer container, string background)
    {
        return container
            .Border(BorderWidth)
            .BorderColor(BorderColour)
            .Background(background)
            .Padding(4)
            .AlignMiddle()
            .AlignRight()
            .DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(8)
                .Bold()
                .FontColor(DarkText));
    }

    private static IContainer SignatureHeading(IContainer container)
    {
        return container
            .Border(1)
            .BorderColor(Navy)
            .Background(LightBlue)
            .Padding(7)
            .MinHeight(25)
            .AlignMiddle()
            .DefaultTextStyle(style => style
                .FontFamily("Lato")
                .FontSize(8)
                .FontColor(Navy));
    }

    private static IContainer SignatureWritingArea(IContainer container)
    {
        return container
            .Border(1)
            .BorderColor(Navy)
            .MinHeight(65)
            .Background(Colors.White);
    }

    // =========================================================
    // FORMATTING
    // =========================================================

    private static string FormatMoney(decimal amount)
    {
        return "₦ " + amount.ToString("#,##0.00", GermanCulture);
    }

    private static string FormatReportDate(DateTime date)
    {
        return date.ToString("dd. MMMM yyyy", EnglishCulture);
    }
}
