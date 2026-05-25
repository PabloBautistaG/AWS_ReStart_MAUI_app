namespace ReStartApp;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
	}
    private async void OnRegistrarVentaTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("Registrar Venta", "Abrir pantalla para registrar venta.", "OK");
    }
}