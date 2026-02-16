
namespace LCManagement.Shared.ReportHelpers
{
    public class LedgerSummaryExcelService<T, F> : BaseExcelService<T, F> where F : IFilterItem
    {
        public override void ComposeTable(ICollection<T> dataList)
        {
            // Render ledger data
            foreach (var ledger in dataList)
            {
                RenderLedgerNodeExcel(ledger, 0);
            }
        }

        private void RenderLedgerNodeExcel(T ledger, int level)
        {
            var indent = new string(' ', level * 4);
            var prefix = level == 0 ? "" : "├── ";

            var properties = typeof(T).GetProperties();
            var accountNameProp = properties.FirstOrDefault(p => p.Name == "ChartOfAccountName");
            var debitProp = properties.FirstOrDefault(p => p.Name == "TotalDebit");
            var creditProp = properties.FirstOrDefault(p => p.Name == "TotalCredit");
            var balanceProp = properties.FirstOrDefault(p => p.Name == "FinalBalance");
            var childrenProp = properties.FirstOrDefault(p => p.Name == "Children");
            var previousProp = properties.FirstOrDefault(p => p.Name == "PreviousDr");
            var journalEntriesProp = properties.FirstOrDefault(p => p.Name == "JournalEntries");

            var accountName = $"{indent}{prefix}{accountNameProp?.GetValue(ledger)}";
            var debitValue = (decimal?)debitProp?.GetValue(ledger) ?? 0m;
            var creditValue = (decimal?)creditProp?.GetValue(ledger) ?? 0m;
            var balanceValue = (decimal?)balanceProp?.GetValue(ledger) ?? 0m;
            var previousValue = (decimal?)previousProp?.GetValue(ledger) ?? 0m;

            // Main account row
            ws.Cell(row, 1).Value = $"Account Name : {accountName}";

            // Format balance with Dr/Cr notation
            if (balanceValue > 0)
                ws.Cell(row, 3).Value = $"Balance : {Math.Abs(balanceValue):N2} (Dr)";
            else if (balanceValue < 0)
                ws.Cell(row, 3).Value = $"Balance : {Math.Abs(balanceValue):N2} (Cr)";
            else
                ws.Cell(row, 3).Value = "Balance :  0.00";

            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Range(row, 2, row, 3).Style.NumberFormat.Format = "#,##0.00";

            row++;

            ws.Cell(row, 1).Value = $"Debit  : {Math.Abs(debitValue)}";
            ws.Cell(row, 3).Value = $"Credit  : {Math.Abs(creditValue)}";


            // Style the row
            ws.Range(row, 1, row, 3).Style.NumberFormat.Format = "#,##0.00";

            row++;

            // Add previous balance if exists
            if (previousValue != 0)
            {
                ws.Cell(row, 1).Value = $"{indent}    Previous Balance";
                ws.Cell(row, 1).Style.Font.Italic = true;
                ws.Cell(row, 1).Style.Font.FontColor = XLColor.Blue;

                if (previousValue > 0)
                    ws.Cell(row, 4).Value = $"{previousValue:N2} (Dr)";
                else
                    ws.Cell(row, 4).Value = $"{Math.Abs(previousValue):N2} (Cr)";

                ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(row, 4).Style.Font.FontColor = XLColor.Blue;
                row++;
            }

            // Add journal entries if available
            var journalEntries = journalEntriesProp?.GetValue(ledger) as IEnumerable<object>;
            if (journalEntries != null && journalEntries.Any())
            {
                ComposeJournalEntriesExcel(journalEntries, level);
            }

            // Render children recursively
            var children = childrenProp?.GetValue(ledger) as ICollection<T>;
            if (children != null)
            {
                foreach (var child in children)
                {
                    RenderLedgerNodeExcel(child, level + 1);
                }
            }
        }

        private void ComposeJournalEntriesExcel(IEnumerable<object> journalEntries, int level)
        {

            ws.Cell(row, 1).Value = $"Type";
            ws.Cell(row, 2).Value = "Date";
            ws.Cell(row, 3).Value = "No.";
            ws.Cell(row, 4).Value = "Debit";
            ws.Cell(row, 5).Value = "Credit";
            ws.Cell(row, 6).Value = "Balance";

            var subHeaderRange = ws.Range(row, 1, row, 6);
            subHeaderRange.Style.Font.Bold = true;
            subHeaderRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range(row, 4, row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            row++;

            foreach (var entry in journalEntries)
            {
                var entryType = entry.GetType();
                var type = entryType.GetProperty("JournalType")?.GetValue(entry)?.ToString() ?? "";
                var date = entryType.GetProperty("Date")?.GetValue(entry) as DateTime? ?? DateTime.MinValue;
                var journalNo = entryType.GetProperty("JournalNumber")?.GetValue(entry)?.ToString() ?? "";
                var debit = entryType.GetProperty("DebitAmount")?.GetValue(entry) as decimal? ?? 0m;
                var credit = entryType.GetProperty("CreditAmount")?.GetValue(entry) as decimal? ?? 0m;
                var balanceValue = entryType.GetProperty("Balance")?.GetValue(entry) as decimal? ?? 0m;

                ws.Cell(row, 1).Value = $"{type}";
                ws.Cell(row, 2).Value = date.ToString("dd/MM/yyyy");
                ws.Cell(row, 3).Value = journalNo;
                ws.Cell(row, 4).Value = Math.Abs(debit);
                ws.Cell(row, 5).Value = Math.Abs(credit);

                // Format balance
                if (balanceValue > 0)
                    ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Dr)";
                else if (balanceValue < 0)
                    ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Cr)";
                else
                    ws.Cell(row, 6).Value = "0.00";

                // Style journal entry rows
                ws.Range(row, 4, row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Range(row, 4, row, 5).Style.NumberFormat.Format = "#,##0.00";
                ws.Range(row, 1, row, 6).Style.Font.FontSize = 9;

                row++;
            }

            // Add separator line
            row++;
        }
    }
}