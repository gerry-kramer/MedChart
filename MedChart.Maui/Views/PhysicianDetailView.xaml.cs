using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class PhysicianDetailView : ContentPage
{
	public PhysicianDetailView()
	{
		InitializeComponent();
        
	}

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//PhysiciansView");
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        BindingContext = new PhysicianDetailViewModel();
    }

    private void OkClicked(object sender, EventArgs e)
    {
        (BindingContext as PhysicianDetailViewModel).AddOrUpdate();
        Shell.Current.GoToAsync("//PhysiciansView");
    }
}