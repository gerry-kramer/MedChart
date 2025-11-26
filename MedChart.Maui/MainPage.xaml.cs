namespace MedChart.Maui
{
    public partial class MainPage : ContentPage
    {

        public MainPage()
        {
            InitializeComponent();
        }

        private void ManagePhysiciansClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//PhysiciansView");
        }

        private void ManagePatientsClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//PatientsView");
        }

        private void ManageAppointmentsClicked(object sender, EventArgs e)
        {
            Shell.Current.GoToAsync("//AppointmentsView");
        }
    }

}
