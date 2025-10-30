using CommunityToolkit.Maui.Alerts;

namespace MobileAppBLE;

public partial class Navigation : ContentPage
{
	public Navigation()
	{
		InitializeComponent();
	}

    BLE ble = new BLE();

    public Navigation(string QR_Scanned_MAC_ADDRESS)
    {
        InitializeComponent();
        btn_up.IsEnabled = false;
        btn_up.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_down.IsEnabled = false;
        btn_down.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_right.IsEnabled = false;
        btn_right.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_left.IsEnabled = false;
        btn_left.BackgroundColor = Color.FromArgb("#a6a6a6");

        ble.deviceId = $"00000000-0000-0000-0000-{QR_Scanned_MAC_ADDRESS}";
        MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Connecting to Cart").Show());
        ble.ConnectDisconnectDevice(true);
        Task.Delay(1000);


        ble.adapter.DeviceConnected += (s, a) =>
        {
            MainThread.InvokeOnMainThreadAsync(async () => {
                //await Toast.Make("Cart Connected").Show();
                btn_up.IsEnabled = true;
                btn_up.BackgroundColor = Color.FromArgb("#6eb1e0");
                btn_down.IsEnabled = true;
                btn_down.BackgroundColor = Color.FromArgb("#6eb1e0");
                btn_right.IsEnabled = true;
                btn_right.BackgroundColor = Color.FromArgb("#6eb1e0");
                btn_left.IsEnabled = true;
                btn_left.BackgroundColor = Color.FromArgb("#6eb1e0");
            });
        };

        ble.adapter.DeviceDisconnected += (s, a) =>
        {
            MainThread.InvokeOnMainThreadAsync(async () => {
                btn_up.IsEnabled = false;
                btn_up.BackgroundColor = Color.FromArgb("#a6a6a6");
                btn_down.IsEnabled = false;
                btn_down.BackgroundColor = Color.FromArgb("#a6a6a6");
                btn_right.IsEnabled = false;
                btn_right.BackgroundColor = Color.FromArgb("#a6a6a6");
                btn_left.IsEnabled = false;
                btn_left.BackgroundColor = Color.FromArgb("#a6a6a6");
            });
        };

        ble.adapter.DeviceConnectionLost += (s, a) =>
        {
            btn_up.IsEnabled = false;
            btn_up.BackgroundColor = Color.FromArgb("#a6a6a6");
            btn_down.IsEnabled = false;
            btn_down.BackgroundColor = Color.FromArgb("#a6a6a6");
            btn_right.IsEnabled = false;
            btn_right.BackgroundColor = Color.FromArgb("#a6a6a6");
            btn_left.IsEnabled = false;
            btn_left.BackgroundColor = Color.FromArgb("#a6a6a6");
        };

    }

    protected async override void OnDisappearing()
    {
        base.OnDisappearing();
        ble.ConnectDisconnectDevice(false);  //disconencting from bluetooth device
        //await Shell.Current.GoToAsync(nameof(QRCodeScanner));
    }

    bool IsVibration = true;
    TimeSpan VibrateDuration = TimeSpan.FromMilliseconds(60); //setting time for vibration


    private void BtnVibration()
    {
        if (IsVibration)
        {
            Vibration.Default.Vibrate(VibrateDuration);
        }
    }

    private async void btn_up_Pressed(object sender, EventArgs e)
    {
        btn_up.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        ble.SendToESP32("F");
    }

    private void btn_up_Released(object sender, EventArgs e)
    {
        btn_up.BackgroundColor = Color.FromArgb("#6eb1e0");
        ble.SendToESP32("S");
    }

    private void btn_left_Pressed(object sender, EventArgs e)
    {
        btn_left.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        ble.SendToESP32("L");

    }

    private void btn_left_Released(object sender, EventArgs e)
    {
        btn_left.BackgroundColor = Color.FromArgb("#6eb1e0");
        ble.SendToESP32("S");
    }

    private void btn_right_Pressed(object sender, EventArgs e)
    {
        btn_right.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        ble.SendToESP32("R");
    }

    private void btn_right_Released(object sender, EventArgs e)
    {
        btn_right.BackgroundColor = Color.FromArgb("#6eb1e0");
        ble.SendToESP32("S");

    }

    private async void btn_down_Pressed(object sender, EventArgs e)
    {
        btn_down.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        ble.SendToESP32("B");
    }
    private void btn_down_Released(object sender, EventArgs e)
    {
        btn_down.BackgroundColor = Color.FromArgb("#6eb1e0");
        ble.SendToESP32("S");

    }

    private async void btn_vibrate_clicked(object sender, EventArgs e)
    {
        IsVibration = !IsVibration; //toggling vibration state
        if (IsVibration)
        {
            Vibration.Default.Vibrate(); //vibrate for 500ms
            btn_vibration.Opacity = 1;
        }
        else
        {
            btn_vibration.Opacity = 0.2;
        }

        string AlertMessage = IsVibration ? "Vibration turned ON" : "Vibration turned OFF";
        await Toast.Make(AlertMessage).Show();
    }
}