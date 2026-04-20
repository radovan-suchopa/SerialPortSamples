# SerialPortSamples Documentation

## Overview

`SerialPortSamples` is a C# class that provides a wrapper around `System.IO.Ports.SerialPort`
 for simplified serial port communication. It implements the `IDisposable` interface for proper 
 resource management and includes comprehensive error handling.

## Namespace

```csharp
namespace CodeChallenge
```

## Features

- **Configurable Connection**: Supports custom port name, baud rate, parity, data bits, and stop bits
- **Resource Management**: Implements `IDisposable` pattern for proper cleanup
- **Error Handling**: Comprehensive exception handling with colored console error output
- **Event Support**: Configurable data received event handlers
- **Timeout Configuration**: Built-in read/write timeouts (1000ms default)

## Class Definition

```csharp
internal class SerialPortSamples : IDisposable
```

## Constructor

```csharp
public SerialPortSamples(
    string portName, 
    int baudRate = 9600, 
    Parity parity = Parity.None, 
    int dataBits = 8, 
    StopBits stopBits = StopBits.One)
```

### Parameters

| Parameter | Type | Default | Description |
|-----------|------|---------|-------------|
| `portName` | `string` | (required) | The name of the serial port (e.g., "COM1", "/dev/ttyUSB0") |
| `baudRate` | `int` | 9600 | The baud rate for communication |
| `parity` | `Parity` | Parity.None | The parity checking protocol |
| `dataBits` | `int` | 8 | The number of data bits per byte |
| `stopBits` | `StopBits` | StopBits.One | The number of stop bits |

## Properties

| Property | Type | Description |
|----------|------|-------------|
| `IsOpen` | `bool` | Gets whether the serial port is currently open |
| `PortName` | `string` | Gets the name of the serial port |

## Methods

### Open

```csharp
public bool Open()
```

Opens the serial port connection.

**Returns**: `true` if the port was opened successfully or is already open; `false` otherwise.

**Example**:
```csharp
var serialPort = new SerialPortSamples("COM3");
if (serialPort.Open())
{
    Console.WriteLine("Port opened successfully");
}
```

---

### Close

```csharp
public void Close()
```

Closes the serial port connection if it is open.

**Example**:
```csharp
serialPort.Close();
```

---

### SendStopScanningSignal

```csharp
public void SendStopScanningSignal()
```

Sends a stop scanning signal to an IO Board. This method sends a specific protocol sequence:
1. STX (0x02) + "W1" + ETX (0x03) - turns relay ON
2. 500ms delay
3. STX (0x02) + "W0" + ETX (0x03) - turns relay OFF

**Protocol Format**:
```
[STX][W][1][ETX] -> Wait 500ms -> [STX][W][0][ETX]
```

**Example**:
```csharp
serialPort.SendStopScanningSignal();
```

---

### SendData

```csharp
public void SendData(byte[] data)
```

Sends raw byte data to the serial port.

**Parameters**:
- `data`: The byte array to send

**Example**:
```csharp
byte[] data = new byte[] { 0x01, 0x02, 0x03, 0x04 };
serialPort.SendData(data);
```

---

### SendString

```csharp
public void SendString(string data)
```

Sends a string to the serial port followed by a newline.

**Parameters**:
- `data`: The string to send

**Example**:
```csharp
serialPort.SendString("Hello World");
```

---

### ReadData

```csharp
public string? ReadData()
```

Reads all available data from the serial port.

**Returns**: The data read from the port as a string, or `null` if no data is available or an error occurs.

**Example**:
```csharp
string? data = serialPort.ReadData();
if (data != null)
{
    Console.WriteLine($"Received: {data}");
}
```

---

### ReadLine

```csharp
public string? ReadLine()
```

Reads a line from the serial port (up to the newline character).

**Returns**: The line read from the port, or `null` if a timeout occurs or an error happens.

**Example**:
```csharp
string? line = serialPort.ReadLine();
if (line != null)
{
    Console.WriteLine($"Line received: {line}");
}
```

---

### GetAvailablePorts (Static)

```csharp
public static string[] GetAvailablePorts()
```

Gets the list of available serial ports on the system.

**Returns**: An array of port names.

**Example**:
```csharp
string[] ports = SerialPortSamples.GetAvailablePorts();
foreach (var port in ports)
{
    Console.WriteLine($"Available port: {port}");
}
```

---

### SetDataReceivedHandler

```csharp
public void SetDataReceivedHandler(SerialDataReceivedEventHandler handler)
```

Configures an event handler for data received events.

**Parameters**:
- `handler`: The event handler to attach

**Example**:
```csharp
serialPort.SetDataReceivedHandler((sender, args) =>
{
    var port = (SerialPort)sender;
    Console.WriteLine($"Data received: {port.ReadExisting()}");
});
```

---

### RemoveDataReceivedHandler

```csharp
public void RemoveDataReceivedHandler(SerialDataReceivedEventHandler handler)
```

Removes a previously attached data received event handler.

**Parameters**:
- `handler`: The event handler to remove

---

### Dispose

```csharp
public void Dispose()
```

Releases all resources used by the `SerialPortSamples` instance. Implements the `IDisposable` pattern.

**Example**:
```csharp
using (var serialPort = new SerialPortSamples("COM3"))
{
    serialPort.Open();
    // ... use the port
} // Automatically disposed here
```

## Usage Examples

### Basic Usage

```csharp
using (var serialPort = new SerialPortSamples("COM3", 115200))
{
    if (serialPort.Open())
    {
        serialPort.SendString("AT");
        Thread.Sleep(100);
        string? response = serialPort.ReadData();
        Console.WriteLine($"Response: {response}");
    }
}
```

### With Custom Settings

```csharp
using (var serialPort = new SerialPortSamples(
    portName: "COM3",
    baudRate: 115200,
    parity: Parity.Even,
    dataBits: 7,
    stopBits: StopBits.Two))
{
    serialPort.Open();
    // ... communicate with device
}
```

### Event-Driven Reading

```csharp
using (var serialPort = new SerialPortSamples("COM3"))
{
    serialPort.Open();
    
    SerialDataReceivedEventHandler handler = (sender, args) =>
    {
        var sp = (SerialPort)sender;
        string data = sp.ReadExisting();
        Console.WriteLine($"Received: {data}");
    };
    
    serialPort.SetDataReceivedHandler(handler);
    
    // Keep the application running to receive data
    Console.WriteLine("Press any key to exit...");
    Console.ReadKey();
    
    serialPort.RemoveDataReceivedHandler(handler);
}
```

### Discovering Available Ports

```csharp
string[] ports = SerialPortSamples.GetAvailablePorts();
Console.WriteLine("Available serial ports:");
foreach (var port in ports)
{
    Console.WriteLine($"  - {port}");
}
```

## Error Handling

The class includes built-in error handling:
- Errors are displayed in red text in the console
- All methods catch and handle exceptions internally
- Methods return `null` or `false` on failure rather than throwing exceptions to the caller

## Timeout Settings

- **Read Timeout**: 1000ms (1 second)
- **Write Timeout**: 1000ms (1 second)

These are set in the constructor and can be modified by accessing the underlying `SerialPort` object if needed.

## Dependencies

- `System.IO.Ports` - .NET namespace for serial port communication
- `System.Text` - For encoding operations

## Notes

- The class is marked as `internal`, meaning it's only accessible within the same assembly
- The class implements the full dispose pattern including a finalizer
- Always use the `using` statement or explicitly call `Dispose()` to ensure proper cleanup
- The `SendStopScanningSignal()` method is designed for a specific IO Board protocol and may need modification for different devices

