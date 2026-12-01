using System.Text.Json;

namespace aula.Infrastructure;

/// <summary>
/// Motor genérico de persistência local em JSON dentro de FileSystem.AppDataDirectory.
/// </summary>
public sealed class JsonStorageEngine
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly string _rootDirectory;

    public JsonStorageEngine()
    {
        _rootDirectory = Path.Combine(FileSystem.AppDataDirectory, "SkillUpPlus2030");
        Directory.CreateDirectory(_rootDirectory);
    }

    public async Task<T> ReadAsync<T>(string fileName, T fallback)
    {
        var path = Path.Combine(_rootDirectory, fileName);
        if (!File.Exists(path))
            return fallback;

        try
        {
            await using var stream = File.OpenRead(path);
            var data = await JsonSerializer.DeserializeAsync<T>(stream, JsonOptions);
            return data ?? fallback;
        }
        catch
        {
            return fallback;
        }
    }

    public async Task WriteAsync<T>(string fileName, T data)
    {
        var path = Path.Combine(_rootDirectory, fileName);
        await using var stream = File.Create(path);
        await JsonSerializer.SerializeAsync(stream, data, JsonOptions);
    }
}
