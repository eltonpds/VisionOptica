using Microsoft.Maui.Controls.Shapes;
using System.Collections.ObjectModel;
using System.ComponentModel;
using VisionOptica.Model;
using VisionOptica.Model.Enums;
using VisionOptica.Services.ServiceOrderServices;
using VisionOptica.ViewModel.ServiceOrderViewModels;

namespace VisionOptica.Views.ServiceOrderViews;

[QueryProperty(nameof(ServiceOrderList), "ServiceOrderListSummary")]
public partial class SummaryView : ContentPage, INotifyPropertyChanged
{
    private readonly IServiceOrderService _serviceOrderService;
    private ObservableCollection<ServiceOrderList> _serviceOrderList;

    Color lighGrey = Color.FromArgb("FFD3D3D3");
    double size = 250, valueSize = 100, paymentEntrySize = 200;

    private double _totalPricePay;

    public ObservableCollection<ItemPickerEnum> PickerEnumList { get; set; } = new();

    private ItemPickerEnum _selectedPickerEnum;

    private double _paymentValue;

    private bool[] calculatedEntriedValue = new bool[Enum.GetNames(typeof(PaymentMethodEnum)).Length];

    // The property your Entry will bind to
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

    public ObservableCollection<ServiceOrderList> ServiceOrderList
    {
        get => _serviceOrderList;
        set
        {
            _serviceOrderList = value;
            CreateAndPopulateEntriesAccordinglyToTheList(_serviceOrderList);
        }
    }

    public SummaryView(SummaryViewModel summaryViewModel)
    {
        BindingContext = summaryViewModel;

        InitializeComponent();
    }

    private async void OnIncludeNewPaymentMethodButtonClicked(object sender, EventArgs args)
    {
        var pickerEnumList = _verifyViewModelToGetPickerEnumList();

        var framePickerPaymentMethod = _createAndPopulatePickerPaymentMethodWithBorders(pickerEnumList);
        var frameEntryPrice = _createAndPopulateEntryValueWithBorders(isValueFromPaymentMethod: true);

        var imageButton = _createImageButtonToRemoveLayoutWhenClicked();

        HorizontalStackLayout horizontalLayout = _createNewPaymentMethodBeneath(picker: framePickerPaymentMethod, 
                                                                                    entry: frameEntryPrice, 
                                                                                        imageButton: imageButton);

        imageButton.CommandParameter = horizontalLayout;
        imageButton.Clicked += _onDeletePaymentMethodClicked;
        PaymentStack.Children.Add(horizontalLayout);
    }

    private void _onDeletePaymentMethodClicked(object? sender, EventArgs e)
    {
        var button = (ImageButton)sender;

        var id = button.Parent.Parent.Id;

        var layout = Window.GetVisualTreeDescendants().OfType<HorizontalStackLayout>().Where(x => x.Id == id).FirstOrDefault();

        PaymentStack.Remove(layout);
    }

    private void OnRefreshTotalPriceToPayClicked(object sender, EventArgs e)
    {
        var button = RefreshTotalPriceButton;
        button.IsEnabled = false;

        var allPaymentEntries = PaymentStack.GetVisualTreeDescendants().OfType<Entry>();

        var allValues = allPaymentEntries.Select(s => s.Text).ToList();
        foreach (var (value, index) in allValues.Select((value, index) => (value, index)))
        {
            if (calculatedEntriedValue[index] is false)
            {
                _totalPricePay = _calculateTotalPriceToPay(double.TryParse(value, out double result) ? result : 0, button);
                _verifyViewModelToSendTotalPriceValue(_totalPricePay);
                calculatedEntriedValue[index] = true;
            }
        }
    }

    private double _calculateTotalPriceToPay(double paymentValue, ImageButton button)
    {
        if (_totalPricePay - paymentValue < 0)
        {
            DisplayAlertAsync("Valor não permitido", "Resultado será negativo", "OK");
            button.IsEnabled = true;
            return _totalPricePay;
        }
        else
        {
            _totalPricePay -= paymentValue;
            if (_totalPricePay is 0)
                button.IsEnabled = false;
            else
                button.IsEnabled = true;

            return _totalPricePay;
        }
    }

    private ObservableCollection<ItemPickerEnum> _verifyViewModelToGetPickerEnumList()
    {
        if (BindingContext is SummaryViewModel viewModel)
        {
            var pickerEnumList = viewModel.PickerEnumList;
            return pickerEnumList;
        }
        else { return new ObservableCollection<ItemPickerEnum>() { }; }
    }

    private void _verifyViewModelToSendTotalPriceValue(double totalPricePay)
    {
        if (BindingContext is SummaryViewModel viewModel)
        {
            viewModel.TotalPriceToPayString = ExtensionMethods.TransformNumbersCulture(totalPricePay);
        }
    }

    private void _totalPriceToPay(double framePrice, double lensPrice)
    {
        _totalPricePay += (framePrice is 0) ? 0 : framePrice;
        _totalPricePay += lensPrice;

        if (BindingContext is SummaryViewModel viewModel)
        {
            viewModel.TotalPriceToPay = _totalPricePay;
            viewModel.TotalPriceToPayString = ExtensionMethods.TransformNumbersCulture(viewModel.TotalPriceToPay);
        }
    }

    private void CreateAndPopulateEntriesAccordinglyToTheList(ObservableCollection<ServiceOrderList> serviceOrderLists)
    {
        if (serviceOrderLists.Count() >= 2)
        {
            _createGridForMoreThanOneServiceOrder(serviceOrderLists);
        }
        else
        {
            _createGridForOneServiceOrder(serviceOrderLists);
        }
    }

    private void _createGridForMoreThanOneServiceOrder(ObservableCollection<ServiceOrderList> serviceOrderLists)
    {
        foreach (var item in serviceOrderLists)
        {
            var itemId = serviceOrderLists.IndexOf(item);
            var frameEntryName = _createAndPopulateEntryNameWithBorders(item.FrameName);
            var frameEntryPrice = _createAndPopulateEntryValueWithBorders(item.FramePrice);
            var lensEntryName = _createAndPopulateEntryNameWithBorders(item.LensName);
            var lensEntryPrice = _createAndPopulateEntryValueWithBorders(item.LensPrice);

            var imageButton = _createImageButtonToRemoveLayoutWhenClicked();

            HorizontalStackLayout layout = new HorizontalStackLayout
            {
                AutomationId = itemId.ToString(),
                Margin = new Thickness(0, 5),
                HorizontalOptions = LayoutOptions.Start,
                Children =
                {
                    new HorizontalStackLayout
                    {
                        Spacing = 10,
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
                            },
                            new VerticalStackLayout
                            {
                                Children =
                                {
                                    new Label { Text = "Lente: "},
                                    lensEntryName
                                }
                            },
                            new VerticalStackLayout
                            {
                                Children =
                                {
                                    new Label { Text = "Valor: "},
                                    lensEntryPrice
                                }
                            },
                            imageButton
                        }
                    }
                }
            };

            imageButton.CommandParameter = layout;
            imageButton.Clicked += _onDeleteItemOnSummaryViewAlsoDeleteItemOnServiceOrderList;

            MainStack.Children.Add(layout);
            MainStack.WidthRequest = 800;

            _totalPriceToPay(item.FramePrice, item.LensPrice);
        }
    }

    private void _createGridForOneServiceOrder(ObservableCollection<ServiceOrderList> serviceOrderLists)
    {
        foreach (var item in serviceOrderLists)
        {
            var frameEntryName = _createAndPopulateEntryNameWithBorders(item.FrameName);
            var frameEntryPrice = _createAndPopulateEntryValueWithBorders(item.FramePrice);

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

            var lensEntryName = _createAndPopulateEntryNameWithBorders(item.LensName);
            var lensEntryPrice = _createAndPopulateEntryValueWithBorders(item.LensPrice);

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

            _totalPriceToPay(item.FramePrice, item.LensPrice);

            MainStack.Children.Add(horizontalStack2);
        }
    }

    private void _onDeleteItemOnSummaryViewAlsoDeleteItemOnServiceOrderList(object? sender, EventArgs e)
    {
        var button = (ImageButton)sender;

        var id = button.Parent.Parent.Id;

        var layout = Window.GetVisualTreeDescendants().OfType<HorizontalStackLayout>().Where(x => x.Id == id).FirstOrDefault();

        MainStack.Remove(layout);

        ServiceOrderList.RemoveAt(int.Parse(layout.AutomationId));
    }

    private Border _createAndPopulatePickerPaymentMethodWithBorders(ObservableCollection<ItemPickerEnum> itemPickerEnums)
    {
        var picker = new Picker
        {
            WidthRequest = paymentEntrySize,
            ItemsSource = itemPickerEnums,
            ItemDisplayBinding = new Binding("Description"),
            SelectedItem = _selectedPickerEnum,
        };

        var border = new Border
        {
            StrokeThickness = 2,
            StrokeShape = new RoundRectangle
            {
                CornerRadius = new CornerRadius(20, 20, 20, 20)
            },
            Content = picker
        };

        return border;
    }

    private Border _createAndPopulateEntryNameWithBorders(string entryName)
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
            VerticalOptions = LayoutOptions.End,
            Source = "delete_icon.png",
            WidthRequest = 32
        };

        return deletePaymentMethodButton;
    }

    private HorizontalStackLayout _createNewPaymentMethodBeneath(Border picker, Border entry, ImageButton imageButton)
    {
        HorizontalStackLayout horizontalStack = new HorizontalStackLayout
        {
            Spacing = 10,
            Children =
                {
                    new VerticalStackLayout
                    {
                        Children = {
                            new Label {
                                FontSize = 15,
                                Text = "Forma de Pagamento: ",
                                VerticalOptions = LayoutOptions.Center,
                                HorizontalOptions = LayoutOptions.Start,
                                Padding = new Thickness(0,10,0,0) },
                            picker
                        }
                    },
                    new VerticalStackLayout
                    {
                        Children = {
                            new Label {
                                Text = "Valor a pagar: ",
                                FontSize = 15,
                                Padding = new Thickness(0,10,0,0)},
                                entry
                        }
                    }, new VerticalStackLayout
                    {
                        VerticalOptions = LayoutOptions.End,
                        Children = {
                                imageButton
                        }
                    }
                }
        };

        return horizontalStack;
    }

    private async void OnGoBackButtonClicked(object sender, EventArgs args)
    {
        await Shell.Current.GoToAsync("..", animate: true);
    }
}