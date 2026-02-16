namespace LCManagement.Shared.ReportHelpers
{
    public class ForwardingLetterPDFService<T, F, Y> : BasePDFService<T, F> where F : IFilterItem
    {
        private readonly Y _viewModel;


        public ForwardingLetterPDFService(Y viewModel)
        {
            _viewModel = viewModel;
        }

        public override void ComposeTable(IContainer container, ICollection<T> dataList, string groupByPropertyName = null)
        {
            container.Column(column =>
            {
                // Get _viewModel type
                var vmType = _viewModel.GetType();
                var status = vmType .GetProperty("Status")?
                            .GetValue(_viewModel)?
                            .ToString();
              

                // Try to get BankListGridModel property
                var bankListProp = vmType.GetProperty("BankListGridModel");
                var forwardingLetterDate = vmType.GetProperty("ForwardingLetterDate");

                if (bankListProp != null)
                {
                    var bankListValue = bankListProp.GetValue(_viewModel);
                    if (bankListValue != null)
                    {
                        var bankType = bankListValue.GetType();

                        string bankName = bankType.GetProperty("Name")?.GetValue(bankListValue)?.ToString() ?? "N/A";
                        string branchName = bankType.GetProperty("Branch")?.GetValue(bankListValue)?.ToString() ?? "N/A";
                        string accountNo = bankType.GetProperty("AccountNo")?.GetValue(bankListValue)?.ToString() ?? "N/A";
                        string companyName = bankType.GetProperty("CompanyName")?.GetValue(bankListValue)?.ToString() ?? "N/A";

                        

                        // Get date from StartDate property
                        string dateText = forwardingLetterDate?.GetValue(_viewModel) is DateTime date
                            ? date.ToString("dd MMMM yyyy")
                            : DateTime.Now.ToString("dd MMMM yyyy");


                        // Render letter header
                        column.Item().Row(row =>
                        {
                            row.RelativeItem().Text($"Date : {dateText}").Bold();

                            if (status?.Equals("Draft", StringComparison.OrdinalIgnoreCase) == true)
                            {
                                row.ConstantItem(200)
                                    .AlignRight()
                                    .Text("DRAFT")
                                    .Bold()
                                    .FontSize(5)
                                    .FontColor(Colors.Red.Medium);
                            }
                        });
                        column.Item().Text("Manager");
                        column.Item().Text(bankName);
                        column.Item().Text(branchName);
                        column.Item().Text("Ref: BEFTN/RTGS/FUND TRANSFER").FontSize(9).Bold();
                        column.Item().PaddingBottom(4);
                        column.Item().Text("Dear Sir,").FontSize(9);
                        column.Item().PaddingBottom(2);
                        column.Item().Text(
                            $"We request you to kindly BEFTN/RTGS/FUND TRANSFER from our account no {accountNo} " +
                            $"to the individual account of our vendor of {companyName}. Data given below -"
                        );
                    }
                }

                column.Item().PaddingBottom(15);

                // Render Standard Table
                column.Item().Element(inner =>
                {
                    var standardService = new StandardTablePdfService<T, F>(true);
                    standardService.ComposeTable(inner, dataList);
                });

                // Get the total amount from your ViewModel
                var totalAmount = Convert.ToInt64(_viewModel.GetType()
                    .GetProperty("TotalFundTransfer")?.GetValue(_viewModel) ?? 0);

                // Convert to words
                string amountInWords = NumberToWordsConverterService.NumberToWords(totalAmount) + " taka";

                column.Item().PaddingTop(5).Row(row =>
                {
                    row.RelativeItem()
                       .Text($"In words: {amountInWords}")
                       .Italic()
                       .Bold()
                       .FontSize(11)
                       .AlignLeft();
                });



                // Add closing text
                column.Item().PaddingTop(20).Column(closingColumn =>
                {
                    var bankListValue = bankListProp.GetValue(_viewModel);
                    if (bankListValue != null)
                    {
                        var bankType = bankListValue.GetType();
                        string bankName = bankType.GetProperty("Name")?.GetValue(bankListValue)?.ToString() ?? "N/A";
                        string companyName = bankType.GetProperty("CompanyName")?.GetValue(bankListValue)?.ToString() ?? "N/A";

                        closingColumn.Item().Text($"Thanks for your kind cooperation. We value our close relationship with {bankName}.");
                        closingColumn.Item().PaddingTop(5).Text("Yours truly,");
                        closingColumn.Item().PaddingTop(40).Row(row =>
                        {
                            row.ConstantItem(70) 
                               .BorderBottom(1)
                               .BorderColor(Colors.Black)
                               .Height(1);
                        });
                        closingColumn.Item().Text(companyName);
                        closingColumn.Item().Text("Authorized Signatory");
                    }
                });
            });
        }
    }
}
