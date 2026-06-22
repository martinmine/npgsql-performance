using System.Text.Json;
using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using Npgsql;
using NpgsqlTypes;
using PgSQLPerformanceTesting;

var summaryWriting = BenchmarkRunner.Run<JsonWritingBenchmark>(ManualConfig
    .Create(DefaultConfig.Instance)
    .WithOptions(ConfigOptions.DontOverwriteResults));

var summaryReading = BenchmarkRunner.Run<JsonReadingBenchmark>(ManualConfig
    .Create(DefaultConfig.Instance)
    .WithOptions(ConfigOptions.DontOverwriteResults));

public class JsonWritingBenchmark
{
    private NpgsqlConnection conn;
    
    [GlobalSetup]
    public async Task Setup()
    {
        var connString = "Host=localhost;Username=postgres;Password=pgsql;Database=perftest";

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        conn = await dataSource.OpenConnectionAsync();
    }
    
    [Benchmark]
    public async Task WriteRowsUsingPoco()
    {
        var jsonDocument = JsonSerializer.SerializeToDocument(DummyDocument.Create());
        await using var command = new NpgsqlCommand("INSERT INTO app.DummyData (jsonContent) VALUES ($1)", conn)
        {
            Parameters = { new() { Value = jsonDocument, NpgsqlDbType = NpgsqlDbType.Jsonb } }
        };
        await command.ExecuteNonQueryAsync();
    }

    [Benchmark]
    public async Task WriteUsingJsonDocument()
    {
        var jsonDocument = JsonSerializer.SerializeToDocument(DummyDocument.Create());

        // Write a JsonDocument:
        await using var command = new NpgsqlCommand("INSERT INTO app.DummyData (jsonContent) VALUES ($1)", conn)
        {
            Parameters = { new NpgsqlParameter { Value = jsonDocument } }
        };

        await command.ExecuteNonQueryAsync();
    }

    [Benchmark]
    public async Task WriteUsingString()
    {
        var jsonDocument = JsonSerializer.SerializeToDocument(DummyDocument.Create());
        var json = JsonSerializer.Serialize(jsonDocument);

        // Write a JsonDocument:
        await using var command = new NpgsqlCommand("INSERT INTO app.DummyData (jsonContent) VALUES ($1)", conn)
        {
            Parameters = { new NpgsqlParameter { Value = json, NpgsqlDbType = NpgsqlDbType.Jsonb } }
        };

        await command.ExecuteNonQueryAsync();
    }
    
    
    [Benchmark]
    public async Task WriteUsingJsonDocumentSourceGen()
    {
        var jsonDocument = JsonSerializer.SerializeToDocument(DummyDocument.Create(), DummyDocumentJsonContext.Default.DummyDocument);

        // Write a JsonDocument:
        await using var command = new NpgsqlCommand("INSERT INTO app.DummyData (jsonContent) VALUES ($1)", conn)
        {
            Parameters = { new NpgsqlParameter { Value = jsonDocument } }
        };

        await command.ExecuteNonQueryAsync();
    }

    [Benchmark]
    public async Task WriteUsingStringSourceGen()
    {
        var jsonDocument = JsonSerializer.SerializeToDocument(DummyDocument.Create(), DummyDocumentJsonContext.Default.DummyDocument);
        var json = JsonSerializer.Serialize(jsonDocument);

        // Write a JsonDocument:
        await using var command = new NpgsqlCommand("INSERT INTO app.DummyData (jsonContent) VALUES ($1)", conn)
        {
            Parameters = { new NpgsqlParameter { Value = json, NpgsqlDbType = NpgsqlDbType.Jsonb } }
        };

        await command.ExecuteNonQueryAsync();
    }
}

public class JsonReadingBenchmark
{
    private NpgsqlConnection conn;
    
    [GlobalSetup]
    public async Task Setup()
    {
        var connString = "Host=localhost;Username=postgres;Password=pgsql;Database=perftest";

        var dataSourceBuilder = new NpgsqlDataSourceBuilder(connString);
        dataSourceBuilder.EnableDynamicJson();
        var dataSource = dataSourceBuilder.Build();

        conn = await dataSource.OpenConnectionAsync();
    }
    
    [Benchmark]
    public async Task ReadAsStringDocument()
    {
        await using var command = new NpgsqlCommand("SELECT id, jsonContent FROM app.dummydata LIMIT 50", conn);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var documentId = reader.GetInt32(0);
            var documentJson = reader.GetString(1);
            var obj = JsonSerializer.Deserialize<DummyDocument>(documentJson);
        }
    }
    
    [Benchmark]
    public async Task ReadAsStringDocumentWithSourceGen()
    {
        await using var command = new NpgsqlCommand("SELECT id, jsonContent FROM app.dummydata LIMIT 50", conn);
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var documentId = reader.GetInt32(0);
            var documentJson = reader.GetString(1);
            var obj = JsonSerializer.Deserialize<DummyDocument>(documentJson, DummyDocumentJsonContext.Default.DummyDocument);
        }
    }

    [Benchmark]
    public async Task ReadAsJsonDocument()
    {
        await using var command2 = new NpgsqlCommand("SELECT id, jsonContent FROM app.dummydata LIMIT 50", conn);
        await using var reader = await command2.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var documentId = reader.GetInt32(0);
            var documentJson = reader.GetFieldValue<JsonDocument>(1);
            var obj = JsonSerializer.Deserialize<DummyDocument>(documentJson);
        }
    }
    
    [Benchmark]
    public async Task ReadAsJsonDocumentUsingSourceGen()
    {
        await using var command2 = new NpgsqlCommand("SELECT id, jsonContent FROM app.dummydata LIMIT 50", conn);
        await using var reader = await command2.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var documentId = reader.GetInt32(0);
            var documentJson = reader.GetFieldValue<JsonDocument>(1);
            var obj = JsonSerializer.Deserialize<DummyDocument>(documentJson, DummyDocumentJsonContext.Default.DummyDocument);
        }
    }
    
    [Benchmark]
    public async Task ReadAsPoco()
    {
        await using var command2 = new NpgsqlCommand("SELECT id, jsonContent FROM app.dummydata LIMIT 50", conn);
        await using var reader = await command2.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var documentId = reader.GetInt32(0);
            var documentJson = reader.GetFieldValue<DummyDocument>(1);
        }
    }
}