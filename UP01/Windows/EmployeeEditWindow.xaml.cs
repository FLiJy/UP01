
using System;
using System.Linq;
using System.Windows;

namespace AutoService.Windows
{
    public partial class EmployeeEditWindow : Window
    {
        private employees currentEmployee;
        private bool isEditMode;

        public EmployeeEditWindow()
        {
            InitializeComponent();

            currentEmployee = new employees();
            isEditMode = false;

            WindowTitle.Text = "Добавление сотрудника";
            HireDatePicker.SelectedDate = DateTime.Today;
            IsActiveCheckBox.IsChecked = true;
        }

        public EmployeeEditWindow(employees employee)
        {
            InitializeComponent();

            currentEmployee = employee;
            isEditMode = true;

            WindowTitle.Text = "Редактирование сотрудника";

            FirstNameTextBox.Text = employee.first_name;
            LastNameTextBox.Text = employee.last_name;
            PhoneTextBox.Text = employee.phone;
            PositionTextBox.Text = employee.position;
            HireDatePicker.SelectedDate = employee.hire_date;
            IsActiveCheckBox.IsChecked = employee.is_active;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string position = PositionTextBox.Text.Trim();

            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(position))
            {
                MessageBox.Show(
                    "Заполните все поля сотрудника.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка длины имени и фамилии
            if (firstName.Length > 100 || lastName.Length > 100)
            {
                MessageBox.Show(
                    "Имя и фамилия не должны превышать 100 символов.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка должности
            if (position.Length > 100)
            {
                MessageBox.Show(
                    "Название должности не должно превышать 100 символов.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Проверка телефона
            if (phone.Length > 20)
            {
                MessageBox.Show(
                    "Номер телефона не должен превышать 20 символов.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            string digits = new string(
                phone.Where(char.IsDigit).ToArray());

            if (digits.Length < 10 || digits.Length > 15)
            {
                MessageBox.Show(
                    "Введите корректный номер телефона.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            foreach (char symbol in phone)
            {
                if (!char.IsDigit(symbol) &&
                    symbol != '+' &&
                    symbol != '-' &&
                    symbol != '(' &&
                    symbol != ')' &&
                    symbol != ' ')
                {
                    MessageBox.Show(
                        "Телефон содержит недопустимые символы.",
                        "Ошибка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }
            }

            // Проверка даты
            if (HireDatePicker.SelectedDate == null)
            {
                MessageBox.Show(
                    "Укажите дату приёма на работу.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            if (HireDatePicker.SelectedDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show(
                    "Дата приёма на работу не может быть в будущем.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
                return;
            }

            // Заполнение объекта
            currentEmployee.first_name = firstName;
            currentEmployee.last_name = lastName;
            currentEmployee.phone = phone;
            currentEmployee.position = position;
            currentEmployee.hire_date = HireDatePicker.SelectedDate.Value;
            currentEmployee.is_active = IsActiveCheckBox.IsChecked == true;

            try
            {
                if (!isEditMode)
                {
                    Core.Core.Context.employees.Add(currentEmployee);
                }

                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    "Данные сотрудника успешно сохранены.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить сотрудника: " + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
