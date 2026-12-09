namespace SaladLab6.Domain;

public class LeafyGreen : SaladIngredient
{
    public bool IsBabyLeaf { get; set; }

    public LeafyGreen()
    {
    }

    public LeafyGreen(string name, double weightGrams, double calories, string cutStyle, bool isBabyLeaf)
        : base(name, weightGrams, calories, cutStyle)
    {
        IsBabyLeaf = isBabyLeaf;
    }

    public override string ToString() =>
        $"{base.ToString()}{(IsBabyLeaf ? " [baby]" : string.Empty)}";
}