using System.Text.Json.Serialization;

namespace SaladLab6.Domain;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(LeafyGreen), "leafy_green")]
[JsonDerivedType(typeof(RootVegetable), "root_vegetable")]
[JsonDerivedType(typeof(SaladDressing), "dressing")]
public abstract class SaladIngredient
{
    public string Name { get; set; } = string.Empty;
    public double WeightGrams { get; set; }
    public double Calories { get; set; }
    public string CutStyle { get; set; } = string.Empty;

    protected SaladIngredient()
    {
    }

    protected SaladIngredient(string name, double weightGrams, double calories, string cutStyle)
    {
        Name = name;
        WeightGrams = weightGrams;
        Calories = calories;
        CutStyle = cutStyle;
    }

    public override string ToString() =>
        $"{Name} ({WeightGrams:0.#} г, {Calories:0.#} ккал, {CutStyle})";
}