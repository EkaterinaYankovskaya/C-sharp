namespace SaladLab6.Domain;

public class RootVegetable : SaladIngredient
{
    public bool IsRaw { get; set; }

    public RootVegetable()
    {
    }

    public RootVegetable(string name, double weightGrams, double calories, string cutStyle, bool isRaw)
        : base(name, weightGrams, calories, cutStyle)
    {
        IsRaw = isRaw;
    }

    public override string ToString() =>
        $"{base.ToString()} [{(IsRaw ? "сырой" : "обработанный")}]";
}