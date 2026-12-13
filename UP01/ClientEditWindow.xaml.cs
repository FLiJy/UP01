using System;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace AutoService
{
    public partial class ClientEditWindow : Window
    {
        private dynamic currentClient;
        private bool isEdit;

        // Добавление клиента
        public ClientEditWindow()
        {
            InitializeComponent();

            currentClient = Core.Core.Context.clients.Create();
            isEdit = false;
        }

        // Редактирование клиента
        public ClientEditWindow(object client)
        {
            InitializeComponent();

            currentClient = client;
            isEdit = true;

            TitleTextBlock.Text = "Редактирование клиента";

            LoadClient();
        }

        // Загрузка данных клиента
        private void LoadClient()
        {
            FirstNameTextBox.Text = currentClient.first_name;
            LastNameTextBox.Text = currentClient.last_name;
            PhoneTextBox.Text = currentClient.phone;
            EmailTextBox.Text = currentClient.email;
        }

        // Отображение ошибки
        private void ShowError(string message, Control control)
        {
            ErrorTextBlock.Text = message;
            ErrorTextBlock.Visibility = Visibility.Visible;

            control.Focus();
        }

        // Сохранение клиента
        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";
            ErrorTextBlock.Visibility = Visibility.Collapsed;

            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();

            // Проверка имени
            if (string.IsNullOrWhiteSpace(firstName))
            {
                ShowError("Введите имя клиента.", FirstNameTextBox);
                return;
            }

            if (!Regex.IsMatch(firstName, @"^[А-Яа-яЁёA-Za-z]+$"))
            {
                ShowError(
                    "Имя должно содержать только буквы.",
                    FirstNameTextBox);
                return;
            }

            // Проверка фамилии
            if (string.IsNullOrWhiteSpace(lastName))
            {
                ShowError("Введите фамилию клиента.", LastNameTextBox);
                return;
            }

            if (!Regex.IsMatch(lastName, @"^[А-Яа-яЁёA-Za-z]+$"))
            {
                ShowError(
                    "Фамилия должна содержать только буквы.",
                    LastNameTextBox);
                return;
            }

            // Проверка телефона
            if (string.IsNullOrWhiteSpace(phone))
            {
                ShowError("Введите номер телефона.", PhoneTextBox);
                return;
            }

            if (!Regex.IsMatch(phone, @"^\+7\d{10}$"))
            {
                ShowError(
                    "Телефон должен быть в формате +79991234567.",
                    PhoneTextBox);
                return;
            }

            // Проверка Email
            if (!string.IsNullOrWhiteSpace(email))
            {
                if (!Regex.IsMatch(
                    email,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    ShowError(
                        "Введите корректный Email.",
                        EmailTextBox);
                    return;
                }
            }

            // Заполнение объекта
            currentClient.first_name = firstName;
            currentClient.last_name = lastName;
            currentClient.phone = phone;

            currentClient.email =
                string.IsNullOrWhiteSpace(email) ? null : email;

            try
            {
                // Добавление нового клиента
                if (!isEdit)
                {
                    currentClient.created_at = DateTime.Now;

                    Core.Core.Context.clients.Add(currentClient);
                }

                // Сохранение изменений
                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    isEdit
                        ? "Данные клиента успешно изменены."
                        : "Клиент успешно добавлен.",
                    "Успех",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                ShowError(
                    "Не удалось сохранить данные клиента. " +
                    ex.GetBaseException().Message,
                    EmailTextBox);
            }
        }

        // Разрешены только буквы
        private void LettersOnly_PreviewTextInput(
            object sender,
            TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(
                e.Text,
                @"^[А-Яа-яЁёA-Za-z]+$");
        }

        // Разрешены цифры и плюс
        private void Phone_PreviewTextInput(
            object sender,
            TextCompositionEventArgs e)
        {
            e.Handled = !Regex.IsMatch(
                e.Text,
                @"^[0-9+]+$");
        }

        // Отмена
        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
