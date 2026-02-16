namespace LCManagement.Shared.ReportHelpers
{
    public class GeneralLedgerPdfService<T, F> : BasePDFService<T, F> where F : IFilterItem
    {

        private bool _printWithJournal;


        public GeneralLedgerPdfService(bool printWithJournal=false)
        {
            _printWithJournal = printWithJournal;
        }

        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {
            container.Column(column =>
            {
                // Add table headers
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3); // Account Name
                        columns.RelativeColumn(1); // Debit
                        columns.RelativeColumn(1); // Credit
                        columns.RelativeColumn(1); // Balance
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyleHeader).Text("Type").SemiBold().FontSize(9);
                        header.Cell().Element(CellStyleHeader).Text("Debit").SemiBold().FontSize(9).AlignRight();
                        header.Cell().Element(CellStyleHeader).Text("Credit").SemiBold().FontSize(9).AlignRight();
                        header.Cell().Element(CellStyleHeader).Text("Balance").SemiBold().FontSize(9).AlignRight();
                    });
                });

                // Render ledger data
                foreach (var ledger in dataList)
                {
                    RenderLedgerNode(column, ledger, 0);
                }
            });
        }

        private void RenderLedgerNode(ColumnDescriptor column, T ledger, int level)
        {
            var indent = new string(' ', level * 4);
            var prefix = level == 0 ? "" : "├── ";
            
            var properties = typeof(T).GetProperties();
            var accountNameProp = properties.FirstOrDefault(p => p.Name == "ChartOfAccountName");
            var debitProp = properties.FirstOrDefault(p => p.Name == "TotalDebit");
            var creditProp = properties.FirstOrDefault(p => p.Name == "TotalCredit");
            var balanceProp = properties.FirstOrDefault(p => p.Name == "FinalBalance");
            var childrenProp = properties.FirstOrDefault(p => p.Name == "Children");
            var journalEntriesProp = properties.FirstOrDefault(p => p.Name == "JournalEntries");
            var previous = properties.FirstOrDefault(p => p.Name == "PreviousDr");
            
            // Render current account
            column.Item().Table(table =>
            {
                table.ColumnsDefinition(columns =>
                {
                    columns.RelativeColumn(3); // Account Name
                    columns.RelativeColumn(1); // Debit
                    columns.RelativeColumn(1); // Credit
                    columns.RelativeColumn(1); // Balance
                });

                var debitValue = (decimal?)debitProp?.GetValue(ledger) ?? 0m;
                var creditValue = (decimal?)creditProp?.GetValue(ledger) ?? 0m;
                var balanceValue = (decimal?)balanceProp?.GetValue(ledger) ?? 0m;

                table.Cell().Element(CellStyle).Text($"{indent}{prefix}{accountNameProp?.GetValue(ledger)}").FontSize(8);
                table.Cell().Element(CellStyle).Text(Math.Abs(debitValue).ToString("N2")).FontSize(8).AlignRight();
                table.Cell().Element(CellStyle).Text(Math.Abs(creditValue).ToString("N2")).FontSize(8).AlignRight();
                if (balanceValue > 0)
                {
                    table.Cell().Element(CellStyle)
                        .Text($"{Math.Abs(balanceValue):N2} (Dr)")
                        .FontSize(8)
                        .AlignRight();
                }
                else if (balanceValue < 0)
                {
                    table.Cell().Element(CellStyle)
                        .Text($"{Math.Abs(balanceValue):N2} (Cr)")
                        .FontSize(8)
                        .AlignRight();
                }
                else
                {
                    table.Cell().Element(CellStyle)
                        .Text("0.00")
                        .FontSize(8)
                        .AlignRight();
                }

            });

            // Add Previous balance if exists
            var previousValue = (decimal?)previous?.GetValue(ledger) ?? 0m;
            if (previousValue != 0)
            {
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Cell().Element(CellStyle).Text("");
                    table.Cell().Element(CellStyle).Text("");
                    table.Cell().Element(CellStyle).Text("Previous").FontSize(8).FontColor(Colors.Blue.Darken1).AlignRight();
                    
                    if (previousValue > 0)
                    {
                        table.Cell().Element(CellStyle).Text($"{previousValue:N2} (Dr)").FontSize(8).AlignRight();
                    }
                    else
                    {
                        table.Cell().Element(CellStyle).Text($"{Math.Abs(previousValue):N2} (Cr)").FontSize(8).AlignRight();
                    }
                });
            }

            // Print journal entries if enabled and available
            var journalEntries = journalEntriesProp?.GetValue(ledger) as IEnumerable<object>;
            if (_printWithJournal && journalEntries != null && journalEntries.Any())
            {
                ComposeJournalEntriesTable(column, journalEntries);
            }


            // Render children recursively
            var children = childrenProp?.GetValue(ledger) as ICollection<T>;
            if (children != null)
            {
                foreach (var child in children)
                {
                    RenderLedgerNode(column, child, level + 1);
                }
            }
        }

        private static IContainer CellStyle(IContainer container) =>
            container.Border(1).BorderColor(Colors.Grey.Lighten1).Padding(3);

        private static IContainer CellStyleHeader(IContainer container) =>
            container.Border(1).BorderColor(Colors.Grey.Lighten1).Padding(3)
                     .Background(Colors.Grey.Lighten3);

        public void ComposeJournalEntriesTable(ColumnDescriptor column, IEnumerable<object> journalEntries)
        {
            column.Item().PaddingLeft(20).Column(innerColumn =>
            {
                innerColumn.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn((float)0.78); 
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });


                    foreach (var entry in journalEntries)
                    {
                        var entryType = entry.GetType();
                        var Type = entryType.GetProperty("JournalType")?.GetValue(entry)?.ToString() ?? "";
                        var date = entryType.GetProperty("Date")?.GetValue(entry) as DateTime? ?? DateTime.MinValue;
                        var journalNo = entryType.GetProperty("JournalNumber")?.GetValue(entry)?.ToString() ?? "";
                        var debit = entryType.GetProperty("DebitAmount")?.GetValue(entry) as decimal? ?? 0m;
                        var credit = entryType.GetProperty("CreditAmount")?.GetValue(entry) as decimal? ?? 0m;
                        var balanceValue = entryType.GetProperty("Balance")?.GetValue(entry) as decimal? ?? 0m;


                        table.Cell().Element(CellStyle).Text(Type).FontSize(7);
                        table.Cell().Element(CellStyle).Text(date.ToString("dd/MM/yyyy")).FontSize(7);
                        table.Cell().Element(CellStyle).Text(journalNo).FontSize(7);
                        table.Cell().Element(CellStyle).Text(debit.ToString("N2")).FontSize(7).AlignRight();
                        table.Cell().Element(CellStyle).Text(credit.ToString("N2")).FontSize(7).AlignRight();
                        if (balanceValue > 0)
                        {
                            table.Cell().Element(CellStyle)
                                .Text($"{Math.Abs(balanceValue):N2} (Dr)")
                                .FontSize(8)
                                .AlignRight();
                        }
                        else if (balanceValue < 0)
                        {
                            table.Cell().Element(CellStyle)
                                .Text($"{Math.Abs(balanceValue):N2} (Cr)")
                                .FontSize(8)
                                .AlignRight();
                        }
                        else
                        {
                            table.Cell().Element(CellStyle)
                                .Text("0.00")
                                .FontSize(8)
                                .AlignRight();
                        }
                    }
                });
            });
        }
    }
}
