using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AutoService.Windows
{
    public partial class PartEditWindow : Window
    {
        private parts currentPart;
        private bool isEditMode;

        // Добавление запчасти
        public PartEditWindow()
        {
            InitializeComponent();

            currentPart = new parts();
            isEditMode = false;

            WindowTitle.Text = "Добавление запчасти";

            UnitTextBox.Text = "шт.";
            PurchasePriceTextBox.Text = "0";
            SalePriceTextBox.Text = "0";
            QuantityTextBox.Text = "0";
            MinStockTextBox.Text = "0";
            LoadCategories();
            CategoryComboBox.SelectedIndex = 0;

        }

        // Редактирование запчасти
        public PartEditWindow(parts part)
        {
            InitializeComponent();

            currentPart = part;
            isEditMode = true;

            WindowTitle.Text = "Редактирование запчасти";

            PartNameTextBox.Text = part.part_name;
            ArticleTextBox.Text = part.article;
            UnitTextBox.Text = part.unit;

            PurchasePriceTextBox.Text =
                part.purchase_price.ToString(
                    CultureInfo.CurrentCulture);

            SalePriceTextBox.Text =
                part.sale_price.ToString(
                    CultureInfo.CurrentCulture);

            QuantityTextBox.Text =
                part.quantity_in_stock.ToString();

            MinStockTextBox.Text =
                part.min_stock.ToString();

            SupplierTextBox.Text = part.supplier_name;
            CategoryComboBox.SelectedItem = part.category_name;
            LoadCategories();
        }
        private void LoadCategories()
        {
            var categories = Core.Core.Context.parts
                .Where(x => x.category_name != null &&
                            x.category_name != "")
                .Select(x => x.category_name)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            CategoryComboBox.ItemsSource = categories;
        }
        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            decimal purchasePrice;
            decimal salePrice;
            int quantity;
            int minStock;

            if (string.IsNullOrWhiteSpace(PartNameTextBox.Text) ||
                string.IsNullOrWhiteSpace(ArticleTextBox.Text) ||
                string.IsNullOrWhiteSpace(UnitTextBox.Text))
            {
                MessageBox.Show(
                    "Заполните название, артикул и единицу измерения.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!decimal.TryParse(
                PurchasePriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out purchasePrice) ||
                !decimal.TryParse(
                SalePriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out salePrice))
            {
                MessageBox.Show(
                    "Введите корректные цены.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!int.TryParse(QuantityTextBox.Text, out quantity) ||
                !int.TryParse(MinStockTextBox.Text, out minStock))
            {
                MessageBox.Show(
                    "Количество и минимальный остаток должны быть целыми числами.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите категорию запчасти.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (purchasePrice < 0 ||
                salePrice < 0 ||
                quantity < 0 ||
                minStock < 0)
            {
                MessageBox.Show(
                    "Цены и количество не могут быть отрицательными.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            currentPart.part_name = PartNameTextBox.Text.Trim();
            currentPart.article = ArticleTextBox.Text.Trim();
            currentPart.unit = UnitTextBox.Text.Trim();

            currentPart.purchase_price = purchasePrice;
            currentPart.sale_price = salePrice;

            currentPart.quantity_in_stock = quantity;
            currentPart.min_stock = minStock;

            currentPart.supplier_name =
                SupplierTextBox.Text.Trim();

            currentPart.category_name =
                  CategoryComboBox.SelectedItem.ToString();

            try
            {
                if (!isEditMode)
                {
                    Core.Core.Context.parts.Add(currentPart);
                }

                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    "Запчасть успешно сохранена.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить запчасть:\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            string article = ArticleTextBox.Text.Trim();

            bool articleExists = Core.Core.Context.parts.Any(x =>
                x.article != null &&
                x.article.ToLower() == article.ToLower() &&
                x.part_id != currentPart.part_id);

            if (articleExists)
            {
                MessageBox.Show(
                    "Запчасть с таким артикулом уже существует. Введите другой артикул.",
                    "Повторяющийся артикул",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }
        }

        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}