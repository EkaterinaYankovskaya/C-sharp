namespace SaladLab6.WinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private Label lblCatalog;
    private ListBox lstCatalog;
    private Button btnAddIngredient;

    private Label lblDraft;
    private ListBox lstDraft;
    private Label lblDishName;
    private TextBox txtDishName;
    private Button btnBuildSalad;

    private Label lblSaladIngredients;
    private ListBox lstSaladIngredients;
    private Label lblSummary;
    private Button btnSortByCalories;
    private Button btnSaveSalad;

    private Label lblFilterTitle;
    private Label lblMinCal;
    private TextBox txtMinCal;
    private Label lblMaxCal;
    private TextBox txtMaxCal;
    private Button btnFilterVegetables;
    private ListBox lstFilteredVegetables;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblCatalog = new Label();
        lstCatalog = new ListBox();
        btnAddIngredient = new Button();

        lblDraft = new Label();
        lstDraft = new ListBox();
        lblDishName = new Label();
        txtDishName = new TextBox();
        btnBuildSalad = new Button();

        lblSaladIngredients = new Label();
        lstSaladIngredients = new ListBox();
        lblSummary = new Label();
        btnSortByCalories = new Button();
        btnSaveSalad = new Button();

        lblFilterTitle = new Label();
        lblMinCal = new Label();
        txtMinCal = new TextBox();
        lblMaxCal = new Label();
        txtMaxCal = new TextBox();
        btnFilterVegetables = new Button();
        lstFilteredVegetables = new ListBox();

        SuspendLayout();

        // Каталог ингредиентов
        lblCatalog.AutoSize = true;
        lblCatalog.Location = new Point(16, 14);
        lblCatalog.Text = "Каталог ингредиентов:";

        lstCatalog.Location = new Point(16, 36);
        lstCatalog.Size = new Size(330, 180);

        btnAddIngredient.Location = new Point(16, 224);
        btnAddIngredient.Size = new Size(330, 32);
        btnAddIngredient.Text = "Добавить в салат";

        // Черновик салата
        lblDraft.AutoSize = true;
        lblDraft.Location = new Point(366, 14);
        lblDraft.Text = "Выбранные ингредиенты:";

        lstDraft.Location = new Point(366, 36);
        lstDraft.Size = new Size(330, 140);

        lblDishName.AutoSize = true;
        lblDishName.Location = new Point(366, 184);
        lblDishName.Text = "Название салата:";

        txtDishName.Location = new Point(366, 204);
        txtDishName.Size = new Size(330, 23);
        txtDishName.PlaceholderText = "Например, Весенний микс";

        btnBuildSalad.Location = new Point(366, 234);
        btnBuildSalad.Size = new Size(330, 32);
        btnBuildSalad.Text = "Собрать салат";

        // Готовый салат и анализ
        lblSaladIngredients.AutoSize = true;
        lblSaladIngredients.Location = new Point(16, 278);
        lblSaladIngredients.Text = "Состав собранного салата:";

        lstSaladIngredients.Location = new Point(16, 300);
        lstSaladIngredients.Size = new Size(330, 150);

        lblSummary.AutoSize = true;
        lblSummary.Location = new Point(16, 458);
        lblSummary.Text = "Итого: салат ещё не собран";

        btnSortByCalories.Location = new Point(16, 484);
        btnSortByCalories.Size = new Size(160, 32);
        btnSortByCalories.Text = "Сорт. по калориям";

        btnSaveSalad.Location = new Point(186, 484);
        btnSaveSalad.Size = new Size(160, 32);
        btnSaveSalad.Text = "Сохранить в JSON";

        // Фильтрация корнеплодов/овощей по калориям
        lblFilterTitle.AutoSize = true;
        lblFilterTitle.Location = new Point(366, 278);
        lblFilterTitle.Text = "Фильтр овощей (RootVegetable) по ккал:";

        lblMinCal.AutoSize = true;
        lblMinCal.Location = new Point(366, 304);
        lblMinCal.Text = "Мин:";

        txtMinCal.Location = new Point(400, 301);
        txtMinCal.Size = new Size(100, 23);

        lblMaxCal.AutoSize = true;
        lblMaxCal.Location = new Point(512, 304);
        lblMaxCal.Text = "Макс:";

        txtMaxCal.Location = new Point(552, 301);
        txtMaxCal.Size = new Size(100, 23);

        btnFilterVegetables.Location = new Point(366, 332);
        btnFilterVegetables.Size = new Size(330, 32);
        btnFilterVegetables.Text = "Найти овощи в диапазоне";

        lstFilteredVegetables.Location = new Point(366, 372);
        lstFilteredVegetables.Size = new Size(330, 144);

        // Настройки формы
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(716, 534);
        Controls.AddRange(
        [
            lblCatalog, lstCatalog, btnAddIngredient,
            lblDraft, lstDraft, lblDishName, txtDishName, btnBuildSalad,
            lblSaladIngredients, lstSaladIngredients, lblSummary, btnSortByCalories, btnSaveSalad,
            lblFilterTitle, lblMinCal, txtMinCal, lblMaxCal, txtMaxCal, btnFilterVegetables, lstFilteredVegetables
        ]);
        Name = "Form1";
        Text = "Конструктор салатов — Lab 6";

        ResumeLayout(false);
        PerformLayout();
    }
}
