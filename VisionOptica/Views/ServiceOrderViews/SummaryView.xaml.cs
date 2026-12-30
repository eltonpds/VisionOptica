using Microsoft.Maui.Controls.Shapes;
using System.ComponentModel;
using VisionOptica.Model;
using VisionOptica.Services.ServiceOrderServices;
using VisionOptica.ViewModel.ServiceOrderViewModels;

namespace VisionOptica.Views.ServiceOrderViews;

[QueryProperty(nameof(ServiceOrder), "ServiceOrderSummary")]
public partial class SummaryView : ContentPage, INotifyPropertyChanged
{
    private readonly IServiceOrderService _serviceOrderService;
    private ServiceOrder _serviceOrder;

    Color lighGrey = Color.FromArgb("FFD3D3D3");
    double size = 250, valueSize = 100, paymentEntrySize = 200;

    private double _totalPricePay;

    private double _paymentValue;

    private IEnumerable<Entry> _allPaymentEntries;

    public double PaymentValue
    {
        get => _paymentValue;
        set
        {
            if (_paymentValue != value)
            {
                _paymentValue = value;
                OnPropertyChanged();
            }
        }
    }

    public ServiceOrder ServiceOrder
    {
        get => _serviceOrder;
        set
        {
            _serviceOrder = value;
            CreateAndPopulateEntriesAccordinglyToTheList(_serviceOrder);
        }
    }

    public SummaryView(SummaryViewModel summaryViewModel)
    {
        BindingContext = summaryViewModel;

        InitializeComponent();
    }

    private void OnRefreshTotalPriceToPayClicked(object sender, EventArgs e)
    {
        _totalPricePay = _serviceOrder.TotalPrice;

        var allValues = _getAllPaymentEntries().Select(s => s.Text);

        foreach (var (value, index) in allValues.Select((value, index) => (value, index)))
        {
            _totalPricePay = _calculateTotalPriceToPay(double.TryParse(value, out double result) ? result : 0);
            _verifyViewModelToSendTotalPriceValue((double)_totalPricePay);
        }
    }

    private void _onRemoveItemRecalculateTotalPriceToPay(ServiceOrderItens items)
    {
        double framePrice = (items.FramePrice is null ? 0 : (double)items.FramePrice);
        double lensPrice = (items.LensPrice is null ? 0 : (double)items.LensPrice);

        _totalPricePay += framePrice;
        _totalPricePay += lensPrice;
        _verifyViewModelToSendTotalPriceValue((double)_totalPricePay);
    }

    private double _calculateTotalPriceToPay(double paymentValue)
    {
        if (_totalPricePay - paymentValue < 0)
            DisplayAlertAsync("Valor não permitido", "Resultado será negativo", "Fechar");

        _totalPricePay -= paymentValue;

        return _totalPricePay;
    }

    private IEnumerable<Entry> _getAllPaymentEntries()
    {
        return PaymentStack.GetVisualTreeDescendants().OfType<Entry>();
    }

    private void _resetAllPaymentEntries()
    {
        _allPaymentEntries = _getAllPaymentEntries();

        foreach (var item in _allPaymentEntries)
        {
            item.Text = string.Empty;
        }
    }

    private void _verifyViewModelToSendTotalPriceValue(double totalPricePay)
    {
        if (BindingContext is SummaryViewModel viewModel)
        {
            //    _serviceOrder.TotalPrice = totalPricePay;
            viewModel.TotalPriceToPay = totalPricePay;
            viewModel.TotalPriceToPayString = ExtensionMethods.TransformNumbersCulture(totalPricePay);
        }
    }

    private double _totalPriceToPayList(List<double> framePrice, List<double> lensPrice)
    {
        foreach (var item in framePrice)
        {
            _totalPricePay += item;
        }
        foreach (var item in lensPrice)
        {
            _totalPricePay += item;
        }

        if (BindingContext is SummaryViewModel viewModel)
        {
            viewModel.TotalPriceToPay = _totalPricePay;
            viewModel.TotalPriceToPayString = ExtensionMethods.TransformNumbersCulture(viewModel.TotalPriceToPay);
        }

        return _totalPricePay;
    }

    private void CreateAndPopulateEntriesAccordinglyToTheList(ServiceOrder serviceOrder)
    {
        if (serviceOrder.ServiceOrderItens.Count() >= 2)
        {
            _createGridForMoreThanOneServiceOrder(serviceOrder);
        }
        else
        {
            _createGridForOneServiceOrder(serviceOrder);
        }
    }

    private void _createGridForMoreThanOneServiceOrder(ServiceOrder serviceOrder)
    {
        MainStack.Clear();

        List<double> framesPrices = new List<double>();
        List<double> lensesPrices = new List<double>();
        foreach (var item in serviceOrder.ServiceOrderItens)
        {
            var itemId = serviceOrder.ServiceOrderItens.IndexOf(item);
            var frameChildren = new HorizontalStackLayout();
            var lensChildren = new HorizontalStackLayout();
            framesPrices.Add(item.FramePrice is null ? 0 : (double)item.FramePrice);
            lensesPrices.Add(item.LensPrice is null ? 0 : (double)item.LensPrice);

            if (item.FrameName is not null)
            {
                var frameEntryName = _createAndPopulateEntryNameWithBorders(item.FrameName);
                var frameEntryPrice = _createAndPopulateEntryValueWithBorders(item.FramePrice is null ? 0 : (double)item.FramePrice);

                frameChildren = new HorizontalStackLayout()
                {
                    Children =
                    {
                        new VerticalStackLayout
                        {
                            Children =
                            {
                                new Label { Text = "Armação: " },
                                frameEntryName
                            }
                        },
                        new VerticalStackLayout
                        {
                            Children =
                            {
                                new Label { Text = "Valor: " },
                                frameEntryPrice
                            }
                        }
                     }
                };
            }

            if (item.LensName is not null)
            {
                var lensEntryName = _createAndPopulateEntryNameWithBorders(item.LensName);
                var lensEntryPrice = _createAndPopulateEntryValueWithBorders(item.LensPrice is null ? 0 : (double)item.LensPrice);

                lensChildren = new HorizontalStackLayout
                {
                    Children =
                    {
                        new VerticalStackLayout
                        {
                            new Label { Text = "Lente: "},
                            lensEntryName
                        },
                        new VerticalStackLayout
                        {
                            new Label { Text = "Valor: "},
                            lensEntryPrice
                        }
                    }
                };
            }

            var imageButton = _createImageButtonToRemoveLayoutWhenClicked();

            HorizontalStackLayout layout = new HorizontalStackLayout
            {
                AutomationId = itemId.ToString(),
                Margin = new Thickness(0, 5),
                HorizontalOptions = LayoutOptions.Start,
                Children =
                {
                    frameChildren,
                    lensChildren,
                    imageButton
                }
            };

            imageButton.CommandParameter = layout;
            imageButton.Clicked += _onDeleteItemOnSummaryViewAlsoDeleteItemOnServiceOrderItens;

            MainStack.Children.Add(layout);   
            MainStack.WidthRequest = 800;

        }
        serviceOrder.TotalPrice = _totalPriceToPayList(framesPrices, lensesPrices);
    }

    private void _createGridForOneServiceOrder(ServiceOrder serviceOrder, bool anyItemHasBeenRemoved = false)
    {
        MainStack.Clear();

        foreach (var item in serviceOrder.ServiceOrderItens)
        {
            double framePrice = (item.FramePrice is null ? 0 : (double)item.FramePrice);
            double lensPrice = item.LensPrice is null ? 0 : (double)item.LensPrice;

            if (item.FrameName is not null)
            {
                var frameEntryName = _createAndPopulateEntryNameWithBorders(item.FrameName);
                var frameEntryPrice = _createAndPopulateEntryValueWithBorders(framePrice);

                HorizontalStackLayout horizontalStack1 = new HorizontalStackLayout
                {
                    Spacing = 20,
                    Margin = new Thickness(0, 5),
                    Children =
                    {
                        new VerticalStackLayout
                        {
                            Children = {
                                new Label { Text = "Armação: " },
                                frameEntryName
                            }
                        },
                        new VerticalStackLayout
                        {
                            Children = {
                                new Label { Text = "Valor: " },
                                frameEntryPrice
                            }
                        }
                    }
                };

                MainStack.Children.Add(horizontalStack1);
            }

            if (item.LensName is not null)
            {
                var lensEntryName = _createAndPopulateEntryNameWithBorders(item.LensName);
                var lensEntryPrice = _createAndPopulateEntryValueWithBorders(lensPrice);

                HorizontalStackLayout horizontalStack2 = new HorizontalStackLayout
                {
                    Spacing = 20,
                    Margin = new Thickness(0, 5),
                    Children =
                    {
                        new VerticalStackLayout
                        {
                            Children = {
                                new Label { Text = "Lente: "},
                                lensEntryName
                            }
                        },
                        new VerticalStackLayout
                        {
                            Children = {
                                new Label { Text = "Valor: "},
                                lensEntryPrice
                            }
                        }
                    }
                };
                
                MainStack.Children.Add(horizontalStack2);
            }

            if (anyItemHasBeenRemoved is false)
                _totalPriceToPay(framePrice, lensPrice);

            MainStack.WidthRequest = 400;
        }
    }

    private void _totalPriceToPay(double framePrice, double lensPrice)
    {
        _totalPricePay += framePrice;
        _totalPricePay += lensPrice;

        if (BindingContext is SummaryViewModel viewModel)
        {
            viewModel.TotalPriceToPay = _totalPricePay;
            viewModel.TotalPriceToPayString = ExtensionMethods.TransformNumbersCulture(viewModel.TotalPriceToPay);
        }
    }

    private void _onDeleteItemOnSummaryViewAlsoDeleteItemOnServiceOrderItens(object sender, EventArgs e)
    {
        bool recalculatingAfterRemoveItem = true;

        var button = (ImageButton)sender;

        var id = button.Parent.Id;

        var layout = Window.GetVisualTreeDescendants().OfType<HorizontalStackLayout>().Where(x => x.Id == id).First();

        MainStack.Remove(layout);

        ServiceOrderItens? elementToBeRemoved = ServiceOrder.ServiceOrderItens.ElementAt(int.Parse(layout.AutomationId));
        ServiceOrder.ServiceOrderItens.RemoveAt(int.Parse(layout.AutomationId));

        if (BindingContext is SummaryViewModel viewModel)
            viewModel.RemoveItemFromServiceOrderItemCollection(elementToBeRemoved);

        _onRemoveItemRecalculateTotalPriceToPay(elementToBeRemoved);

        if (ServiceOrder.ServiceOrderItens.Count() == 1)
            _createGridForOneServiceOrder(ServiceOrder, recalculatingAfterRemoveItem);
    }

    private Border _createAndPopulateEntryNameWithBorders(string? entryName)
    {
        var entry = new Entry
        {
            Text = entryName,
            WidthRequest = size,
            IsReadOnly = true,
            BackgroundColor = lighGrey
        };

        var border = new Border
        {
            StrokeThickness = 2,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(20, 20, 20, 20)
            },
            Content = entry
        };

        return border;
    }

    private Border _createAndPopulateEntryValueWithBorders(double entryValue = 0, bool isValueFromPaymentMethod = false)
    {
        var entry = new Entry
        {
            Text = (entryValue is 0) ? string.Empty : ExtensionMethods.TransformNumbersCulture(entryValue),
            BackgroundColor = (isValueFromPaymentMethod) is true ? null : Colors.LightGray,
            WidthRequest = valueSize,
            IsReadOnly = (isValueFromPaymentMethod is true) ? false : true
        };

        var border = new Border
        {
            StrokeThickness = 2,
            Background = entryValue is 0 ? null : Colors.LightGray,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(20, 20, 20, 20)
            },
            Content = entry
        };

        return border;
    }

    private ImageButton _createImageButtonToRemoveLayoutWhenClicked()
    {
        var deletePaymentMethodButton = new ImageButton
        {
            Margin = new Thickness(10,0,0,0),
            VerticalOptions = LayoutOptions.End,
            Source = "delete_icon.png",
            WidthRequest = 32
        };

        return deletePaymentMethodButton;
    }

    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        _resetAllPaymentEntries();

        _totalPricePay = 0;
        if (BindingContext is SummaryViewModel viewModel)
            viewModel.TotalPriceToPay = _totalPricePay;

        await Shell.Current.GoToAsync("..", animate: true);
    }
}