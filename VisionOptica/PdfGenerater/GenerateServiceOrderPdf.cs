using QuestPDF.Fluent;
using VisionOptica.Model;

namespace VisionOptica.PdfGenerater
{
    public class GenerateServiceOrderPdf
    {
        public static async Task GenerateServiceOrderAsync(ServiceOrder serviceOrder)
        {
            var document = new ServiceOrderDocument(serviceOrder);

            document.GeneratePdfAndShow();
        }

        public static async Task GenerateServiceOrderReportWithoutFilterAsync(IEnumerable<ServiceOrder> serviceOrders, Report report)
        {
            var document = new ServiceOrderReports(serviceOrders, report);

            document.GeneratePdfAndShow();
        }

        public static async Task GenerateServiceOrderReportWithYearFilterAsync(IEnumerable<ServiceOrder> serviceOrders, Report report, int year = 0)
        {
            var document = new ServiceOrderReports(serviceOrders, report, year);

            document.GeneratePdfAndShow();
        }
    }
}
