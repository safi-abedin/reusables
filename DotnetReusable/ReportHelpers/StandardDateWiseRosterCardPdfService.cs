using QuestPDF.Fluent;

namespace LCManagement.Shared.ReportHelpers
{
    public class StandardDateWiseRosterCardPdfService<T, F,TH> : BasePDFService<T, F> where F : IFilterItem
    {
        private readonly TH _tableHeaderInfo;
        public StandardDateWiseRosterCardPdfService(TH tableHeaderInfo)
        {
            _tableHeaderInfo = tableHeaderInfo;
        }

        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {

            var allProperties = typeof(TH).GetProperties(BindingFlags.Public | BindingFlags.Instance);

            container.Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    foreach (var prop in allProperties)
                    {
                        columns.RelativeColumn();
                    }
                });

                table.Header(header =>
                {
                    foreach (var prop in allProperties)
                    {
                        if (prop.Name != "Code" && prop.Name != groupByPropertyName)
                        {
                            var type = Nullable.GetUnderlyingType(prop.PropertyType) ?? prop.PropertyType;

                            var displayAttr = prop.GetCustomAttribute<DisplayHeaderAttribute>();
                            var headerText = displayAttr != null ? displayAttr.HeaderText : prop.Name.ToSentenceCase();

                            header.Cell()
                                  .Element(CellStyleCenter)
                                  .Text(headerText)
                                  .SemiBold()
                                  .FontSize(9);
                        }
                    }
                });


                // Data Rows
                //RenderEmployeeRosterRows(table, dataList.Cast<EmployeeRosterAttendanceCardGridModel>());

                // ====== Styles ======
                static IContainer CellStyleCenter(IContainer container) =>
                   container.Border(1)
                       .BorderColor(Colors.Grey.Lighten1)
                       .Background(Colors.Cyan.Lighten2)
                       .Padding(2)
                       .AlignMiddle()
                       .AlignCenter();

                static IContainer CellStyle(IContainer container) =>
                    container.Border(1).BorderColor(Colors.Grey.Lighten1).Padding(5).AlignMiddle().AlignLeft();

                static IContainer CellStyleRight(IContainer container) =>
                    container.Border(1).BorderColor(Colors.Grey.Lighten1).Padding(5).AlignMiddle().AlignRight();

                static IContainer CellStyleHeader(IContainer container) =>
                    container.Border(1).BorderColor(Colors.Grey.Lighten1).Background(Colors.Grey.Lighten2).Padding(3).AlignMiddle().AlignLeft();

                static IContainer CellStyleHeaderRight(IContainer container) =>
                    container.Border(1).BorderColor(Colors.Grey.Lighten1).Background(Colors.Grey.Lighten2).Padding(3).AlignMiddle().AlignRight();

                static IContainer CellStyleTotal(IContainer container) =>
                    container.Border(1).BorderColor(Colors.Grey.Lighten1).Background(Colors.Grey.Lighten3).Padding(5).AlignMiddle().AlignRight();

                static IContainer CellStyleOnlyTotal(IContainer container) =>
                   container.Border(1).BorderColor(Colors.Grey.Lighten1).Background(Colors.LightGreen.Lighten1).Padding(5).AlignMiddle().AlignRight();
            });
        }
        //private void RenderEmployeeRosterRows(
        //TableDescriptor table,
        //IEnumerable<EmployeeRosterAttendanceCardGridModel> items)
        //{
        //    foreach (var (item, index) in items.Select((val, i) => (val, i)))
        //    {
        //        var shifts = item.RosterAttendances.ToList();
        //        if (!shifts.Any()) continue;

        //        // === First row (with rowspan columns) ===
        //        table.Cell()
        //            .RowSpan((uint)shifts.Count) // serial no
        //            .Element(CellStyleCenter)
        //            .Text((index + 1).ToString());

        //        table.Cell()
        //            .RowSpan((uint)shifts.Count) // Date
        //            .Element(CellStyleCenter)
        //            .Text(item.Date);

        //        table.Cell()
        //            .RowSpan((uint)shifts.Count) // Day
        //            .Element(CellStyleCenter)
        //            .Text(item.Day);

        //        // First shift
        //        RenderShiftRow(table, shifts[0]);

        //        // === Remaining shifts ===
        //        foreach (var shift in shifts.Skip(1))
        //        {
        //            RenderShiftRow(table, shift);
        //        }
        //    }

        //    // === Helpers ===
        //    static void RenderShiftRow(TableDescriptor table, EmployeeRosterAttendanceModel shift)
        //    {
        //        table.Cell().Element(CellStyleCenter).Text(shift.Shift);

        //        table.Cell().Element(CellStyleCenter)
        //            .Text(shift.StartTime!);

        //        table.Cell().Element(CellStyleCenter).Text(shift.InTime ?? "");
        //        table.Cell().Element(CellStyleCenter).Text(shift.CheckInType ?? "");

        //        table.Cell().Element(CellStyleCenter).Text(text =>
        //        {
        //            if (shift.LateTime != null && shift.LateTime != TimeSpan.Zero)
        //            {
        //                text.Span(shift.LateTime.Value.ToString(@"hh\:mm"))
        //                    .FontColor(Colors.Red.Medium);
        //            }
        //        });

        //        table.Cell().Element(CellStyleCenter)
        //            .Text(shift.EndTime!);

        //        table.Cell().Element(CellStyleCenter).Text(shift.OutTime ?? "");
        //        table.Cell().Element(CellStyleCenter).Text(shift.CheckOutType ?? "");

        //        // Status with color badge
        //        table.Cell().Element(CellStyleCenter).Text(text =>
        //        {
        //            var status = shift.Status ?? "";

        //            var color = status switch
        //            {
        //                "Present" => Colors.Green.Medium,
        //                "Absent" => Colors.Red.Medium,
        //                "Weekend" => Colors.Blue.Medium,
        //                "Holiday" => Colors.Pink.Medium,
        //                "Late" => Colors.Purple.Medium,
        //                _ => Colors.Grey.Darken2
        //            };

        //            text.Span(status).FontColor(color);
        //        });
        //    }

        //    static IContainer CellStyleCenter(IContainer container) =>
        //        container.Border(1)
        //            .BorderColor(Colors.Grey.Lighten1)
        //            .Padding(2)
        //            .AlignMiddle()
        //            .AlignCenter();
        //}

    }
}
