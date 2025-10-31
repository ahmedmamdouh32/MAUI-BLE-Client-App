using CommunityToolkit.Maui.Alerts;
using Plugin.BLE;
using Plugin.BLE.Abstractions;
using Plugin.BLE.Abstractions.Contracts;
using System.ComponentModel;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;

namespace MobileAppBLE
{
    class BLE
    {
        
        public IAdapter adapter = null;
        IService service = null;
        ICharacteristic characteristic_UART_RX = null;
        public ICharacteristic characteristic_UART_TX = null;

        public IBluetoothLE ble;
        public BluetoothState state;

        public string deviceId = "00000000-0000-0000-0000-0";
        string service_UART_UUID = "6E400001-B5A3-F393-E0A9-E50E24DCCA9E"; //UUID -> Universal Unique Identifier
        string characteristic_UART_RX_UUID = "6E400002-B5A3-F393-E0A9-E50E24DCCA9E";
        string characteristic_UART_TX_UUID = "6E400003-B5A3-F393-E0A9-E50E24DCCA9E";

        public BLE()
        {
            //RequestPermissions();
            adapter = CrossBluetoothLE.Current.Adapter; //adapter to access Bleutooth chip
            adapter.DeviceDiscovered += (s, a) =>
            {
            };

            adapter.DeviceConnected += (s, a) =>
            {
                MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Cart Connected").Show());
            };

            adapter.DeviceDisconnected += (s, a) =>
            {
                MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Cart Disconnected").Show());
            };

            adapter.DeviceConnectionLost += (s, a) =>
            {
                MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Cart Connection Lost").Show());
            };

            ble = CrossBluetoothLE.Current;
            state = ble.State;
        }

        //private async void RequestPermissions() //permissions for location
        //{
        //    PermissionStatus status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();
        //    if (status != PermissionStatus.Granted)
        //    {
        //        status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
        //    }
        //}

        public async Task<bool> ConnectDisconnectDevice(bool connect_option)
        {
            bool connected = false;
            try
            {
                //var ble = CrossBluetoothLE.Current;
                if (ble.State == BluetoothState.On)
                {
                    //var adapter = CrossBluetoothLE.Current.Adapter;
                    //adapter.ScanTimeout = 5000;
                    IDevice device = await adapter.ConnectToKnownDeviceAsync(Guid.Parse(deviceId), new ConnectParameters(true), new CancellationToken());

                    //var permissionStatus = await Permissions.CheckStatusAsync<Permissions.Bluetooth>();

                    //if (permissionStatus == PermissionStatus.Granted)
                    //{
                    if (connect_option == true)
                        {
                            if (await FindService())
                            {
                                if (await FindCharacteristics())
                                {
                                   connected = true;
                                }
                                else
                                {
                                    //left blank
                                }
                            }
                        }
                        else
                        {
                            await adapter.DisconnectDeviceAsync(adapter.ConnectedDevices[0]);
                        }
                    //}
                    //else
                    //{
                    //    var st = await Permissions.RequestAsync<Permissions.Bluetooth>(); //request permissions again
                    //}
                }
                else
                {
                    await MainThread.InvokeOnMainThreadAsync(() => Toast.Make("Turn On Bluetooth").Show());
                }
            }
            catch (Exception ex)
            {
                //left blank
            }
            return connected;
        }

        private async Task<bool> FindService()
        {
            bool ServiceFound = false;
            try
            {
                CancellationToken cancel = new CancellationToken();
                service = await adapter.ConnectedDevices[0].GetServiceAsync(Guid.Parse(service_UART_UUID), cancel);
                if (service != null)
                {
                    ServiceFound = true;
                    Console.WriteLine($"Service Found : {service}");
                }
                else
                {
                    ServiceFound = false;
                    Console.WriteLine("No Service Found");
                }
            }
            catch (Exception ex)
            {
            }
            return ServiceFound;
        }

        private async Task<bool> FindCharacteristics()
        {
            bool CharacteristicFound = false;
            try
            {
                Task<ICharacteristic>[] tasks = { service.GetCharacteristicAsync(Guid.Parse(characteristic_UART_RX_UUID)), service.GetCharacteristicAsync(Guid.Parse(characteristic_UART_TX_UUID)) };
                var completedTasks = await Task.WhenAll(tasks);
                characteristic_UART_RX = completedTasks[0];
                characteristic_UART_TX = completedTasks[1];
                if (characteristic_UART_RX != null && characteristic_UART_TX != null)
                {
                    characteristic_UART_TX.ValueUpdated += (o, args) =>
                    {
                        var bytes = args.Characteristic.Value;
                        if (bytes?.Length > 0)
                        {
                            MainThread.InvokeOnMainThreadAsync(() =>Toast.Make($"Received: {(int)bytes[0]}").Show());
                        }
                    };
                    await characteristic_UART_TX.StartUpdatesAsync(); //activating notification for the Tx characteristic
                    CharacteristicFound = true;
                }
                else
                {
                    CharacteristicFound = false;
                }
            }
            catch (Exception ex)
            {
                //left blank
            }
            return CharacteristicFound;
        }

        //public void S_ValueUpdated(object sender, Plugin.BLE.Abstractions.EventArgs.CharacteristicUpdatedEventArgs e)
        //{
        //    try
        //    {
        //        string str = e.Characteristic.StringValue.TrimEnd();
        //        Console.WriteLine($"***** ****** ***** received value from esp32 {str}");
        //        MainThread.InvokeOnMainThreadAsync(() => Toast.Make($"received {str}").Show());

        //    }
        //    catch (Exception ex)
        //    {
        //        //left blank
        //    }
        //}
        public async void SendToESP32(string data)
        {
            try
            {
                await characteristic_UART_RX.WriteAsync(Encoding.ASCII.GetBytes(data));
            }
            catch (Exception ex)
            {
                //left blank
            }
        }
    }
}
