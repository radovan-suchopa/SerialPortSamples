using System;
using System.IO.Ports;
using System.Text;

namespace CodeChallenge
{
    internal class SerialPortSamples : IDisposable
    {
        private SerialPort IO_Board;
        private bool _disposed = false;

        public SerialPortSamples(string portName, int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            IO_Board = new SerialPort(portName, baudRate, parity, dataBits, stopBits)
            {
                ReadTimeout = 1000,
                WriteTimeout = 1000
            };
        }

        /// <summary>
        /// Opens the serial port connection
        /// </summary>
        public bool Open()
        {
            try
            {
                if (!IO_Board.IsOpen)
                {
                    IO_Board.Open();
                    Console.WriteLine($"Serial port {IO_Board.PortName} opened successfully.");
                    return true;
                }
                else
                {
                    Console.WriteLine($"Serial port {IO_Board.PortName} is already open.");
                    return true;
                }
            }
            catch (Exception ex)
            {
                LogError($"Failed to open {IO_Board.PortName}: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// Closes the serial port connection
        /// </summary>
        public void Close()
        {
            try
            {
                if (IO_Board.IsOpen)
                {
                    IO_Board.Close();
                    Console.WriteLine($"Serial port {IO_Board.PortName} closed.");
                }
            }
            catch (Exception ex)
            {
                LogError($"Failed to close {IO_Board.PortName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a stop scanning signal to the IO Board
        /// </summary>
        public void SendStopScanningSignal()
        {
            try
            {
                if (IO_Board.IsOpen)
                {
                    // Write W1 to OUT (turn relay ON)
                    byte[] STX = [0x02];
                    byte[] ETX = [0x03];
                    byte[] command = Encoding.ASCII.GetBytes("W");
                    byte[] relay = Encoding.ASCII.GetBytes("1");

                    IO_Board.Write(STX, 0, 1);
                    IO_Board.Write(command, 0, 1);
                    IO_Board.Write(relay, 0, 1);
                    IO_Board.Write(ETX, 0, 1);

                    Thread.Sleep(500);

                    // Write W0 to OUT (turn relay OFF)
                    command = Encoding.ASCII.GetBytes("W");
                    relay = Encoding.ASCII.GetBytes("0");

                    IO_Board.Write(STX, 0, 1);
                    IO_Board.Write(command, 0, 1);
                    IO_Board.Write(relay, 0, 1);
                    IO_Board.Write(ETX, 0, 1);

                    Console.WriteLine("Stop scanning signal sent successfully.");
                }
                else
                {
                    LogError(string.Format("{0} IS CLOSED", IO_Board.PortName));
                }
            }
            catch (Exception exc)
            {
                LogError(string.Format("{0} {1}", IO_Board.PortName, exc.Message));
            }
        }

        /// <summary>
        /// Sends raw data to the serial port
        /// </summary>
        /// <param name="data">Data to send</param>
        public void SendData(byte[] data)
        {
            try
            {
                if (IO_Board.IsOpen)
                {
                    IO_Board.Write(data, 0, data.Length);
                    Console.WriteLine($"Sent {data.Length} bytes to {IO_Board.PortName}");
                }
                else
                {
                    LogError($"{IO_Board.PortName} IS CLOSED");
                }
            }
            catch (Exception ex)
            {
                LogError($"{IO_Board.PortName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Sends a string to the serial port
        /// </summary>
        /// <param name="data">String to send</param>
        public void SendString(string data)
        {
            try
            {
                if (IO_Board.IsOpen)
                {
                    IO_Board.WriteLine(data);
                    Console.WriteLine($"Sent: {data}");
                }
                else
                {
                    LogError($"{IO_Board.PortName} IS CLOSED");
                }
            }
            catch (Exception ex)
            {
                LogError($"{IO_Board.PortName}: {ex.Message}");
            }
        }

        /// <summary>
        /// Reads available data from the serial port
        /// </summary>
        /// <returns>The data read from the port</returns>
        public string? ReadData()
        {
            try
            {
                if (IO_Board.IsOpen && IO_Board.BytesToRead > 0)
                {
                    return IO_Board.ReadExisting();
                }
                else if (!IO_Board.IsOpen)
                {
                    LogError($"{IO_Board.PortName} IS CLOSED");
                }
            }
            catch (Exception ex)
            {
                LogError($"{IO_Board.PortName}: {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Reads a line from the serial port
        /// </summary>
        /// <returns>The line read from the port</returns>
        public string? ReadLine()
        {
            try
            {
                if (IO_Board.IsOpen)
                {
                    return IO_Board.ReadLine();
                }
                else
                {
                    LogError($"{IO_Board.PortName} IS CLOSED");
                }
            }
            catch (TimeoutException)
            {
                Console.WriteLine("Read timeout - no data received");
            }
            catch (Exception ex)
            {
                LogError($"{IO_Board.PortName}: {ex.Message}");
            }
            return null;
        }

        /// <summary>
        /// Gets the list of available serial ports on the system
        /// </summary>
        /// <returns>Array of port names</returns>
        public static string[] GetAvailablePorts()
        {
            return SerialPort.GetPortNames();
        }

        /// <summary>
        /// Gets whether the serial port is currently open
        /// </summary>
        public bool IsOpen => IO_Board.IsOpen;

        /// <summary>
        /// Gets the port name
        /// </summary>
        public string PortName => IO_Board.PortName;

        /// <summary>
        /// Logs an error message
        /// </summary>
        /// <param name="message">Error message to log</param>
        private void LogError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"ERROR: {message}");
            Console.ResetColor();
        }

        /// <summary>
        /// Configures data received event handler
        /// </summary>
        /// <param name="handler">Event handler for data received</param>
        public void SetDataReceivedHandler(SerialDataReceivedEventHandler handler)
        {
            IO_Board.DataReceived += handler;
        }

        /// <summary>
        /// Removes data received event handler
        /// </summary>
        /// <param name="handler">Event handler to remove</param>
        public void RemoveDataReceivedHandler(SerialDataReceivedEventHandler handler)
        {
            IO_Board.DataReceived -= handler;
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    Close();
                    IO_Board?.Dispose();
                }
                _disposed = true;
            }
        }

        ~SerialPortSamples()
        {
            Dispose(false);
        }
    }
}