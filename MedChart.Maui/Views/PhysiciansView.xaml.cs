using Library.MedChart.Services;
using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class PhysiciansView : ContentPage
{
	public PhysiciansView()
	{
		InitializeComponent();
		BindingContext = new PhysicianManagementViewModel();
	}

    private void CancelClicked(object sender, EventArgs e)
    {
		Shell.Current.GoToAsync("//MainPage");
    }

    private void AddClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//PhysiciansDetail");
    }

    private void EditClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as PhysicianManagementViewModel;
        if (vm?.SelectedPhysician == null)
        {
            DisplayAlert("Edit Physician", "Please select a physician first.", "OK");
            return;
        }

        // stash the selection
        PhysicianService.Current.SelectedForEdit = vm.SelectedPhysician;

        // navigate to the same detail route already used for add
        Shell.Current.GoToAsync("//PhysiciansDetail");
    }

    private void DeleteClicked(object sender, EventArgs e)
    {
        var vm = BindingContext as PhysicianManagementViewModel;
        vm?.DeleteSelected();
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        (BindingContext as PhysicianManagementViewModel).Refresh();
    }
}