using Library.MedChart.Services;
using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class PatientsView : ContentPage
{
    public PatientsView()
    {
        InitializeComponent();
        BindingContext = new PatientManagementViewModel();
    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//MainPage");
    }

    private void AddClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//PatientsDetail");
    }

    private void EditClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as PatientManagementViewModel;
        if (vm?.SelectedPatient == null)
        {
            DisplayAlert("Edit Patient", "Please select a patient first.", "OK");
            return;
        }

        // stash the selection
        PatientService.Current.SelectedForEdit = vm.SelectedPatient;

        // navigate to the same detail route already used for add
        Shell.Current.GoToAsync("//PatientsDetail");
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as PatientManagementViewModel;
        vm?.DeleteSelected();
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        (BindingContext as PatientManagementViewModel).Refresh();
    }
}