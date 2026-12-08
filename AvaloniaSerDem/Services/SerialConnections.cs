
using System;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;

namespace AvaloniaSerDem.Services;

public class SerialConnection : IDisposable
{
    private SerialPort? _port;
    private CancellationTokenSource? _cts;
    private Task? _readTask;


    public bool IsOpen
    {
        get
        {
            return _port != null && _port.IsOpen;
        }
    }

    public event Action<string>? LineReceived;
    public event Action<Exception>? ErrorOccurred;

    public void Open(string portName, int baudRate)
    {
        if (IsOpen)
        {
            Close();
        }

        _port = new SerialPort(portName, baudRate);
        _port.NewLine = "\n";
        _port.ReadTimeout = 500;
        _port.DtrEnable = true;

        _port.Open();

        _port.DiscardInBuffer();

        _cts = new CancellationTokenSource();

        _readTask = Task.Run(() => ReadLoop(_cts.Token));
    }

    public void Close()
    {
        _cts?.Cancel();
        _readTask?.Wait(TimeSpan.FromSeconds(1));
        _port?.Close();
        _port?.Dispose();
        _cts?.Dispose();

        _port = null;
        _cts = null;
        _readTask = null;
    }

    public void Send(string message)
    {
        if (_port == null || !IsOpen)
        {
            throw new InvalidOperationException("Port is not open");
        }
        _port.WriteLine(message);
    }

    public void Dispose()
    {
        Close();
    }

    private void ReadLoop(CancellationToken token)
    {

        while (!token.IsCancellationRequested)
        {
            try
            {
                string? line = _port?.ReadLine();
                if (line == null) continue;
                LineReceived?.Invoke(line);



            }
            catch (TimeoutException)
            {
                // Expected: loop will just continue
            }
            catch (IOException ex)
            {
                if (!token.IsCancellationRequested)
                {
                    ErrorOccurred?.Invoke(ex);
                    return;
                }

            }
            catch (InvalidOperationException ex)
            {
                if (!token.IsCancellationRequested)
                {
                    ErrorOccurred?.Invoke(ex);
                    return;
                }
            }

        }
    }
}
