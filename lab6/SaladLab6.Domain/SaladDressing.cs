namespace SaladLab6.Domain;

public class SaladDressing : SaladIngredient
{
    public string BaseIngredient { get; set; } = string.Empty;

    public SaladDressing()
    {
    }

    public SaladDressing(string name, double weightGrams, double calories, string baseIngredient)
        : base(name, weightGrams, calories, "заправка")
    {
        BaseIngredient = baseIngredient;
    }

    public override string ToString() =>
        $"{Name} ({WeightGrams:0.#} г, {Calories:0.#} ккал, основа: {BaseIngredient})";
}