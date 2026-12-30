using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using SQLitePCL;
using VisionOptica.Model;
using VisionOptica.Model.Enums;

namespace VisionOptica.PdfGenerater
{
    public class ServiceOrderReports : IDocument
    {
        public IEnumerable<ServiceOrder> ServiceOrders { get; }
        public User User { get; }
        public Report Report { get; }

        public List<int> yearsAvailable = new List<int>();
        public List<int> monthsAvailable = Model.Enums.EnumExtensions.GetMonthOptions().OrderByDescending(o => o.Value).Select(s => s.Value).Distinct().ToList();

        public int SelectedYear { get; set; }

        public ServiceOrderReports(IEnumerable<ServiceOrder> serviceOrders, Report report, int year = 0)
        {
            ServiceOrders = serviceOrders;

            User = new User()
            {
                Name = ServiceOrders.Select(s => s.Username).First(),
                Telefon = ServiceOrders.Select(s => s.UserTelefon).First()
            };

            Report = report;

            SelectedYear = year;

            if (SelectedYear is not 0)
                yearsAvailable = ServiceOrders.Select(s => s.EmissionDate.Year).Distinct().ToList();
        }

        public DocumentMetadata GetMetadata() => new DocumentMetadata
        {
            Title = $"Relatório",
            Author = $"{User.Name}",
            Subject = "Ordem de Serviço",
            Creator = "Vision Ótica APP",
            Producer = "QuestPDF",
            Language = "pt-br",
            CreationDate = DateTimeOffset.Now
        };

        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container
            .Page(page =>
            {
                page.Margin(50);

                page.Header().Element(ComposeHeader);
                page.Content().Element(ComposeTable);

                page.Footer().AlignCenter().Text(x =>
                {
                    x.CurrentPageNumber();
                    x.Span(" / ");
                    x.TotalPages();
                });
            });
        }

        void ComposeHeader(QuestPDF.Infrastructure.IContainer container)
        {
            container.Column(column =>
            {
                column.Item().Column(column =>
                {
                    column.Item()
                        .Text($"Vision Óptica")
                        .FontSize(50).Bold().FontColor(QuestPDF.Helpers.Colors.Black)
                        .ParagraphSpacing(1)
                        .AlignCenter();
                });

                column.Item().PaddingBottom(10).AlignCenter().Column(row =>
                {
                    row.Item().Text(text =>
                    {
                        text.Span($"Relatório {SelectedYear}").Bold();
                    });
                });
            });
        }

        void ComposeTable(QuestPDF.Infrastructure.IContainer container)
        {
            container.Column(row =>
            {
                row.Spacing(10);

                if (SelectedYear is not 0)
                {
                    row.Item().Table(MonthyTable);
                    row.Item().PageBreak();
                    row.Item().Table(SummaryTable);
                }
            });
        }

        void MonthyTable(TableDescriptor descriptor)
        {
            descriptor.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.RelativeColumn();
            });

            descriptor.Header(header =>
            {
                header.Cell().Element(CellStyle).Border(0).Padding(5).Text($"RESUMO DO ANO {SelectedYear}");

                static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                {
                    return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
                }
            });

            foreach (int month in monthsAvailable)
            {
                var actualMonth = Model.Enums.EnumExtensions.GetMonth(month);
                var monthDescription = Model.Enums.EnumExtensions.DisplayName(actualMonth);

                var serviceOrderActuallMonth = ServiceOrders.Where(w => w.EmissionDate.Month == month).ToList();

                if (serviceOrderActuallMonth.Count() is not 0)
                {
                    bool createdPaymentMethodHeader = false;

                    descriptor.Cell().ColumnSpan(2).RowSpan(2).Element(CellStyle).Border(0).Text($"{monthDescription.ToUpper()}").AlignStart();

                    foreach (var serviceOrder in serviceOrderActuallMonth)
                    {
                        descriptor.Cell().ColumnSpan(2).Element(CellStyle).Border(0).Text($"O.S: {serviceOrder.OrderNumber}").AlignStart();

                        foreach (var items in serviceOrder.ServiceOrderItens)
                        {
                            if (items.FrameName is not null)
                                descriptor.Cell().Element(CellStyle).Border(1).Padding(5).Text($"ARMAÇÃO: {items.FrameName}");
                            if (items.LensName is not null)
                                descriptor.Cell().Element(CellStyle).Border(1).Padding(5).Text($"LENTE: {items.LensName}");
                        }

                        foreach (var payment in serviceOrder.PaymentOptions)
                        {
                            if (createdPaymentMethodHeader is false)
                            {
                                descriptor.Cell().ColumnSpan(2).RowSpan(2).Element(CellStyle).Border(0).Text($"FORMA(S) PAGAMENTO(S):");
                                createdPaymentMethodHeader = true;
                            }

                            descriptor.Cell().Element(CellStyle).Border(1).Padding(5).Text($"{payment.Description}: R$ {payment.Value}");
                        }

                        createdPaymentMethodHeader = false;
                    }

                    double liquidProfit = serviceOrderActuallMonth
                                            .Select(s => s.TotalPrice).Sum() 
                                                - serviceOrderActuallMonth
                                                        .Where(w => w.DiscountPrice is not 0.0)
                                                            .Select(s => s.DiscountPrice).Sum();

                    descriptor.Cell().ColumnSpan(2).Element(CellStyle).Border(1).Padding(5).Text($"LUCRO LÍQUIDO TOTAL DO MÊS: R$ {liquidProfit}");

                    descriptor.Cell().ColumnSpan(2).Element(CellStyle).Border(0).Text("");

                    static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                    {
                        return container.BorderColor(QuestPDF.Helpers.Colors.Black).Padding(5);
                    }

                }
            };
        }

        private void SummaryTable(TableDescriptor descriptor)
        {
            descriptor.ColumnsDefinition(columns =>
            {
                columns.RelativeColumn();
                columns.RelativeColumn();
                columns.RelativeColumn();
                columns.RelativeColumn();
            });

            descriptor.Cell().Element(CellStyle).Padding(10).Text($"QUANTIDADE ITENS VENDIDOS: {Report.ManyFramesSelled + Report.ManyLensesSelled}");

            descriptor.Cell().Element(CellStyle).Padding(10).Text($"VALOR TOTAL DAS VENDAS: R$ {Report.TotalValueSelled}");

            descriptor.Cell().Element(CellStyle).Padding(10).Text($"TOTAL DESCONTOS: R$ {Report.TotalDiscountGiven}");

            descriptor.Cell().Element(CellStyle).Padding(10).Text($"TOTAL LÍQUIDO: R$ {Report.TotalValueSelled - Report.TotalDiscountGiven}");

            static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
            {
                return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
            }
        }

        private void SetTable(TableDescriptor descriptor)
        {
            //header.Cell().Element(CellStyle).Padding(5).Text($"ASSINATURA: ");

            //header.Cell().Element(CellStyle).Padding(5).Text($"VISION ÓTICA: (81) 9 8469-0425");
            //header.Cell().Element(CellStyle).Padding(5).Text($"EMISSÃO: {ServiceOrder.EmissionDate.ToShortDateString()}");
            //header.Cell().Element(CellStyle).Padding(5).Text($"MÉDICO: {ServiceOrder.DoctorName}");

            //foreach (var item in ServiceOrder.ServiceOrderItens)
            //{
            //    if (item.FrameName is not null && item.LensName is not null)
            //        header.Cell().Element(CellStyle).Padding(5).Text($"ARMAÇÃO: {item.FrameName} (R$ {item.FramePrice}) LENTE: {item.LensName} (R$ {item.LensPrice})");
            //    else if (item.FrameName is not null)
            //        header.Cell().Element(CellStyle).Padding(5).Text($"ARMAÇÃO: {item.FrameName} (R$ {item.FramePrice})");
            //    else
            //        header.Cell().Element(CellStyle).Padding(5).Text($"LENTE: {item.LensName} (R$ {item.LensPrice})");
            //}

            //header.Cell().Element(CellStyle).Padding(5).Text(totalPriceDiscountPriceDelivaryDateString);
            //header.Cell().Element(CellStyle).Padding(5).Text($"ENDEREÇO: {ServiceOrder.ClientAddress}");
            //header.Cell().Element(CellStyle).Padding(5).Text("FORMA PAGAMENTO:");

            //foreach (var item in ServiceOrder.PaymentOptions)
            //{
            //    header.Cell().Element(CellStyle).Padding(5).Text($"{item.Description}: R$ {item.Value}");
            //}

            //header.Cell().Element(CellStyle).Padding(5).Text("NÃO CANCELAMOS SERVIÇOS EM ANDAMENTO").BackgroundColor(QuestPDF.Infrastructure.Color.FromRGB(255, 255, 0));

            //static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
            //{
            //    return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
            //}
        }
    }
}
