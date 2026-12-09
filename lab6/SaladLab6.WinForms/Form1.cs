using System.Globalization;
using SaladLab6.Data;
using SaladLab6.Domain;
using SaladLab6.Services;

namespace SaladLab6.WinForms;

public partial class Form1 : Form
{
    private readonly ISaladService _saladService;
    private readonly List<SaladIngredient> _draftIngredients = [];
    private Salad? _currentSalad;

    public Form1()
        : this(new SaladService(new JsonSaladRepository()))
    {
    }

    public Form1(ISaladService saladService)
    {
        _saladService = saladService ?? throw new ArgumentNullException(nameof(saladService));
        InitializeComponent();

        btnAddIngredient.Click += BtnAddIngredient_Click;
        btnBuildSalad.Click += BtnBuildSalad_Click;
        btnSortByCalories.Click += BtnSortByCalories_Click;
        btnFilterVegetables.Click += BtnFilterVegetables_Click;
        btnSaveSalad.Click += BtnSaveSalad_Click;

        LoadCatalog();
    }

    private void LoadCatalog()
    {
        lstCatalog.Items.Clear();
        foreach (var item in _saladService.GetCatalog())
        {
            lstCatalog.Items.Add(item);
        }
    }

    private void BtnAddIngredient_Click(object? sender, EventArgs e)
    {
        if (lstCatalog.SelectedItem is not SaladIngredient selected)
        {
            MessageBox.Show("Выберите ингредиент из каталога.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _draftIngredients.Add(selected);
        lstDraft.Items.Add(selected);
    }

    private void BtnBuildSalad_Click(object? sender, EventArgs e)
    {
        try
        {
            _currentSalad = _saladService.BuildSalad(txtDishName.Text, _draftIngredients);
            RenderCurrentSalad(_currentSalad.Ingredients);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сборки", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSortByCalories_Click(object? sender, EventArgs e)
    {
        if (_currentSalad is null)
        {
            MessageBox.Show("Сначала соберите салат.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var sorted = _saladService.SortByCalories(_currentSalad.Ingredients);
        RenderCurrentSalad(sorted);
    }

    private void BtnFilterVegetables_Click(object? sender, EventArgs e)
    {
        if (!TryParseOptionalDouble(txtMinCal.Text, out var minCal, out var minError))
        {
            MessageBox.Show(minError!, "Некорректный ввод", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!TryParseOptionalDouble(txtMaxCal.Text, out var maxCal, out var maxError))
        {
            MessageBox.Show(maxError!, "Некорректный ввод", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var source = _currentSalad is not null ? _currentSalad.Ingredients : _saladService.GetCatalog();
            var filtered = _saladService.FilterVegetablesByCalories(source, minCal, maxCal);

            lstFilteredVegetables.Items.Clear();
            foreach (var veg in filtered)
            {
                lstFilteredVegetables.Items.Add(veg);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка фильтрации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void BtnSaveSalad_Click(object? sender, EventArgs e)
    {
        if (_currentSalad is null)
        {
            MessageBox.Show("Сначала соберите салат, чтобы сохранить его.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _saladService.SaveSalad(_currentSalad);
        MessageBox.Show($"Салат «{_currentSalad.Name}» сохранён.", "Сохранено", MessageBoxButtons.OK, MessageBoxIcon.Information);

        _draftIngredients.Clear();
        lstDraft.Items.Clear();
        txtDishName.Clear();
    }

    private void RenderCurrentSalad(IEnumerable<SaladIngredient> ingredients)
    {
        lstSaladIngredients.Items.Clear();
        foreach (var item in ingredients)
        {
            lstSaladIngredients.Items.Add(item);
        }

        if (_currentSalad is not null)
        {
            lblSummary.Text = $"Итого: {_currentSalad.Name} — {_currentSalad.TotalWeightGrams:0.#} г, {_currentSalad.TotalCalories:0.#} ккал";
        }
    }

    private static bool TryParseOptionalDouble(string input, out double? value, out string? error)
    {
        value = null;
        error = null;

        if (string.IsNullOrWhiteSpace(input))
        {
            return true;
        }

        var normalized = input.Trim().Replace(',', '.');
        if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed))
        {
            value = parsed;
            return true;
        }

        error = $"Значение «{input}» не является числом.";
        return false;
    }
}
