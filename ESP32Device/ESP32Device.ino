#include <BLEDevice.h>
#include <BLE2902.h> //Client Characteristic Configuration Descriptor)
#include "esp_mac.h"

#define SERVICE_UUID           "6E400001-B5A3-F393-E0A9-E50E24DCCA9E"  // UART service UUID
#define CHARACTERISTIC_UUID_RX "6E400002-B5A3-F393-E0A9-E50E24DCCA9E"
#define CHARACTERISTIC_UUID_TX "6E400003-B5A3-F393-E0A9-E50E24DCCA9E"

unsigned long previousMillis = 0;
const long interval = 3000;  // 3 seconds interval
uint8_t  batteryLevel = 100;  //the fake battery level to be sent to client

BLEServer *pServer = NULL;
BLECharacteristic *pTxCharacteristic;
BLECharacteristic *pRxCharacteristic;
bool deviceConnected = false;
bool oldDeviceConnected = false;
bool first_connect = true;

class MyServerCallbacks : public BLEServerCallbacks {
  void onConnect(BLEServer *pServer) {
    deviceConnected = true;
    Serial.println("Device Connected Successfully");
  };
  void onDisconnect(BLEServer *pServer) {
    deviceConnected = false;
    Serial.println("Device Disconnected !!!");
  }
};

class RXCallbacks : public BLECharacteristicCallbacks {
  void onWrite(BLECharacteristic *pCharacteristic){
  String rxValue = pCharacteristic->getValue().c_str();

    if(rxValue.length() > 0) {
      Serial.print("Recieved : ");
      Serial.println(rxValue);  //send to the Laptop
    }
  }  
};

void setup() {
  Serial.begin(115200);

  BLEDevice::init("ESP32 BLE Device");  // Create the BLE Device

  pServer = BLEDevice::createServer();  // Create the BLE Server
  
  pServer->setCallbacks(new MyServerCallbacks()); //Connecting callbacks to the BLE Device

  BLEService *pService = pServer->createService(SERVICE_UUID);  // Create the BLE Service

  //Create the TX characteristic to send data to client
  pTxCharacteristic = pService->createCharacteristic(CHARACTERISTIC_UUID_TX, BLECharacteristic::PROPERTY_NOTIFY);
   
  pTxCharacteristic->addDescriptor(new BLE2902()); //adding the Descriptor for the Tx characteristic for the notify property to work well
  

  //Create the RX characteristic to recieve data from client
  pRxCharacteristic = pService->createCharacteristic(CHARACTERISTIC_UUID_RX, BLECharacteristic::PROPERTY_WRITE);

  pRxCharacteristic->setCallbacks(new RXCallbacks()); //connecting callbacks for the RX characteristic
  
  pService->start();   // Start the service

  pServer->getAdvertising()->start(); // Start advertising
  Serial.println("Waiting a client connection to notify...");
  
  printMacAddress(); 
}

void loop() {  
  if (deviceConnected) {
    if(first_connect) first_connect = false;
    
    unsigned long currentMillis = millis();
    
    // Check if 3 seconds have passed
    if (currentMillis - previousMillis >= interval) {
      previousMillis = currentMillis;  // Save the last time we sent data
      pTxCharacteristic->setValue(&batteryLevel, 1);
      pTxCharacteristic->notify();
      // Prepare the data to send
      batteryLevel--;
      delay(10);  // bluetooth stack will go into congestion, if too many packets are sent
    }
  } 
  // disconnecting
  if (!deviceConnected && oldDeviceConnected){
    first_connect = true;
    delay(500);                   // give the bluetooth stack the chance to get things ready
    pServer->startAdvertising();  // restart advertising
    Serial.println("start advertising");
    oldDeviceConnected = deviceConnected;
  }
  // connecting
  if (deviceConnected && !oldDeviceConnected) {
    oldDeviceConnected = deviceConnected;
  }
}

void printMacAddress(){
  uint8_t mac[6] = {0};
  esp_err_t ret = ESP_OK;
  ret = esp_read_mac(mac, ESP_MAC_EFUSE_FACTORY);
  if (ret != ESP_OK){
    Serial.printf("Failed to get base MAC address from EFUSE BLK0. (%s)", esp_err_to_name(ret));
  }
  else{
    Serial.printf("MAC %02X%02X%02X%02X%02X%02X\n", mac[0], mac[1], mac[2], mac[3], mac[4], mac[5]+2);
  }
}
