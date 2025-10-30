namespace MobileAppBLE;

public partial class QRCodeScanner : ContentPage
{
    public QRCodeScanner()
    {
        InitializeComponent();
        RequestCameraPermissions();
        barcodeReader.Options = new ZXing.Net.Maui.BarcodeReaderOptions
        {
            Formats = ZXing.Net.Maui.BarcodeFormat.QrCode,
            AutoRotate = true,
            Multiple = false
        };
    }

    private void barcodeReader_BarcodesDetected(object sender, ZXing.Net.Maui.BarcodeDetectionEventArgs e)
    {
        barcodeReader.IsEnabled = false;
        barcodeReader.IsDetecting = false;
        var first = e.Results?.FirstOrDefault();
        if (first is null)
        {
            return;
        }
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            var user_choice = await DisplayAlert("Barcode Detected", first.Value, "Connect", "Cancel");

            if (user_choice == true)
            {
                await Navigation.PushAsync(new Navigation(first.Value));
            }
            else
            {
                barcodeReader.IsEnabled = true;
                barcodeReader.IsDetecting = true;
            }
        });
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        barcodeReader.IsDetecting = false;
        barcodeReader.IsEnabled = false;
    }

    protected async override void OnAppearing()
    {
        base.OnDisappearing();
        barcodeReader.IsDetecting = true;
        barcodeReader.IsEnabled = true;
    }

    private async void RequestCameraPermissions() //permissions for Camera
    {
        PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.Camera>();
        if (status != PermissionStatus.Granted)
        {
            status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Navigation.PopAsync();
            }
        }
    }
}