using System;
using System.IO;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;

namespace AvaloniaSerDem.Services;

public class PicoDevice : IDisposable
{
    private const string ToSendMagic = "'";
    private const int HandshakeTimeoutSecs = 2;
    private const string ExpectedHandshakeMagic = "r";
    private const string LedCode = "l";
    private readonly SerialConnection _connection;
    private readonly SampleFactory _factory;
    private TaskCompletionSource<string>? _task;
    private volatile bool _isSampling;
    public event Action<Sample>? SampleReceived;
    public event Action<Exception>? ErrorOccurred;

    public PicoDevice()
    {
        _connection = new();
        _factory = new();

        _connection.LineReceived += OnLineReceived;
        _connection.ErrorOccurred += OnErrorOccurred;


    }

    public async Task ConnectAsync(string port, int baudrate, string sensorCode)
    {

        await Task.Run(() => _connection.Open(port, baudrate));
        _task = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            await Task.Run(() => _connection.Send(ToSendMagic));
            await _task.Task.WaitAsync(TimeSpan.FromSeconds(HandshakeTimeoutSecs));
            await Task.Run(() => _connection.Send(sensorCode));
        }
        catch (Exception)
        {
            await Task.Run(() => _connection.Close());
            throw;
        }
        finally
        {
            _task = null;
        }


    }

    public void Disconnect()
    {
        StopSampling();
        _connection.Close();
    }
    public void StartSampling()
    {
        _isSampling = true;
    }
    public void StopSampling()
    {
        _isSampling = false;
    }

    public async Task ToggleLed()
    {
        await Task.Run(() => _connection.Send(LedCode));
    }

    public async Task ChangeSensor(string code)
    {
        await Task.Run(() => _connection.Send(code));
    }
    public void Dispose()
    {
        Disconnect();
    }

    private void OnLineReceived(string line)
    {
        var localTask = _task;
        if (localTask != null)
        {
            if (line.StartsWith(ExpectedHandshakeMagic))
            {
                localTask.TrySetResult(line);
            }
            return;
        }

        if (!_isSampling) return;
        var sample = _factory.Create(line);
        if (sample == null)
        {
            return;
        }

        SampleReceived?.Invoke(sample);
    }

    private void OnErrorOccurred(Exception ex)
    {
        ErrorOccurred?.Invoke(ex);
    }
}
