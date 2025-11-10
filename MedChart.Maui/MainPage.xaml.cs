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
    }

}
