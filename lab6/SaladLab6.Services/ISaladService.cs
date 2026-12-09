using SaladLab6.Domain;

namespace SaladLab6.Services;

public interface ISaladService
{
    IReadOnlyList<SaladIngredient> GetCatalog();
    IReadOnlyList<Salad> GetSavedSalads();
    Salad BuildSalad(string name, IEnumerable<SaladIngredient> ingredients);
    IReadOnlyList<SaladIngredient> SortByCalories(IEnumerable<SaladIngredient> ingredients, bool descending = false);
    IReadOnlyList<RootVegetable> FilterVegetablesByCalories(IEnumerable<SaladIngredient> ingredients, double? minCalories = null, double? maxCalories = null);
    void SaveSalad(Salad salad);
}