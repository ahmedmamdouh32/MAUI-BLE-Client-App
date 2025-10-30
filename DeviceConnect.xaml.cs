using System.Diagnostics;

namespace MobileAppBLE;

public partial class DeviceConnect : ContentPage
{
	public DeviceConnect()
	{
		InitializeComponent();
        BluetoothPermissions();
        locationPermissions();
    }
    private async void QrCode_Pressed(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new QRCodeScanner());
    }


    private async void CartCodeButton(object sender, EventArgs e)
    {
        var cartCode = cartCodeEntry.Text;
        await Navigation.PushModalAsync(new Navigation(cartCode));
    }
    

    private async void BluetoothPermissions()
    {
        var status = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Bluetooth>();
        }
    }

    private async void locationPermissions() //permissions for location
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        }
    }
}