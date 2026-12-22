using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AvaloniaSerDem.Models;

namespace AvaloniaSerDem.Services;

public interface ISampleRepository {
    Task CreateDatabaseAsync();
    Task SaveSamplesAsync(IReadOnlyList<Sample> samples);
    Task<IReadOnlyList<Sample>> GetSamplesForPeriodAsync(DateTime start, DateTime end, string SensorName);
    Task<IReadOnlyList<SensorStatistics>> GetStatsForPeriodAsync(DateTime start, DateTime end);
    Task<IReadOnlyList<string>> GetSensorsListAsync();
}
