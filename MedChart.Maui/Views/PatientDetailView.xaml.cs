using MedChart.Maui.ViewModels;

namespace MedChart.Maui.Views;

public partial class PatientDetailView : ContentPage
{
    public PatientDetailView()
    {
        InitializeComponent();

    }

    private void CancelClicked(object sender, EventArgs e)
    {
        Shell.Current.GoToAsync("//PatientsView");
    }

    private void ContentPage_NavigatedTo(object sender, NavigatedToEventArgs e)
    {
        BindingContext = new PatientDetailViewModel();
    }

    private void OkClicked(object sender, EventArgs e)
    {
        (BindingContext as PatientDetailViewModel).AddOrUpdate();
        Shell.Current.GoToAsync("//PatientsView");
    }
}