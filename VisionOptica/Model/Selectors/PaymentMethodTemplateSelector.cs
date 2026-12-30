using VisionOptica.Model.Selectors;

namespace VisionOptica.Model.Selectors
{
    public class PaymentMethodTemplateSelector : DataTemplateSelector
    {
        public DataTemplate FixedTemplate { get; set; }
        public DataTemplate TemplateWithRemove { get; set; }

        protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
        {
            if (item is PaymentMethodItem payment && payment.CanRemove)
            {
                return TemplateWithRemove;
            }

            return FixedTemplate;
        }

    }
}
