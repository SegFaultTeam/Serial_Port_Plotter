using System;
using System.Collections.Generic;
using System.Threading.Channels;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;

namespace AvaloniaSerDem.Services;

public class SampleRecorder {
    private readonly PicoDevice _device;
    private readonly ISampleRepository _sampleRepository;
    private readonly Channel<Sample> _channel;
    private Task? _task;

    public event Action<Exception>? ErrorOccurred;
    public event Action? SuccsessOccured;

    public SampleRecorder(PicoDevice device, ISampleRepository sampleRepository)
    {
        ArgumentNullException.ThrowIfNull(device);
        ArgumentNullException.ThrowIfNull(sampleRepository);
        _device = device;
        _sampleRepository = sampleRepository;
        _channel = Channel.CreateUnbounded<Sample>();
        _device.SampleReceived += OnSampleReceived;
    }

    private void OnSampleReceived(Sample sample)
    {
        _channel.Writer.TryWrite(sample);
    }

    public void Start()
    {
        _task = Task.Run(() => RunAsync());
    }

    private async Task RunAsync()
    {
        try {
            await _sampleRepository.CreateDatabaseAsync();
            SuccsessOccured?.Invoke();
        } catch(Exception ex) {
            ErrorOccurred?.Invoke(ex);
        }
        while (await _channel.Reader.WaitToReadAsync())
        {
            List<Sample> samples = new();
            while (_channel.Reader.TryRead(out var sample))
            {
                samples.Add(sample);

            }

            try
            {
                await _sampleRepository.SaveSamplesAsync(samples);
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke(ex);
            }
        }
    }
    public async Task StopAsync() {
        _device.SampleReceived -= OnSampleReceived;
        _channel.Writer.TryComplete();
        if (_task != null)
        {
            await _task;
        }

    }

}
