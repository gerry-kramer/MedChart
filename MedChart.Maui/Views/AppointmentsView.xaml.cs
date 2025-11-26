using Library.MedChart.Services;
using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class AppointmentsView : ContentPage
{
    public AppointmentsView()
    {
        InitializeComponent();
        BindingContext = new AppointmentManagementViewModel();
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }

    private void AddClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//AppointmentsDetail");
    }

    private void EditClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as AppointmentManagementViewModel;
        if (vm?.SelectedAppointment == null)
        {
            DisplayAlert("Edit Appointment", "Please select an appointment first.", "OK");
            return;
        }

        // stash the selection
        AppointmentService.Current.SelectedForEdit = vm.SelectedAppointment;

        // navigate to the same detail route already used for add
        Shell.Current.GoToAsync("//AppointmentsDetail");
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as AppointmentManagementViewModel;
        vm?.DeleteSelected();
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        (BindingContext as AppointmentManagementViewModel).Refresh();
    }
}