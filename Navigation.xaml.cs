using CommunityToolkit.Maui.Alerts;
namespace MobileAppBLE;

public partial class Navigation : ContentPage
{
    BLE myBLE;
    bool first_connect = false;

    public Navigation(string QR_Scanned_MAC_ADDRESS)
    {
        InitializeComponent();
        myBLE = new BLE();

        btn_up.IsEnabled = false;
        btn_up.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_down.IsEnabled = false;
        btn_down.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_right.IsEnabled = false;
        btn_right.BackgroundColor = Color.FromArgb("#a6a6a6");
        btn_left.IsEnabled = false;
        btn_left.BackgroundColor = Color.FromArgb("#a6a6a6");

        myBLE.deviceId = $"00000000-0000-0000-0000-{QR_Scanned_MAC_ADDRESS}";



        myBLE.ble.StateChanged += (s, e) =>
        {
            if(e.NewState == Plugin.BLE.Abstractions.Contracts.BluetoothState.Off)
            {
                MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Toast.Make("Bluetooth turned off").Show();
                    btn_up.IsEnabled = false;
                    btn_up.BackgroundColor = Color.FromArgb("#a6a6a6");
                    btn_down.IsEnabled = false;
                    btn_down.BackgroundColor = Color.FromArgb("#a6a6a6");
                    btn_right.IsEnabled = false;
                    btn_right.BackgroundColor = Color.FromArgb("#a6a6a6");
                    btn_left.IsEnabled = false;
                    btn_left.BackgroundColor = Color.FromArgb("#a6a6a6");

                });
            }
            else if (e.NewState == Plugin.BLE.Abstractions.Contracts.BluetoothState.On)
            {
                MainThread.InvokeOnMainThreadAsync(async () =>
                {
                    await Toast.Make("Bluetooth turned on").Show();
                    //btn_up.IsEnabled = true;
                    //btn_up.BackgroundColor = Color.FromArgb("#6eb1e0");
                    //btn_down.IsEnabled = true;
                    //btn_down.BackgroundColor = Color.FromArgb("#6eb1e0");
                    //btn_right.IsEnabled = true;
                    //btn_right.BackgroundColor = Color.FromArgb("#6eb1e0");
                    //btn_left.IsEnabled = true;
                    //btn_left.BackgroundColor = Color.FromArgb("#6eb1e0");
                    //await myBLE.characteristic_UART_TX.StartUpdatesAsync(); //activating notification for the Tx characteristic
                    if(first_connect == true)
                    {
                        await myBLE.ConnectDisconnectDevice(true); //reconnect after bluetooth closing
                        await MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Connected Successfully").Show());
                    }

                });
            }
        };

        myBLE.adapter.DeviceConnected += (s, a) =>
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
                if (first_connect == true)
                {
                    //await myBLE.ConnectDisconnectDevice(true); //reconnect after bluetooth closing
                    //await MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Connected Successfully").Show());
                    await myBLE.characteristic_UART_TX.StartUpdatesAsync(); //activating notification for the Tx characteristic

                }
            });

        };

        myBLE.adapter.DeviceDisconnected += (s, a) =>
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

        myBLE.adapter.DeviceConnectionLost += (s, a) =>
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


    protected async override void OnAppearing()
    {
        await Task.Delay(1000); //delay for system stability
        await MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Connecting to ESP32").Show());
        base.OnAppearing();
        if(await myBLE.ConnectDisconnectDevice(true))
        {
            first_connect = true;
        }
    }
    protected async override void OnDisappearing()
    {
        base.OnDisappearing();
        await myBLE.ConnectDisconnectDevice(false);  //disconencting from bluetooth device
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

    private void btn_up_Pressed(object sender, EventArgs e)
    {
        btn_up.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        myBLE.SendToESP32("F");
    }

    private void btn_up_Released(object sender, EventArgs e)
    {
        btn_up.BackgroundColor = Color.FromArgb("#6eb1e0");
        myBLE.SendToESP32("S");
    }

    private void btn_left_Pressed(object sender, EventArgs e)
    {
        btn_left.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        myBLE.SendToESP32("L");

    }

    private void btn_left_Released(object sender, EventArgs e)
    {
        btn_left.BackgroundColor = Color.FromArgb("#6eb1e0");
        myBLE.SendToESP32("S");
    }

    private void btn_right_Pressed(object sender, EventArgs e)
    {
        btn_right.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        myBLE.SendToESP32("R");
    }

    private void btn_right_Released(object sender, EventArgs e)
    {
        btn_right.BackgroundColor = Color.FromArgb("#6eb1e0");
        myBLE.SendToESP32("S");

    }

    private void btn_down_Pressed(object sender, EventArgs e)
    {
        btn_down.BackgroundColor = Color.FromArgb("#723FEC");
        BtnVibration();
        myBLE.SendToESP32("B");
    }
    private void btn_down_Released(object sender, EventArgs e)
    {
        btn_down.BackgroundColor = Color.FromArgb("#6eb1e0");
        myBLE.SendToESP32("S");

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