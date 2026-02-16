namespace LCManagement.Shared.ReportHelpers
{
    public class GeneralLedgerExcelService<T, F> : BaseExcelService<T, F> where F : IFilterItem
    {
        private bool _printWithJournal;

        public GeneralLedgerExcelService(bool printWithJournal = false)
        {
            _printWithJournal = printWithJournal;
        }

        public override void ComposeTable(ICollection<T> dataList)
        {
            // Headers
            ws.Cell(row, 1).Value = "Type";
            ws.Cell(row, 2).Value = "Date";
            ws.Cell(row, 3).Value = "No.";
            ws.Cell(row, 4).Value = "Debit";
            ws.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right; 
            ws.Cell(row, 5).Value = "Credit";
            ws.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            ws.Cell(row, 6).Value = "Balance";
            ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;


            var headerRange = ws.Range(row, 1, row, 6);
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;
            ws.Range(row, 4, row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            row++;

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
            var previous = properties.FirstOrDefault(p => p.Name == "PreviousDr");
            var journalEntriesProp = properties.FirstOrDefault(p => p.Name == "JournalEntries");
            
            var previousValue = (decimal?)previous?.GetValue(ledger) ?? 0m;
            var debitValue = (decimal?)debitProp?.GetValue(ledger) ?? 0m;
            var creditValue = (decimal?)creditProp?.GetValue(ledger) ?? 0m;
            var balanceValue = (decimal?)balanceProp?.GetValue(ledger) ?? 0m;
            
            ws.Cell(row, 1).Value = $"{indent}{prefix}{accountNameProp?.GetValue(ledger)}";
            ws.Cell(row, 2).Value = "";
            ws.Cell(row, 3).Value = "";
            ws.Cell(row, 4).Value = Math.Abs(debitValue);
            ws.Cell(row, 5).Value = Math.Abs(creditValue);
            
            // Format balance with Dr/Cr notation
            if (balanceValue > 0)
            {
                ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Dr)";
                ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            else if (balanceValue < 0)
            {
                ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Dr)";
                ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }
            else
            {
                ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2}";
                ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
            }


            // Format numbers
            ws.Cell(row, 2).Style.NumberFormat.Format = "#,##0.00";
            ws.Cell(row, 3).Style.NumberFormat.Format = "#,##0.00";
            
            row++;

            if (previousValue != 0)
            {
                ws.Cell(row, 5).Value = "Previous";
                ws.Cell(row, 5).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                ws.Cell(row, 5).Style.Font.FontColor = XLColor.Blue;
                if (previousValue > 0)
                {
                    ws.Cell(row, 6).Value = $"{previousValue.ToString()}(Dr)";

                }
                else
                {
                    ws.Cell(row, 6).Value = $"{previousValue.ToString()}(Cr)";

                }
                ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                row++;
            }


            // Add journal entries if enabled
            var journalEntries = journalEntriesProp?.GetValue(ledger) as IEnumerable<object>;
            if (_printWithJournal && journalEntries != null && journalEntries.Any())
            {
                ComposeJournalEntriesExcel(journalEntries);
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

        private void ComposeJournalEntriesExcel(IEnumerable<object> journalEntries)
        {
            foreach (var entry in journalEntries)
            {
                var entryType = entry.GetType();
                var type = entryType.GetProperty("JournalType")?.GetValue(entry)?.ToString() ?? "";
                var date = entryType.GetProperty("Date")?.GetValue(entry) as DateTime? ?? DateTime.MinValue;
                var journalNo = entryType.GetProperty("JournalNumber")?.GetValue(entry)?.ToString() ?? "";
                var debit = entryType.GetProperty("DebitAmount")?.GetValue(entry) as decimal? ?? 0m;
                var credit = entryType.GetProperty("CreditAmount")?.GetValue(entry) as decimal? ?? 0m;
                var balanceValue = entryType.GetProperty("Balance")?.GetValue(entry) as decimal? ?? 0m;

                ws.Cell(row, 1).Value = $"    {type}";
                ws.Cell(row, 2).Value = date.ToString("dd/MM/yyyy");
                ws.Cell(row, 3).Value = journalNo;
                ws.Cell(row, 4).Value = Math.Abs(debit);
                ws.Cell(row, 5).Value = Math.Abs(credit);
                if (balanceValue > 0)
                {
                    ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Dr)";
                    ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                else if (balanceValue < 0)
                {
                    ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2} (Dr)";
                    ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }
                else
                {
                    ws.Cell(row, 6).Value = $"{Math.Abs(balanceValue):N2}";
                    ws.Cell(row, 6).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                }

                // Format journal entry cells
                ws.Cell(row, 4).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 5).Style.NumberFormat.Format = "#,##0.00";
                ws.Cell(row, 6).Style.NumberFormat.Format = "#,##0.00";
                
                row++;
            }
        }
    }
}
