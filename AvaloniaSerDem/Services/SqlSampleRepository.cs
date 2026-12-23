using Microsoft.Data.Sqlite;
using System.Threading.Tasks;

using System;
using System.Collections.Generic;
using AvaloniaSerDem.Models;
namespace AvaloniaSerDem.Services;
class SqlSampleRepository : ISampleRepository
{
    private string _DBconnectionsrc = "Data Source=pico.db;Foreign Keys=True;";
    
    public async Task CreateDatabaseAsync()
    {
        await using var connection = new SqliteConnection(_DBconnectionsrc);    
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            CREATE Table if NOT EXISTS SensorType(
                SensorTypeId integer PRIMARY key autoincrement,
                Code text not null UNIQUE,
                Name text not null,
                Unit text not null
            );
            CREATE Table if NOT EXISTS Device(
                DeviceId integer PRIMARY key autoincrement,
                Name text not null
            );
            CREATE Table if NOT EXISTS Sensor(
                SensorId integer PRIMARY key autoincrement,
                ModelName text not null,
                DeviceId integer not null,
                SensorTypeId integer not null,
                FOREIGN key (DeviceId) REFERENCES Device(DeviceId),
                FOREIGN key (SensorTypeId) REFERENCES SensorType(SensorTypeId)
            );
            CREATE Table if NOT EXISTS Sample(
                SensorId integer not null,
                TimeStamp text not null,
                RawValue integer not null,
                Value real not null,
                PRIMARY key(SensorId, TimeStamp),
                FOREIGN key (SensorId) REFERENCES Sensor(SensorId)
            );
            CREATE INDEX if not exists idx_TimeStamp ON Sample(TimeStamp);
            --
            INSERT or ignore into Device(DeviceId, Name)
            VALUES (1, 'RP2040A');

            INSERT or ignore into SensorType (Name, SensorTypeId, Code, Unit)
            VALUES ('Light', 1, 'L', '%');

            INSERT or ignore INTO Sensor (SensorId, ModelName, DeviceId, SensorTypeId) VALUES (1, 'LDR', 1, 1);


            INSERT or ignore into SensorType (Name, SensorTypeId, Code, Unit)
            VALUES ('Temperature', 2, 'T', '°C');

            INSERT or ignore INTO Sensor (SensorId, ModelName, DeviceId, SensorTypeId) VALUES (2, 'DHT22', 1, 2);

            INSERT or ignore into SensorType (Name, SensorTypeId, Code, Unit)
            VALUES ('Ultrasonic', 3, 'U', 'cm');

            INSERT or ignore INTO Sensor (SensorId, ModelName, DeviceId, SensorTypeId) VALUES (3, 'HC-SR04', 1, 3);
            """;
        await command.ExecuteNonQueryAsync();
    }

    public Task SaveSamplesAsync(IReadOnlyList<Sample> samples)
    {
        throw new NotImplementedException();
        
    }
    public Task<IReadOnlyList<Sample>> GetSamplesForPeriodAsync(DateTime start, DateTime end, string SensorName)
    {
        throw new NotImplementedException();
    }
    public Task<IReadOnlyList<SensorStatistics>> GetStatsForPeriodAsync(DateTime start, DateTime end)
    {
        throw new NotImplementedException();
   
    }
    public Task<IReadOnlyList<string>> GetSensorsListAsync()
    {
        throw new NotImplementedException();
    }
}