namespace ReStartApp;

public partial class ProfilePage : ContentPage
{
	public ProfilePage()
	{
		InitializeComponent();
	}
    private async void OnRegistrarVentaTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("Registrar Venta", "Formulario para registrar venta.", "OK");
    }

    private async void OnRegistrarProductoTapped(object sender, TappedEventArgs e)
    {
        await DisplayAlertAsync("Registrar producto", "Formulario para añadir producto", "OK");
    }
}