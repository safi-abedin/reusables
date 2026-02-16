namespace LCManagement.Shared.ReportHelpers
{
    public class VendorAPAgingDetailExcelService<T, F> : BaseExcelService<T, F> where F : IFilterItem
    {
        private readonly string _viewMode;
        private readonly bool _needCalculation;

        public VendorAPAgingDetailExcelService(string viewMode = "grouped", bool needCalculation = false)
        {
            _viewMode = viewMode;
            _needCalculation = needCalculation;
        }

        public override void ComposeTable(ICollection<T> dataList)
        {
            if (_viewMode == "flat")
            {
                ComposeFlatView(dataList);
            }
            else
            {
                ComposeGroupedView(dataList);
            }
        }

        private void ComposeFlatView(ICollection<T> dataList)
        {
            // Group by aging periods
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
                    RenderAgingPeriodSection(group.Key, group.Value, true);
                }
            }
        }

        private void ComposeGroupedView(ICollection<T> dataList)
        {
            // Group by vendor first
            var vendorGroups = dataList.GroupBy(x => x.GetType().GetProperty("VendorName")?.GetValue(x)?.ToString());

            foreach (var vendorGroup in vendorGroups.OrderBy(g => g.Key))
            {
                // Vendor header
                ws.Cell(row, 1).Value = vendorGroup.Key;
                ws.Range(row, 1, row, 8).Merge().Style.Font.Bold = true;
                ws.Range(row, 1, row, 8).Style.Fill.BackgroundColor = XLColor.Gray;
                ws.Range(row, 1, row, 8).Style.Font.FontColor = XLColor.White;
                row++;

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
                        RenderAgingPeriodSection(group.Key, group.Value, false);
                    }
                }
                row++; // Space between vendors
            }
        }

        private void RenderAgingPeriodSection(string periodName, List<T> items, bool includeVendorColumn)
        {
            // Period header
            ws.Cell(row, 1).Value = periodName;
            int colCount = includeVendorColumn ? 9 : 8;
            ws.Range(row, 1, row, colCount).Merge().Style.Font.Bold = true;
            ws.Range(row, 1, row, colCount).Style.Fill.BackgroundColor = XLColor.LightGray;
            row++;

            // Column headers
            int col = 1;
            ws.Cell(row, col++).Value = "Type";
            ws.Cell(row, col++).Value = "Bill No";
            if (includeVendorColumn)
                ws.Cell(row, col++).Value = "Vendor";
            ws.Cell(row, col++).Value = "Bill Date";
            ws.Cell(row, col++).Value = "Due Date";
            ws.Cell(row, col++).Value = "Aging Period";
            ws.Cell(row, col++).Value = "Debit";
            ws.Cell(row, col++).Value = "Credit";
            ws.Cell(row, col++).Value = "Balance";

            // Style headers
            ws.Range(row, 1, row, colCount).Style.Font.Bold = true;
            ws.Range(row, colCount - 2, row, colCount).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            row++;

            // Data rows
            decimal totalBalance = 0;
            foreach (var item in items)
            {
                col = 1;
                var balance = (decimal)item.GetType().GetProperty("Balance")?.GetValue(item);
                totalBalance += balance;

                ws.Cell(row, col++).Value = item.GetType().GetProperty("Type")?.GetValue(item)?.ToString();
                ws.Cell(row, col++).Value = item.GetType().GetProperty("BillNo")?.GetValue(item)?.ToString();
                
                if (includeVendorColumn)
                    ws.Cell(row, col++).Value = item.GetType().GetProperty("VendorName")?.GetValue(item)?.ToString();
                
                ws.Cell(row, col++).Value = ((DateTime)item.GetType().GetProperty("BillDate")?.GetValue(item)).ToString("dd MMM, yyyy");
                ws.Cell(row, col++).Value = ((DateTime)item.GetType().GetProperty("DueDate")?.GetValue(item)).ToString("dd MMM, yyyy");
                ws.Cell(row, col++).Value = (int)(item.GetType().GetProperty("AgingPeriod")?.GetValue(item));
                ws.Cell(row, col++).Value = (decimal)item.GetType().GetProperty("Debit")?.GetValue(item);
                ws.Cell(row, col++).Value = (decimal)item.GetType().GetProperty("Credit")?.GetValue(item);
                ws.Cell(row, col++).Value = balance;

                // Right align numeric columns
                ws.Range(row, colCount - 2, row, colCount).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                row++;
            }

            // Total row
            col = includeVendorColumn ? colCount - 1 : colCount - 1;
            ws.Cell(row, col).Value = "Total";
            ws.Cell(row, col).Style.Font.Bold = true;
            ws.Cell(row, colCount).Value = totalBalance;
            ws.Cell(row, colCount).Style.Font.Bold = true;
            ws.Cell(row, colCount).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            row += 2; // Space after section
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
    }
}