namespace LCManagement.Shared.ReportHelpers
{
    public class VendorAPAgingDetailPdfService<T, F> :  BasePDFService<T, F> where F : IFilterItem
    {
        private readonly string _viewMode;
        private readonly bool _needCalculation;

        public VendorAPAgingDetailPdfService(string viewMode = "grouped", bool needCalculation = false)
        {
            _viewMode = viewMode;
            _needCalculation = needCalculation;
        }

        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {
            if (_viewMode == "flat")
            {
                ComposeFlatView(container, dataList);
            }
            else
            {
                ComposeGroupedView(container, dataList);
            }
        }

        private void ComposeFlatView(IContainer container, ICollection<T> dataList)
        {
            container.Column(column =>
            {
                var agingGroups = new Dictionary<string, List<T>>();
                
                foreach (var item in dataList)
                {
                    var agingPeriod = (int)item.GetType().GetProperty("AgingPeriod")?.GetValue(item);
                    string periodName = GetPeriodName(agingPeriod);
                    
                    if (!agingGroups.ContainsKey(periodName))
                        agingGroups[periodName] = new List<T>();
                    
                    agingGroups[periodName].Add(item);
                }

                // Render each aging period
                var orderedGroups = agingGroups.OrderBy(g => GetPeriodOrder(g.Key));
                foreach (var group in orderedGroups)
                {
                    if (group.Value.Any())
                    {
                        RenderAgingPeriodSection(column, group.Key, group.Value, true);
                    }
                }
            });
        }

        private void ComposeGroupedView(IContainer container, ICollection<T> dataList)
        {
            container.Column(column =>
            {
                // Group by vendor first
                var vendorGroups = dataList.GroupBy(x => x.GetType().GetProperty("VendorName")?.GetValue(x)?.ToString());

                foreach (var vendorGroup in vendorGroups.OrderBy(g => g.Key))
                {
                    // Vendor header
                    column.Item().PaddingTop(10).Background(Colors.Grey.Lighten1)
                          .Text(vendorGroup.Key).FontSize(12).Bold();

                    // Group vendor's bills by aging periods
                    var agingGroups = new Dictionary<string, List<T>>();
                    
                    foreach (var item in vendorGroup)
                    {
                        var agingPeriod = (int)item.GetType().GetProperty("AgingPeriod")?.GetValue(item);
                        string periodName = GetPeriodName(agingPeriod);
                        
                        if (!agingGroups.ContainsKey(periodName))
                            agingGroups[periodName] = new List<T>();
                        
                        agingGroups[periodName].Add(item);
                    }

                    // Render aging periods for this vendor
                    var orderedGroups = agingGroups.OrderBy(g => GetPeriodOrder(g.Key));
                    foreach (var group in orderedGroups)
                    {
                        if (group.Value.Any())
                        {
                            RenderAgingPeriodSection(column, group.Key, group.Value, false);
                        }
                    }
                }
            });
        }

        private void RenderAgingPeriodSection(ColumnDescriptor column, string periodName, List<T> items, bool includeVendorColumn)
        {
            // Period header
            column.Item().PaddingTop(5).Background(Colors.Grey.Lighten4)
                  .Text(periodName).FontSize(10).Bold();

            // Table
            column.Item().Table(table =>
            {
                // Define columns
                if (includeVendorColumn)
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Type
                        columns.RelativeColumn(2); // Bill No
                        columns.RelativeColumn(2); // Vendor
                        columns.RelativeColumn(2); // Bill Date
                        columns.RelativeColumn(2); // Due Date
                        columns.RelativeColumn(1); // Aging Period
                        columns.RelativeColumn(1.5f); // Debit
                        columns.RelativeColumn(1.5f); // Credit
                        columns.RelativeColumn(1.5f); // Balance
                    });

                    // Headers
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Type").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Bill No").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Vendor").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Bill Date").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Due Date").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Aging Period").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Debit").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Credit").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Balance").FontSize(8).Bold();
                    });
                }
                else
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Type
                        columns.RelativeColumn(2); // Bill No
                        columns.RelativeColumn(2); // Bill Date
                        columns.RelativeColumn(2); // Due Date
                        columns.RelativeColumn(1); // Aging Period
                        columns.RelativeColumn(1.5f); // Debit
                        columns.RelativeColumn(1.5f); // Credit
                        columns.RelativeColumn(1.5f); // Balance
                    });

                    // Headers
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Type").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Bill No").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Bill Date").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Due Date").FontSize(8).Bold();
                        header.Cell().Element(CellStyle).Text("Aging Period").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Debit").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Credit").FontSize(8).Bold();
                        header.Cell().Element(CellStyleRight).Text("Balance").FontSize(8).Bold();
                    });
                }

                // Data rows
                decimal totalBalance = 0;
                foreach (var item in items)
                {
                    var balance = (decimal)item.GetType().GetProperty("Balance")?.GetValue(item);
                    totalBalance += balance;

                    table.Cell().Element(CellStyle).Text(item.GetType().GetProperty("Type")?.GetValue(item)?.ToString()).FontSize(8);
                    table.Cell().Element(CellStyle).Text(item.GetType().GetProperty("BillNo")?.GetValue(item)?.ToString()).FontSize(8);
                    
                    if (includeVendorColumn)
                    {
                        table.Cell().Element(CellStyle).Text(item.GetType().GetProperty("VendorName")?.GetValue(item)?.ToString()).FontSize(8);
                    }
                    
                    table.Cell().Element(CellStyle).Text(((DateTime)item.GetType().GetProperty("BillDate")?.GetValue(item)).ToString("dd MMM, yyyy")).FontSize(8);
                    table.Cell().Element(CellStyle).Text(((DateTime)item.GetType().GetProperty("DueDate")?.GetValue(item)).ToString("dd MMM, yyyy")).FontSize(8);
                    table.Cell().Element(CellStyle).Text(item.GetType().GetProperty("AgingPeriod")?.GetValue(item)?.ToString()).FontSize(8);
                    table.Cell().Element(CellStyleRight).Text(((decimal)item.GetType().GetProperty("Debit")?.GetValue(item)).ToString("N2")).FontSize(8);
                    table.Cell().Element(CellStyleRight).Text(((decimal)item.GetType().GetProperty("Credit")?.GetValue(item)).ToString("N2")).FontSize(8);
                    table.Cell().Element(CellStyleRight).Text(balance.ToString("N2")).FontSize(8);
                }

                // Total row
                int totalCols = includeVendorColumn ? 8 : 7;
                table.Cell().ColumnSpan((uint)totalCols).Element(CellStyle).Text("Total").FontSize(8).Bold();
                table.Cell().Element(CellStyleRight).Text(totalBalance.ToString("N2")).FontSize(8).Bold();
            });
        }

        private string GetPeriodName(int agingPeriod)
        {
            return agingPeriod switch
            {
                <= 0 => "Current",
                <= 30 => "Days 1 To 30",
                <= 60 => "Days 31 To 60", 
                <= 90 => "Days 61 To 90",
                _ => "Over 90 Days"
            };
        }

        private int GetPeriodOrder(string periodName)
        {
            return periodName switch
            {
                "Current" => 1,
                "Days 1 To 30" => 2,
                "Days 31 To 60" => 3,
                "Days 61 To 90" => 4,
                "Over 90 Days" => 5,
                _ => 6
            };
        }

        private static IContainer CellStyle(IContainer container) =>
            container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Padding(5)
                .AlignMiddle()
                .AlignLeft();

        private static IContainer CellStyleRight(IContainer container) =>
            container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten1)
                .Padding(5)
                .AlignMiddle()
                .AlignRight();
    }
}
