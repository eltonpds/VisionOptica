using QuestPDF.Fluent;
using System.Globalization;
using System.Security.AccessControl;
using VisionOptica.Model;

namespace VisionOptica.PdfGenerater
{
    public class GenerateServiceOrderPdf
    {
        public static async Task GenerateServiceOrderAsync(ServiceOrder serviceOrder, List<PaymentMethodItem> paymentMethods)
        {
            var document = new ServiceOrderDocument(serviceOrder, paymentMethods);

            //var filePath = Path.Combine(_generatePathString(serviceOrder));

            //System.IO.Directory.CreateDirectory(filePath);

            document.GeneratePdfAndShow();
        }

        private static string[] _generatePathString(ServiceOrder serviceOrder)
        {
            DateTime data = DateTime.Now;
            var culturePtBr = new CultureInfo("pt-BR");

            string monthName = data.ToString("MMMM", culturePtBr);

            string[] pathParams = new string[4];
            pathParams[0] = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            pathParams[1] = "O.S.";
            pathParams[2] = DateTime.Now.Year.ToString();
            pathParams[3] = $"{monthName}";

            return pathParams;
        }
    }
}
