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
    public partial class ServiceEditWindow : Window
    {
        private services currentService;
        private bool isEditMode;

        // Добавление услуги
        public ServiceEditWindow()
        {
            InitializeComponent();

            currentService = new services();
            isEditMode = false;

            WindowTitle.Text = "Добавление услуги";

            PriceTextBox.Text = "0";
            DurationTextBox.Text = "60";
        }

        // Редактирование услуги
        public ServiceEditWindow(services service)
        {
            InitializeComponent();

            currentService = service;
            isEditMode = true;

            WindowTitle.Text = "Редактирование услуги";

            ServiceNameTextBox.Text = service.service_name;
            DescriptionTextBox.Text = service.description;

            PriceTextBox.Text =
                service.price.ToString(CultureInfo.CurrentCulture);

            DurationTextBox.Text =
                service.duration_minutes.ToString();
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            decimal price;
            int duration;

            if (string.IsNullOrWhiteSpace(ServiceNameTextBox.Text))
            {
                MessageBox.Show(
                    "Введите название услуги.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!decimal.TryParse(
                PriceTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out price))
            {
                MessageBox.Show(
                    "Введите корректную стоимость.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!int.TryParse(DurationTextBox.Text, out duration))
            {
                MessageBox.Show(
                    "Продолжительность должна быть целым числом.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (price < 0 || duration <= 0)
            {
                MessageBox.Show(
                    "Стоимость не может быть отрицательной, " +
                    "а продолжительность должна быть больше нуля.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            currentService.service_name =
                ServiceNameTextBox.Text.Trim();

            currentService.description =
                DescriptionTextBox.Text.Trim();

            currentService.price = price;
            currentService.duration_minutes = duration;

            try
            {
                if (!isEditMode)
                {
                    Core.Core.Context.services.Add(currentService);
                }

                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    "Услуга успешно сохранена.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить услугу:\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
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