using System;
using System.IO;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;

namespace AvaloniaSerDem.Services;

public class PicoDevice : IDisposable
{
    private const string ToSendMagic = "'";
    private const string StartingSensor = "L";
    private const int HandshakeTimeoutSecs = 2;
    private const string ExpectedHandshakeMagic = "r";
    private readonly SerialConnection _connection;
    private readonly SampleFactory _factory;
    private TaskCompletionSource<string>? _task;
    public event Action<Sample>? SampleReceived;
    public event Action<Exception>? ErrorOccurred;

    public PicoDevice()
    {
        _connection = new();
        _factory = new();

        _connection.LineReceived += OnLineReceived;
        _connection.ErrorOccurred += OnErrorOccurred;


    }

    public async Task ConnectAsync(string port, int baudrate)
    {

        _connection.Open(port, baudrate);
        _task = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            _connection.Send(ToSendMagic);
            await _task.Task.WaitAsync(TimeSpan.FromSeconds(HandshakeTimeoutSecs));
            _connection.Send(StartingSensor);
        }
        catch (IOException)
        {
            _connection.Close();
            throw;
        }

        catch (TimeoutException)
        {
            _connection.Close();
            throw;
        }
        finally
        {
            _task = null;
        }


    }

    public void Disconnect()
    {
        _connection.Close();
    }
    public void StartSampling()
    {

    }
    public void StopSampling()
    {

    }
    public void LedOn()
    {

    }
    public void LedOff()
    {

    }

    public void ChangeSensor(string code) {
        _connection.Send(code);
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
