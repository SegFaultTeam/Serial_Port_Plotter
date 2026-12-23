using Microsoft.Data.Sqlite;
using System.Threading.Tasks;
using System.Globalization;
using System;
using System.Collections.Generic;
using AvaloniaSerDem.Models;
using System.IO;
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
            PRAGMA journal_mode = WAL;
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

    public async Task SaveSamplesAsync(IReadOnlyList<Sample> samples)
    {
        if(samples.Count == 0) return;

        await using var connection = new SqliteConnection(_DBconnectionsrc);    
        await connection.OpenAsync();
        await using var transaction = connection.BeginTransaction();
        await using var command = connection.CreateCommand();
        command.CommandText = "INSERT or ignore INTO Sample (SensorId, TimeStamp, RawValue, Value) VALUES ((SELECT sn.SensorId from Sensor sn INNER JOIN SensorType st on sn.SensorTypeId = st.SensorTypeId WHERE st.Code = $sensorCode LIMIT 1), $TimeStamp, $RawValue, $Value)";
        foreach(var v_Sample in samples)
        {
            command.Parameters.Clear();
            command.Parameters.AddWithValue("$sensorCode", v_Sample.Code);
            command.Parameters.AddWithValue("$TimeStamp", v_Sample.Time.ToString("O"));
            command.Parameters.AddWithValue("$RawValue", v_Sample.RawValue);
            command.Parameters.AddWithValue("$Value", v_Sample.Value);
            await command.ExecuteNonQueryAsync();
        }
        await transaction.CommitAsync();     
    }
    public async Task<IReadOnlyList<Sample>> GetSamplesForPeriodAsync(DateTime start, DateTime end, string SensorName)
    {
        await using var connection = new SqliteConnection(_DBconnectionsrc);    
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT sm.RawValue, sm.TimeStamp FROM Sample sm
            INNER JOIN Sensor sn on sm.SensorId = sn.SensorId
            INNER JOIN  SensorType st on sn.SensorTypeId = st.SensorTypeId
            WHERE (sm.TimeStamp Between $left_time_stamp and $right_time_stamp) and st.Name = $sensor_Name
            ORDER BY sm.TimeStamp;
        """;   
        command.Parameters.AddWithValue("$left_time_stamp", start.ToString("O"));
        command.Parameters.AddWithValue("$right_time_stamp", end.ToString("O"));
        command.Parameters.AddWithValue("$sensor_Name", SensorName);
        List<Sample> samples_to_ret = new();
        await using var reader = await command.ExecuteReaderAsync();
        while(await reader.ReadAsync())
        {
            DateTime dateTime = DateTime.ParseExact(reader.GetString(1), "O", CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
            Sample sample;
            if(SensorName == "Light")
            {
                sample = new LightSample(reader.GetInt32(0), dateTime);
            }
            else if(SensorName == "Temperature")
            {
                sample = new TemperatureSample(reader.GetInt32(0), dateTime);
            }
            else if(SensorName == "Ultrasonic")
            {
                sample = new UltrasonicSample(reader.GetInt32(0), dateTime);
            }
            else
            {
                throw new InvalidDataException($"Unknown sensor name: {SensorName}");
            }
            samples_to_ret.Add(sample);
        }
        return samples_to_ret;
    }
    public async Task<IReadOnlyList<SensorStatistics>> GetStatsForPeriodAsync(DateTime start, DateTime end)
    {
        await using var connection = new SqliteConnection(_DBconnectionsrc);    
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT st.Name, COUNT(sm.Value), MIN(sm.Value), max(sm.Value), avg(sm.Value), st.Unit FROM Sample sm
            INNER JOIN Sensor sn on sm.SensorId = sn.SensorId
            INNER JOIN  SensorType st on sn.SensorTypeId = st.SensorTypeId
            WHERE sm.TimeStamp Between $left_time_stamp and $right_time_stamp
            group by st.SensorTypeId, st.Name;
        """;   
        command.Parameters.AddWithValue("$left_time_stamp", start.ToString("O"));
        command.Parameters.AddWithValue("$right_time_stamp", end.ToString("O"));
        List<SensorStatistics> sensorStatistics_to_ret = new();
        await using var reader = await command.ExecuteReaderAsync();
        while(await reader.ReadAsync())
        {
            SensorStatistics sensor = new(reader.GetString(0), reader.GetInt32(1), reader.GetDouble(2), reader.GetDouble(3), reader.GetDouble(4), reader.GetString(5));
            sensorStatistics_to_ret.Add(sensor);
        }
        return sensorStatistics_to_ret;
    }
    public async Task<IReadOnlyList<string>> GetSensorsListAsync()
    {
        await using var connection = new SqliteConnection(_DBconnectionsrc);    
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT Name FROM SensorType";
        await using var reader = await command.ExecuteReaderAsync();
        List<string> list_to_return = new();
        while(await reader.ReadAsync())
        {
            list_to_return.Add(reader.GetString(0));   
        }
        return list_to_return;
    }
}