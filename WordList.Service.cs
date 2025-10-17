using System.IO;
using System.Text.Json;
namespace csproject;

public class WordListService
{
    private readonly string _filePath;
    private List<string>? _cachedWords;
    private readonly object _lock = new();

    public WordListService(string filePath)
    {
        _filePath = filePath ?? throw new ArgumentNullException(nameof(filePath));
    }

    public IReadOnlyList<string> GetWords()
    {
        if (!File.Exists(_filePath))
        {
            throw new FileNotFoundException(nameof(_filePath));
        }
        if (_cachedWords == null)
        {
            lock (_lock)
            {
                if (_cachedWords == null)
                {
                    string json = File.ReadAllText(_filePath);
                    _cachedWords = JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
                }
            }
        }

        return _cachedWords;
    }
}