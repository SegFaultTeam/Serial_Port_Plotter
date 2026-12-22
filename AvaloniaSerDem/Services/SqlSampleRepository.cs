using AvaloniaSerDem.Services;
using Microsoft.Data.Sqlite;

class SqlSampleRepository : ISampleRepository
{
    private string _DBconnectionsrc = "Data Source=pico.db";
    
    Task CreateDatabaseAsync()
    {
            
    }
    Task SaveSamplesAsync(IReadOnlyList<Sample> samples)
    {
        
    }
    Task<IReadOnlyList<Sample>> GetSamplesForPeriodAsync(DateTime start, DateTime end, string SensorName)
    {
        
    }
    Task<IReadOnlyList<SensorStatistics>> GetStatsForPeriodAsync(DateTime start, DateTime end)
    {
        
    }
    Task<IReadOnlyList<string>> GetSensorsListAsync()
    {
        
    }
}