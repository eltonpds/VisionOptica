using QuestPDF.Fluent;
using QuestPDF.Infrastructure;
using VisionOptica.Model;

namespace VisionOptica.PdfGenerater
{
    public class ServiceOrderDocument : IDocument
    {
        bool headerCreated = false;
        public ServiceOrder ServiceOrder { get; }

        public ServiceOrderDocument(ServiceOrder serviceOrder)
        {
            ServiceOrder = serviceOrder;
        }

        public DocumentMetadata GetMetadata() => new DocumentMetadata
        {
            Title = $"{ServiceOrder.ClientName} - O.S. {ServiceOrder.OrderNumber}",
            Author = "Débora Santos",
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

                column.Item().PaddingBottom(5).Column(row =>
                {
                    row.Item().Text(text =>
                    {
                        text.Span("Ordem de Serviço:").Bold();
                    });
                    row.Item().Text(text =>
                    {
                        text.Span($"{ServiceOrder.OrderNumber}");
                    });
                });
            });
        }

        void ComposeTable(QuestPDF.Infrastructure.IContainer container)
        {
            container.Column(column =>
            {
                column.Spacing(10);

                column.Item().Table(table1 =>
                {
                    table1.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                    });

                    
                    table1.Cell().Element(CellStyle).Padding(5).Text($"CLIENTE: {ServiceOrder.ClientName}");

                    table1.Cell().Element(CellStyle).Padding(5).Text($"TELEFONE: {ServiceOrder.ClientTelefone}");

                    table1.Cell().Element(CellStyle).Padding(5).Text($"MÉDICO: {ServiceOrder.DoctorName}");

                    table1.Cell().Element(CellStyle).Padding(5).Text("VENDEDOR(A): Débora Santos");

                    foreach (var item in ServiceOrder.ServiceOrderItens)
                    {
                        if (item.FrameName is not null && item.LensName is not null)
                            table1.Cell().Element(CellStyle).Padding(10).Text($"ARMAÇÃO: {item.FrameName} LENTES: {item.LensName}");
                        else if (item.FrameName is not null)
                            table1.Cell().Element(CellStyle).Padding(10).Text($"ARMAÇÃO: {item.FrameName}");
                        else
                            table1.Cell().Element(CellStyle).Padding(10).Text($"LENTES: {item.LensName}");
                    }

                    static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                    {
                        return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
                    }
                });

                
                column.Item().Table(table2 =>
                {
                    table2.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(10);
                        columns.RelativeColumn(6);
                        columns.RelativeColumn(8);
                        columns.RelativeColumn(8);
                        columns.RelativeColumn(8);
                        columns.RelativeColumn(8);
                        columns.RelativeColumn(8);
                        columns.RelativeColumn(14);
                    });

                    foreach (var item in ServiceOrder.ServiceOrderItens)
                    {
                        if (item.LensName is not null)
                        {
                            if (headerCreated is false)
                            {
                                table2.Header(header =>
                                {
                                    header.Cell().Element(CellStyle).Border(0).Padding(5).Text("");
                                    header.Cell().Element(CellStyle).Border(0).Padding(5).Text("");

                                    header.Cell().Element(CellStyle).Padding(5).Text("ESF");
                                    header.Cell().Element(CellStyle).Padding(5).Text("CIL");
                                    header.Cell().Element(CellStyle).Padding(5).Text("EIXO");
                                    header.Cell().Element(CellStyle).Padding(5).Text("DNP");
                                    header.Cell().Element(CellStyle).Padding(5).Text("Altura");
                                    header.Cell().Element(CellStyle).Padding(5).Text("OBS");


                                    static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                                    {
                                        return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
                                    }
                                });

                                headerCreated = true;
                            }

                            table2.Cell().Element(CellStyle).Text("LONGE");
                            table2.Cell().Element(CellStyle).Text("OD");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeSphere}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeCylinder}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeAxis}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeNonPapilarDistance}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeHeight}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarRightEyeNotes}");

                            table2.Cell().Element(CellStyle).Border(0).Text("");
                            table2.Cell().Element(CellStyle).Text("OE");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeSphere}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeCylinder}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeAxis}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeNonPapilarDistance}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeHeight}");
                            table2.Cell().Element(CellStyle).Text($"{item.FarLeftEyeNotes}");

                            table2.Cell().Element(CellStyle).Text("PERTO");
                            table2.Cell().Element(CellStyle).Text("OD");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeSphere}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeCylinder}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeAxis}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeNonPapilarDistance}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeHeight}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearRightEyeNotes}");

                            table2.Cell().Element(CellStyle).Border(0).Text("");
                            table2.Cell().Element(CellStyle).Text("OE");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeSphere}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeCylinder}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeAxis}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeNonPapilarDistance}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeHeight}");
                            table2.Cell().Element(CellStyle).Text($"{item.NearLeftEyeNotes}");

                            static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                            {
                                return container.Border(1).BorderColor(QuestPDF.Helpers.Colors.Black).Padding(5);
                            }
                        }
                    };
                });

                column.Item().Table(table3 =>
                {
                    var deliveryDate = _getHighestDelivaryDayFromList(ServiceOrder.ServiceOrderItens);
                    string totalPriceDiscountPriceDelivaryDateString = _createTotalPriceDiscountPriceDelivaryDateString(ServiceOrder.TotalPrice, ServiceOrder.DiscountPrice, deliveryDate);

                    table3.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn();
                    });

                    table3.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Padding(5).Text($"ASSINATURA: ");

                        header.Cell().Element(CellStyle).Padding(5).Text($"VISION ÓTICA: (81) 9 8469-0425");
                        header.Cell().Element(CellStyle).Padding(5).Text($"EMISSÃO: {ServiceOrder.EmissionDate.ToShortDateString()}");
                        header.Cell().Element(CellStyle).Padding(5).Text($"MÉDICO: {ServiceOrder.DoctorName}");

                        foreach (var item in ServiceOrder.ServiceOrderItens)
                        {
                            if (item.FrameName is not null && item.LensName is not null)
                                header.Cell().Element(CellStyle).Padding(5).Text($"ARMAÇÃO: {item.FrameName} (R$ {item.FramePrice}) LENTE: {item.LensName} (R$ {item.LensPrice})");
                            else if (item.FrameName is not null)
                                header.Cell().Element(CellStyle).Padding(5).Text($"ARMAÇÃO: {item.FrameName} (R$ {item.FramePrice})");
                            else 
                                header.Cell().Element(CellStyle).Padding(5).Text($"LENTE: {item.LensName} (R$ {item.LensPrice})");
                        }

                        header.Cell().Element(CellStyle).Padding(5).Text(totalPriceDiscountPriceDelivaryDateString);
                        header.Cell().Element(CellStyle).Padding(5).Text($"ENDEREÇO: {ServiceOrder.ClientAddress}");
                        header.Cell().Element(CellStyle).Padding(5).Text("FORMA PAGAMENTO:");

                        foreach (var item in ServiceOrder.PaymentOptions)
                        {
                            header.Cell().Element(CellStyle).Padding(5).Text($"{item.Description}: R$ {item.Value}");
                        }

                        header.Cell().Element(CellStyle).Padding(5).Text("NÃO CANCELAMOS SERVIÇOS EM ANDAMENTO").BackgroundColor(QuestPDF.Infrastructure.Color.FromRGB(255,255,0));

                        static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
                        {
                            return container.DefaultTextStyle(x => x.SemiBold()).Border(1).BorderColor(QuestPDF.Helpers.Colors.Black);
                        }
                    });
                });
            });
        }

        private string _createTotalPriceDiscountPriceDelivaryDateString(double totalPrice, double discountPrice, string deliveryDate)
        {
            string totalPriceString = $"VALOR TOTAL: R$ {totalPrice}";

            string discountString = (discountPrice is 0.0 ? string.Empty : $"VALOR DESCONTO: R$ {discountPrice}");

            string deliveryDateString = $"ENTREGA: {deliveryDate}";

            return string.Concat(totalPriceString, " ", discountString, " ", deliveryDateString);
        }

        private string _getHighestDelivaryDayFromList(List<ServiceOrderItens> serviceOrderItens)
        {
            string? highestDelivaryDay = serviceOrderItens.Select(s => s.EstimatedDeliveryDays).Max().ToString();

            if (double.TryParse(highestDelivaryDay, out double result))
                return DateTime.Today.AddDays(result).ToString("dd/MM/yyyy");
            else
                return DateTime.Now.ToString("dd/MM/yyyy");

        }
    }
}
