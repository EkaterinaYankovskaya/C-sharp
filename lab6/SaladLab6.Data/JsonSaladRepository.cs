using System.Text.Json;
using SaladLab6.Domain;

namespace SaladLab6.Data;

public class JsonSaladRepository : ISaladRepository
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    public JsonSaladRepository(string filePath = "salad_storage.json")
    {
        _filePath = filePath;
    }

    public SaladStorageData Load()
    {
        if (!File.Exists(_filePath))
        {
            var initialData = CreateDefaultData();
            Save(initialData);
            return initialData;
        }

        var json = File.ReadAllText(_filePath);
        return JsonSerializer.Deserialize<SaladStorageData>(json, _jsonOptions) ?? CreateDefaultData();
    }

    public void Save(SaladStorageData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        var json = JsonSerializer.Serialize(data, _jsonOptions);
        File.WriteAllText(_filePath, json);
    }

    private static SaladStorageData CreateDefaultData()
    {
        return new SaladStorageData
        {
            Catalog =
            [
                new LeafyGreen("Руккола", 40.0, 10.0, "рваными листьями", true),
                new RootVegetable("Морковь", 80.0, 28.0, "тонкой соломкой", true),
                new RootVegetable("Редис", 60.0, 11.4, "тонкими кружочками", false),
                new LeafyGreen("Салат Романо", 70.0, 11.9, "крупно", false),
                new SaladDressing("Оливково-лимонная заправка", 25.0, 145.0, "оливковое масло")
            ],
            SavedSalads = []
        };
    }
}
