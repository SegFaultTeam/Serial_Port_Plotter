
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

    private readonly object _sync = new();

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
        Close();
        lock (_sync)
        {
            _port = new SerialPort(portName, baudRate);
            _port.NewLine = "\n";
            _port.ReadTimeout = 500;
            _port.WriteTimeout = 500;
            //_port.DtrEnable = true;

            _port.Open();

            _port.DiscardInBuffer();

            _cts = new CancellationTokenSource();
            var cts = _cts;
            var port = _port;
            _readTask = Task.Run(() => ReadLoop(cts.Token, port));
        }
    }

    public void Close()
    {
        SerialPort? port = null;
        CancellationTokenSource? cts = null;
        Task? task = null;
        lock (_sync)
        {
            port = _port;
            cts = _cts;
            task = _readTask;
            _port = null;
            _readTask = null;
            _cts = null;

        }

        if (port == null)
        {
            return;
        }
        cts?.Cancel();
        try
        {
            port.DtrEnable = false;
        }
        catch (Exception)
        {

        }
        try
        {
            task?.Wait(TimeSpan.FromSeconds(1));
        }
        catch (Exception)
        {

        }

        try
        {
            port?.DiscardOutBuffer();

        }
        catch (Exception)
        {

        }
        try
        {
            port?.Close();
        }
        catch (Exception)
        {

        }
        try
        {
            port?.Dispose();
        }
        catch (Exception)
        {

        }
        try
        {
            cts?.Dispose();
        }
        catch (Exception)
        {

        }

    }

    public void Send(string message)
    {
        var port = _port;
        if (port == null || !IsOpen)
        {
            throw new InvalidOperationException("Port is not open");
        }
        port.WriteLine(message);
    }

    public void Dispose()
    {
        Close();
    }

    private void ReadLoop(CancellationToken token, SerialPort port)
    {

        while (!token.IsCancellationRequested)
        {
            try
            {
                string? line = port?.ReadLine();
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
