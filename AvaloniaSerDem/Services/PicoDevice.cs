using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;
using System.Collections.Generic;
namespace AvaloniaSerDem.Services;

public class PicoDevice : IDisposable
{
    private const string ToSendMagic = "'";
    private const int HandshakeTimeoutSecs = 4;
    private const string ExpectedHandshakeMagic = "r";
    private const string LedCode = "l";
    private const string CodeListSensors = "S";
    private const string CodeListSensorsAnswer = "S;";

    private readonly SerialConnection _connection;
    private readonly SampleFactory _factory;
    private TaskCompletionSource<string>? _task;
    private TaskCompletionSource<string>? _sensorsTask;

    public event Action<Sample>? SampleReceived;
    public event Action<Exception>? ErrorOccurred;

    public PicoDevice(SerialConnection serialConnection, SampleFactory sampleFactory)
    {
        ArgumentNullException.ThrowIfNull(serialConnection);
         ArgumentNullException.ThrowIfNull(sampleFactory);
        _connection = serialConnection;
        _factory = sampleFactory;

        _connection.LineReceived += OnLineReceived;
        _connection.ErrorOccurred += OnErrorOccurred;


    }

    public async Task<IReadOnlyList<string>> ConnectAsync(string port, int baudrate)
    {

        await Task.Run(() => _connection.Open(port, baudrate));
        _task = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);

        try
        {
            await Task.Run(() => _connection.Send(ToSendMagic));
            await _task.Task.WaitAsync(TimeSpan.FromSeconds(HandshakeTimeoutSecs));
              _task = null;
            _sensorsTask = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            await Task.Run(() => _connection.Send(CodeListSensors));


            var sensorsListResult = await _sensorsTask.Task.WaitAsync(TimeSpan.FromSeconds(HandshakeTimeoutSecs));
           return sensorsListResult.Substring(CodeListSensorsAnswer.Length).Split(';').Select(s => s.Trim()).Where(s => !string.IsNullOrEmpty(s)).ToList();
        }
        catch (Exception)
        {
            await Task.Run(() => _connection.Close());
            throw;
        }
        finally
        {
            _task = null;
            _sensorsTask = null;
        }


    }

    public void Disconnect()
    {
        _connection.Close();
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
    public bool IsSupported(string code) {
        return _factory.IsSupported(code);
    }

    private void OnLineReceived(string line)
    {
        var time = Time.GetTime();
        var SensorsTaskLocal = _sensorsTask;
        var localTask = _task;
        if (localTask != null)
        {
            if (line.StartsWith(ExpectedHandshakeMagic))
            {
                localTask.TrySetResult(line);
            }
            return;
        }
        if(SensorsTaskLocal != null) {
            if (line.Trim().StartsWith(CodeListSensorsAnswer))
            {
                SensorsTaskLocal.TrySetResult(line.Trim());
            }
            return;
        }

        var sample = _factory.Create(line, time);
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
