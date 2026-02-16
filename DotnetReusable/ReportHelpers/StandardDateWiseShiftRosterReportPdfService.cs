namespace LCManagement.Shared.ReportHelpers
{
    public class StandardDateWiseShiftRosterReportPdfService<T, F, TH> : BasePDFService<T, F> where F : IFilterItem
    {
        private readonly TH _tableHeaderInfo;
        public StandardDateWiseShiftRosterReportPdfService(TH tableHeaderInfo)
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
                    // Define outer table structure: 3 columns
                    columns.ConstantColumn(100);
                    columns.ConstantColumn(150);
                    columns.RelativeColumn();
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
                RenderShiftEmployeeRosterRows(table, dataList.Cast<ShiftWiseRosterGridModel>());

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
        private void RenderShiftEmployeeRosterRows(
        TableDescriptor table,
        IEnumerable<ShiftWiseRosterGridModel> items)
        {
            foreach (var item in items)
            {
                if (item.DepartmentGridModels == null || !item.DepartmentGridModels.Any())
                {
                    // === No departments → show message ===
                    table.Cell().Element(CellStyleCenter).Text(item.Date);
                    table.Cell().ColumnSpan(2).Element(CellStyleCenter).Text("No roster duty assigned");
                }
                else
                {
                    for (int d = 0; d < item.DepartmentGridModels.Count; d++)
                    {
                        var dept = item.DepartmentGridModels.ToArray()[d];

                        // === Date column (only first department row) ===
                        if (d == 0)
                            table.Cell().Element(CellStyleCenter).Text(item.Date);
                        else
                            table.Cell().Element(CellStyleCenter).Text(""); // blank cell

                        // === Department column ===
                        table.Cell().Element(CellStyleCenter).Text(dept.DepartmentName);

                        // === Assigned Employees column ===
                        var employeeCell = table.Cell().Element(CellStyleCenter);

                        if (dept.AttendanceGridModels != null && dept.AttendanceGridModels.Any())
                        {
                            // Nested table for employees
                            employeeCell.Table(inner =>
                            {
                                inner.ColumnsDefinition(cols =>
                                {
                                    cols.RelativeColumn();    // Name
                                    cols.RelativeColumn();    // Designation
                                    cols.ConstantColumn(60);  // In Time
                                    cols.ConstantColumn(60);  // Out Time
                                    cols.ConstantColumn(80);  // Status
                                });

                                // Header row
                                inner.Cell().Element(CellStyleHeader).Text("Name");
                                inner.Cell().Element(CellStyleHeader).Text("Designation");
                                inner.Cell().Element(CellStyleHeader).AlignCenter().Text("In Time");
                                inner.Cell().Element(CellStyleHeader).AlignCenter().Text("Out Time");
                                inner.Cell().Element(CellStyleHeader).AlignCenter().Text("Status");

                                foreach (var att in dept.AttendanceGridModels)
                                {
                                    inner.Cell().Element(CellStyleCenter).Text(att.EmployeeName);
                                    inner.Cell().Element(CellStyleCenter).Text(att.DesignationName);
                                    inner.Cell().Element(CellStyleCenter).Text(att.InTime ?? "");
                                    inner.Cell().Element(CellStyleCenter).Text(att.OutTime ?? "");

                                    // Status with color
                                    inner.Cell().Element(CellStyleCenter).Text(text =>
                                    {
                                        var color = att.Status switch
                                        {
                                            "Present" => Colors.Green.Medium,
                                            "Absent" => Colors.Red.Medium,
                                            "Weekend" => Colors.Blue.Medium,
                                            "Holiday" => Colors.Pink.Medium,
                                            "Late" => Colors.Purple.Medium,
                                            _ => Colors.Grey.Darken2
                                        };
                                        text.Span(att.Status ?? "").FontColor(color);
                                    });
                                }
                            });
                        }
                        else
                        {
                            employeeCell.Text("No Employees Assigned");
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

            static IContainer CellStyleHeader(IContainer container) =>
                container.Border(1)
                    .BorderColor(Colors.Grey.Lighten1)
                    .Background(Colors.Cyan.Lighten2)
                    .Padding(2)
                    .AlignMiddle()
                    .AlignCenter();
        }


    }
}
