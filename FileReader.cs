using System.Text.Json;

namespace csproject;

public static class FileReader
{
    public static List<T> GetList<T>(string filePath)
    {

        string json = File.ReadAllText(filePath);
        List<T>? list = JsonSerializer.Deserialize<List<T>>(json);
        if (list == null)
        {
            return [];
        }
        return list;

    }
}