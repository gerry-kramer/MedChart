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


}