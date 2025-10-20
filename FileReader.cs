using System.Text.Json;

namespace csproject;

/*
    En hjälpar klass för att hämta och sätta listor i filer.
*/

public static class FileReader
{
    public static List<T> GetList<T>(string filePath)
    {
        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            List<T>? list = JsonSerializer.Deserialize<List<T>>(json);
            if (list == null)
            {
                return [];
            }
            return list;
        }
        else
        {
            return [];
        }
    }

    public static void SetList<T>(string fileName, T list)
    {
        string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(fileName, json);
    }
}