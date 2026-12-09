namespace SaladLab6.Domain;

public class Salad
{
    public string Name { get; set; } = "Новый салат";
    public List<SaladIngredient> Ingredients { get; set; } = new();

    public double TotalWeightGrams => Ingredients.Sum(i => i.WeightGrams);
    public double TotalCalories => Ingredients.Sum(i => i.Calories);

    public override string ToString() =>
        $"{Name} — {TotalWeightGrams:0.#} г, {TotalCalories:0.#} ккал ({Ingredients.Count} ингр.)";
}