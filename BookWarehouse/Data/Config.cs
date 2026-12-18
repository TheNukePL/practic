using System.Text.Json;

namespace BookWarehouse.Data;

public static class Config
{
    public static string ConnectionString { get; } = Load();

    private static string Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        using var doc = JsonDocument.Parse(File.ReadAllText(path));
        return doc.RootElement.GetProperty("ConnectionString").GetString()!;
    }
}
