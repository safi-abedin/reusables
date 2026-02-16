using DocumentFormat.OpenXml.Spreadsheet;
using LCManagement.Shared.Services;

namespace LCManagement.Shared.ReportHelpers
{
    public class OrganogramDocument : IDocument
    {
        private readonly EmployeeNodeViewModel _root;
        public OrganogramDocument(EmployeeNodeViewModel root)
        {
            _root = root;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;

        //public void Compose(IDocumentContainer container)
        //{
        //    container.Page(page =>
        //    {
        //        page.Size(PageSizes.A2.Landscape()); // Large page for wide org charts
        //        page.Margin(20);
        //        page.DefaultTextStyle(x => x.FontSize(10));

        //        //page.Content()
        //        //    .AlignCenter()
        //        //    .Element(c => RenderNode(c, _root));
        //        page.Content().Column(col => RenderNode(col, _root));

        //    });
        //}
        
        public void Compose(IDocumentContainer container)
        {
            var chartService = new SplitOrgChartImageService();
            using var bitmap = chartService.RenderFullOrgChart(_root);

            int pageWidthPx = 2500;   // A2 landscape width in pixels
            int pageHeightPx = 1600;  // A2 landscape height in pixels

            var slices = chartService.SliceBitmap(bitmap, pageWidthPx, pageHeightPx);

            foreach (var slice in slices)
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A2.Landscape());
                    page.Margin(20);
                    page.Content().Image(slice); // no scaling needed, already consistent
                });
            }
        }


        private const int NodeWidth = 120;
        private const int NodeSpacing = 40;

        private void RenderNode(ColumnDescriptor col, EmployeeNodeViewModel node)
        {
            col.Item().AlignCenter().Column(nodeCol =>
            {
                // 1. Parent node box
                NodeBox(nodeCol, node);

                if (node.Children != null && node.Children.Any())
                {
                    // 2. Connector from parent down
                    nodeCol.Item().AlignCenter().Height(15)
                        .LineVertical(1).LineColor(QuestPDF.Helpers.Colors.Black);

                    // 3. Horizontal connector between children
                    if (node.Children.Length > 1)
                    {
                        int connectorWidth = (node.Children.Length * NodeWidth) +
                                             ((node.Children.Length - 1) * NodeSpacing);

                        nodeCol.Item().AlignCenter().Width(connectorWidth).Height(1)
                            .Background(QuestPDF.Helpers.Colors.Black);
                    }

                    // 4. Children row (centered)
                    nodeCol.Item().AlignCenter().Row(row =>
                    {
                        foreach (var child in node.Children)
                        {
                            row.Spacing(NodeSpacing);

                            row.AutoItem().Column(childCol =>
                            {
                                // Vertical line from horizontal connector into child
                                childCol.Item().AlignCenter().Height(15)
                                    .LineVertical(1).LineColor(QuestPDF.Helpers.Colors.Black);

                                // Recursive call (child subtree centered)
                                RenderNode(childCol, child);
                            });
                        }
                    });
                }
            });
        }


        // --- Draw single node box ---
        private void NodeBox(ColumnDescriptor column, EmployeeNodeViewModel node)
        {
            var boxColor = GetBoxColor(node.Title ?? "");

            column.Item().AlignCenter().Height(60).Width(120).Border(1).Padding(5).Background(boxColor).ScaleToFit().Column(c =>
            {
                if (node.Photo is byte[] photoBytes && photoBytes.Length > 0)
                {
                    c.Item().AlignCenter().Height(20)
                     .Element(el => el.Width(20).Image(photoBytes, ImageScaling.FitArea));
                }
                else
                {
                    c.Item().AlignCenter()
                     .Element(el => el.Text("No Image").FontSize(6).Italic());
                }

                c.Item().Text(node.Name).FontSize(8).SemiBold().AlignCenter(); // break long words if needed;
                c.Item().Text(node.Title).FontSize(6).Italic().AlignCenter(); // break long words if needed;
            });
        }

        // --- Dynamic box color based on designation ---
        private string GetBoxColor(string title)
        {
            if (title.Contains("Director", StringComparison.OrdinalIgnoreCase))
                return QuestPDF.Helpers.Colors.Blue.Lighten3;

            if (title.Contains("Senior", StringComparison.OrdinalIgnoreCase))
                return QuestPDF.Helpers.Colors.Green.Lighten3;

            if (title.Contains("Manager", StringComparison.OrdinalIgnoreCase))
                return QuestPDF.Helpers.Colors.Orange.Lighten3;

            return QuestPDF.Helpers.Colors.Grey.Lighten3; // default for others
        }


    }
}
