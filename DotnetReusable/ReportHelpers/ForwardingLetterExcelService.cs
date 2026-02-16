namespace LCManagement.Shared.ReportHelpers
{
    public class ForwardingLetterExcelService<T, F, Y> : BaseExcelService<T, F> where F : IFilterItem
    {
        private readonly Y _viewModel;

        public ForwardingLetterExcelService(Y viewModel)
        {
            _viewModel = viewModel;
        }

        public override void ComposeTable(ICollection<T> dataList)
        {
            // Get _viewModel type
            var vmType = _viewModel.GetType();
            var status = vmType.GetProperty("Status")?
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

                    if (status?.Equals("Draft", StringComparison.OrdinalIgnoreCase) == true)
                    {
                        ws.Cell(row, 1).Style.Font.Bold = true;
                        ws.Cell(row, 1).Style.Font.FontColor = XLColor.Red;
                        ws.Cell(row++, 1).Value = "DRAFT";
                    }

                    // Get date from StartDate property
                    string dateText = forwardingLetterDate?.GetValue(_viewModel) is DateTime date
                        ? date.ToString("dd MMMM yyyy")
                        : DateTime.Now.ToString("dd MMMM yyyy");

                    // Render letter header
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    ws.Cell(row++, 1).Value = $"Date : {dateText}";
                    ws.Cell(row++, 1).Value = "Manager";
                    ws.Cell(row++, 1).Value = bankName;
                    ws.Cell(row++, 1).Value = branchName;
                    ws.Cell(row, 1).Style.Font.Bold = true;
                    ws.Cell(row++, 1).Value = "Ref: BEFTN/RTGS/FUND TRANSFER";
                    ws.Cell(row++, 1).Value = "Dear Sir,";
                    ws.Cell(row++, 1).Value =
                        $"We request you to kindly BEFTN/RTGS/FUND TRANSFER from our account no {accountNo} to";
                    ws.Cell(row++, 1).Value =
                       $"the individual account of our vendor of {companyName}. Data given below -";
                }
            }
            row++;

            var standardMain = new StandardTableExcelService<T, F>(true)
            {
                ws = ws,
                row = row
            };

            standardMain.ComposeTable(dataList);
            row = standardMain.row + 2;
        }
    }
}