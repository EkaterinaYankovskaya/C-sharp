using SaladLab6.Domain;

namespace SaladLab6.Data;

public class SaladStorageData
{
    public List<SaladIngredient> Catalog { get; set; } = new();
    public List<Salad> SavedSalads { get; set; } = new();
}
