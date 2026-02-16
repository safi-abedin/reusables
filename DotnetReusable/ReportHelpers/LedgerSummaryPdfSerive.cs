namespace LCManagement.Shared.ReportHelpers
{
    public class LedgerSummaryPdfSerive<T, F> : BasePDFService<T, F> where F : IFilterItem
    {

        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {
            container.Column(column =>
            {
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

            column.Item().PaddingVertical(6).Background(Colors.Grey.Lighten5).PaddingHorizontal(10).Element(container =>
            {
                var accountName = $"{indent}{prefix}{accountNameProp?.GetValue(ledger)}";
                var debitValue = (decimal?)debitProp?.GetValue(ledger) ?? 0m;
                var creditValue = (decimal?)creditProp?.GetValue(ledger) ?? 0m;
                var balanceValue = (decimal?)balanceProp?.GetValue(ledger) ?? 0m;

                container.Column(col =>
                {
                    // Line 1: Account Name (left) and Balance (right)
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().PaddingBottom(5).Text(text =>
                        {
                            text.Span("Account Name: ").SemiBold().FontSize(10);
                            text.Span(accountName).FontSize(10);
                        });

                        row.ConstantItem(300).AlignLeft().Text(text =>
                        {
                            text.Span("Balance: ").SemiBold().FontSize(10);
                            if (balanceValue > 0)
                                text.Span($"{Math.Abs(balanceValue):N2} (Dr)").FontSize(10);
                            else if (balanceValue < 0)
                                text.Span($"{Math.Abs(balanceValue):N2} (Cr)").FontSize(10);
                            else
                                text.Span("0.00").FontSize(10);
                        });
                    });

                    // Line 2: Debit (left) and Credit (right)
                    col.Item().Row(row =>
                    {
                        row.RelativeItem().PaddingBottom(5).Text(text =>
                        {
                            text.Span("Debit: ").SemiBold().FontSize(9);
                            text.Span($"{Math.Abs(debitValue):N2}").FontSize(9);
                        });

                        row.ConstantItem(300).AlignLeft().Text(text =>
                        {
                            text.Span("Credit: ").SemiBold().FontSize(9);
                            text.Span($"{Math.Abs(creditValue):N2}").FontSize(9);
                        });
                    });

                    // Optional separator
                    col.Item().LineHorizontal(0.5f).LineColor(Colors.Grey.Lighten2);
                });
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
            if (journalEntries != null && journalEntries.Any())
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
            column.Item().PaddingTop(10).Column(innerColumn =>
            {
                innerColumn.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                        columns.RelativeColumn(1);
                    });

                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyleHeader).Text("Type").SemiBold().FontSize(9);
                        header.Cell().Element(CellStyleHeader).Text("Date").SemiBold().FontSize(9);
                        header.Cell().Element(CellStyleHeader).Text("No.").SemiBold().FontSize(9);
                        header.Cell().Element(CellStyleHeader).Text("Debit").SemiBold().FontSize(9).AlignRight();
                        header.Cell().Element(CellStyleHeader).Text("Credit").SemiBold().FontSize(9).AlignRight();
                        header.Cell().Element(CellStyleHeader).Text("Balance").SemiBold().FontSize(9).AlignRight();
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
