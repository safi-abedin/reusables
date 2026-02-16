namespace LCManagement.Shared.ReportHelpers
{
    public class StandardEmployeeWiseRosterDetailsPdfService<T, F> : BasePDFService<T, F> where F : IFilterItem
    {
        public ICollection<ReportDynamicTableHeader> _tableHeader { get; set; }
        public StandardEmployeeWiseRosterDetailsPdfService(ICollection<ReportDynamicTableHeader> tableHeader)
        {
            _tableHeader = tableHeader;
        }
        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {
            var properties = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var relevantProps = new List<ReportDynamicTableHeader>();
            var dataListList = dataList.ToList();

            container.Table(table =>
            {
                // === Define Columns ===
                table.ColumnsDefinition(columns =>
                {
                    relevantProps.Add(new ReportDynamicTableHeader
                    {
                        ShiftId = 0,
                        ShiftName = "Date"

                    });
                    relevantProps.Add(new ReportDynamicTableHeader
                    {
                        ShiftId = 0,
                        ShiftName = "Day"

                    });
                    foreach (var prop in _tableHeader)
                    {
                        relevantProps.Add(prop);
                    }

                    foreach (var prop in relevantProps)
                    {
                        columns.RelativeColumn(1);
                    }
                });

                table.Header(header =>
                {
                    header.Cell()
                          .Element(CellStyleCenter)
                          .Text("Date")
                          .SemiBold()
                          .FontSize(9);
                    header.Cell()
                          .Element(CellStyleCenter)
                          .Text("Day")
                          .SemiBold()
                          .FontSize(9);

                    foreach (var prop in _tableHeader)
                    {
                        header.Cell()
                              .Element(CellStyleCenter)
                              //.Text($"{prop.ShiftName}\n({prop.StartTime}-{prop.EndTime})")
                              .Text(text =>
                              {
                                  text.Span($"{prop.ShiftName}\n").SemiBold().FontSize(9);
                                  text.Line($"{prop.StartTime}-{prop.EndTime}").FontSize(7).FontFamily("Courier New");
                              });
                    }
                });


                // === Body Rows ===
                RenderEmployeeRosterRows(table, dataListList.Cast<EmployeeWiseRosterGridModel>(), relevantProps);

                // === Helpers ===
                static IContainer CellStyleCenter(IContainer container) =>
                    container.Border(1)
                        .BorderColor(Colors.Grey.Lighten1)
                        .Background(Colors.Cyan.Lighten2)
                        .Padding(2)
                        .AlignMiddle()
                        .AlignCenter();
            });
        }
        private void RenderEmployeeRosterRows(
        TableDescriptor table,
        IEnumerable<EmployeeWiseRosterGridModel> items,
        ICollection<ReportDynamicTableHeader> headers)
        {
            foreach (var item in items)
            {
                foreach (var header in headers)
                {
                    if (header.ShiftId == 0 && header.ShiftName == "Date")
                    {
                        table.Cell().Element(e => CellStyleCenter(e))
                            .Text(item.Date ?? "")
                            .FontSize(9)
                            .FontFamily("Courier New");
                    }
                    else if (header.ShiftId == 0 && header.ShiftName == "Day")
                    {
                        table.Cell().Element(e => CellStyleCenter(e))
                            .Text(item.Day ?? "")
                            .FontSize(9)
                            .FontFamily("Courier New");
                    }
                    else
                    {
                        if (item.ShiftAttendanceMap.TryGetValue(header.ShiftId, out var shifts))
                        {
                            table.Cell().Element(e => CellStyleCenter(e))
                                .Text(text =>
                                {
                                    foreach (var shift in shifts)
                                    {
                                        if (shift.IsAssign)
                                        {
                                            // Assigned badge
                                            text.Span(" Assigned ")
                                                .FontSize(9)
                                                .FontColor(Colors.White)
                                                .BackgroundColor(Colors.Green.Medium);

                                            text.Line(""); // new line

                                            // Attendance logic
                                            if (!string.IsNullOrEmpty(shift.CheckInTime) && !string.IsNullOrEmpty(shift.CheckOutTime))
                                            {
                                                text.Line($"{shift.CheckInTime} - {shift.CheckOutTime}")
                                                    .FontSize(9).FontFamily("Courier New");
                                            }
                                            else if (!string.IsNullOrEmpty(shift.CheckInTime) && string.IsNullOrEmpty(shift.CheckOutTime))
                                            {
                                                text.Span($"{shift.CheckInTime} - ").FontSize(8);
                                                text.Span("missing").FontSize(9).FontColor(Colors.Red.Medium)
                                                .FontFamily("Courier New");
                                            }
                                            else if (string.IsNullOrEmpty(shift.CheckInTime) && !string.IsNullOrEmpty(shift.CheckOutTime))
                                            {
                                                text.Span("missing").FontSize(8).FontColor(Colors.Red.Medium);
                                                text.Span($" - {shift.CheckOutTime}").FontSize(9)
                                                .FontFamily("Courier New"); 
                                            }
                                            else
                                            {
                                                text.Line("(No attendance recorded)")
                                                    .FontSize(9)
                                                    .FontColor(Colors.Red.Medium)
                                                    .FontFamily("Courier New");
                                            }
                                        }
                                        else
                                        {
                                            text.Line("-").FontSize(9);
                                        }
                                    }
                                });
                                
                                
                        }
                        else
                        {
                            // No data for this shift
                            table.Cell().Element(e => CellStyleCenter(e))
                                .Text("-")
                                .FontSize(9)
                                .FontFamily("Courier New");
                        }
                    }
                }
            }

            // === Helpers ===
            static IContainer CellStyleCenter(IContainer container) =>
                    container.Border(1)
                        .BorderColor(Colors.Grey.Lighten1)
                        .Padding(2)
                        .AlignMiddle()
                        .AlignCenter();
        }

    }
}

