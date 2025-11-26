using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class AppointmentDetailView : ContentPage
{
    public AppointmentDetailView()
    {
        InitializeComponent();
    }

    private async void CancelClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//AppointmentsView");
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        
        BindingContext = new AppointmentDetailViewModel();
    }

    private async void OkClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as AppointmentDetailViewModel;
        if (vm == null) return;

        if (!vm.TryAddOrUpdate(out var error))
        {
            await DisplayAlert("Error", error ?? "Unknown error", "OK");
            return;
        }

        await Shell.Current.GoToAsync("//AppointmentsView");
    }
}
