using System.Text.Json;
using ClassTimetableSystem.Models;

namespace ClassTimetableSystem.Data;

public class JsonDataRepository : IDataRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _options;

    public JsonDataRepository(string filePath)
    {
        _filePath = filePath;
        _options = new JsonSerializerOptions
        {
            WriteIndented = true
        };
    }

    public TimetableDatabase Load()
    {
        if (!File.Exists(_filePath))
        {
            return new TimetableDatabase();
        }

        try
        {
            string json = File.ReadAllText(_filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new TimetableDatabase();
            }

            return JsonSerializer.Deserialize<TimetableDatabase>(json, _options) ?? new TimetableDatabase();
        }
        catch
        {
            return new TimetableDatabase();
        }
    }

    public void Save(TimetableDatabase database)
    {
        string json = JsonSerializer.Serialize(database, _options);
        File.WriteAllText(_filePath, json);
    }
}