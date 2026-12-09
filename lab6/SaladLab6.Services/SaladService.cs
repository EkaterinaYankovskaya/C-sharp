using SaladLab6.Data;
using SaladLab6.Domain;

namespace SaladLab6.Services;

public class SaladService : ISaladService
{
    private readonly ISaladRepository _repository;
    private readonly SaladStorageData _storageData;

    public SaladService(ISaladRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _storageData = _repository.Load();
    }

    public IReadOnlyList<SaladIngredient> GetCatalog() =>
        _storageData.Catalog.AsReadOnly();

    public IReadOnlyList<Salad> GetSavedSalads() =>
        _storageData.SavedSalads.AsReadOnly();

    public Salad BuildSalad(string name, IEnumerable<SaladIngredient> ingredients)
    {
        ArgumentNullException.ThrowIfNull(ingredients);

        var ingredientList = ingredients.ToList();
        if (ingredientList.Count == 0)
        {
            throw new InvalidOperationException("Нельзя собрать салат без ингредиентов.");
        }

        var cleanName = string.IsNullOrWhiteSpace(name) ? "Новый салат" : name.Trim();

        return new Salad
        {
            Name = cleanName,
            Ingredients = ingredientList
        };
    }

    public IReadOnlyList<SaladIngredient> SortByCalories(IEnumerable<SaladIngredient> ingredients, bool descending = false)
    {
        ArgumentNullException.ThrowIfNull(ingredients);

        return descending
            ? ingredients.OrderByDescending(i => i.Calories).ThenBy(i => i.Name).ToList()
            : ingredients.OrderBy(i => i.Calories).ThenBy(i => i.Name).ToList();
    }

    public IReadOnlyList<RootVegetable> FilterVegetablesByCalories(
        IEnumerable<SaladIngredient> ingredients,
        double? minCalories = null,
        double? maxCalories = null)
    {
        ArgumentNullException.ThrowIfNull(ingredients);

        if (minCalories.HasValue && maxCalories.HasValue && minCalories.Value > maxCalories.Value)
        {
            throw new ArgumentException("Минимальная калорийность не может быть больше максимальной.");
        }

        return ingredients
            .OfType<RootVegetable>()
            .Where(v => (!minCalories.HasValue || v.Calories >= minCalories.Value) &&
                         (!maxCalories.HasValue || v.Calories <= maxCalories.Value))
            .OrderBy(v => v.Calories)
            .ToList();
    }

    public void SaveSalad(Salad salad)
    {
        ArgumentNullException.ThrowIfNull(salad);

        _storageData.SavedSalads.Add(salad);
        _repository.Save(_storageData);
    }
}
