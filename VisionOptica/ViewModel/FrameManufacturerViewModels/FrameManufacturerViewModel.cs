using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using VisionOptica.Model;
using VisionOptica.Services.FrameManufacturerServices;

namespace VisionOptica.ViewModel.FrameManufacturerViewModels
{
    public partial class FrameManufacturerViewModel : ObservableObject
    {
        private readonly IFrameManufacturerService _frameManufacturerService;
        public ObservableCollection<FrameManufacturer> FrameManufacturers { get; set; } = new();

        [ObservableProperty]
        private string _name;

        public FrameManufacturerViewModel(IFrameManufacturerService frameManufacturerService)
        {
            this._frameManufacturerService = frameManufacturerService;
        }

        [RelayCommand]
        public async Task GetFrameManufacturers()
        {
            FrameManufacturers.Clear();

            try
            {
                await _frameManufacturerService.InitializeAsync();
                var frameManufacturers = await _frameManufacturerService.GetFrameManufacturersAsync();

                if (frameManufacturers.Any())
                {
                    foreach (var frameManufacturer in frameManufacturers)
                    {
                        FrameManufacturers.Add(frameManufacturer);
                    }
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task CreateFrameManufacturer()
        {
            try
            {
                if (!string.IsNullOrEmpty(Name))
                {
                    FrameManufacturer frameManufacturer = new()
                    {
                        Name = Name
                    };

                    await _frameManufacturerService.InitializeAsync();
                    await _frameManufacturerService.CreateFrameManufacturerAsync(frameManufacturer);
                    await _emptyAllValues();
                    await _frameManufacturerService.GetFrameManufacturersAsync();

                    Name = string.Empty;

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlertAsync("Erro", "Campos não preenchidos", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlertAsync("Erro", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task UpdateFrameManufacturer(FrameManufacturer frameManufacturer) =>
       await Shell.Current.GoToAsync("updateFrameManufacturerView", animate: true, new Dictionary<string, object>
        {
            {"FrameManufacturerObject", frameManufacturer }
        });

        [RelayCommand]
        private async Task DeleteFrameManufacturer(FrameManufacturer frameManufacturer)
        {
            var result = await Shell.Current.DisplayAlertAsync("Deletar", $"Confirma exclusão da marca : \n\n \"{frameManufacturer.Name}\"?", "Sim", "Não");

            if (result is true)
            {
                try
                {
                    await _frameManufacturerService.InitializeAsync();
                    await _frameManufacturerService.DeleteFrameManufacturerAsync(frameManufacturer);
                    await GetFrameManufacturers();
                }
                catch (Exception ex)
                {
                    await Shell.Current.DisplayAlertAsync("Error", ex.Message, "OK");
                }
            }
        }

        private async Task _emptyAllValues()
        {
            Name = string.Empty;
        }
    }
}
