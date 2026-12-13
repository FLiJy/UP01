using System.Windows;
using System.Windows.Controls;
using AutoService.Core;

namespace AutoService.Pages
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void RegisterButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            string firstName = FirstNameTextBox.Text.Trim();
            string lastName = LastNameTextBox.Text.Trim();
            string phone = PhoneTextBox.Text.Trim();
            string email = EmailTextBox.Text.Trim();
            string login = LoginTextBox.Text.Trim();

            string password = PasswordBox.Password;
            string repeatPassword = RepeatPasswordBox.Password;

            string result = AuthService.Register(
                firstName,
                lastName,
                phone,
                email,
                login,
                password,
                repeatPassword);

            if (!string.IsNullOrEmpty(result))
            {
                ErrorTextBlock.Text = result;
                return;
            }

            MessageBox.Show(
                "Регистрация успешно завершена!",
                "Регистрация",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            NavigationService.Navigate(new LoginPage());
        }

        private void BackButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}
