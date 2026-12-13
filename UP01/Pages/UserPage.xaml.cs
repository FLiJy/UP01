using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using AutoService.Core;

namespace AutoService.Pages
{
    public partial class UserPage : Page
    {
        private int clientId;

        public UserPage()
        {
            InitializeComponent();

            // Проверяем авторизацию и привязку к клиенту
            if (AuthService.CurrentUser == null ||
                !AuthService.CurrentUser.client_id.HasValue)
            {
                MessageBox.Show(
                    "Не удалось определить учетную запись клиента.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                NavigationService.Navigate(new LoginPage());
                return;
            }

            clientId = AuthService.CurrentUser.client_id.Value;

            SortComboBox.SelectedIndex = 0;

            LoadUser();
            LoadStatistics();
            ApplySearch();
        }

        private void LoadUser()
        {
            UserNameTextBlock.Text =
                AuthService.CurrentUser.first_name + " " +
                AuthService.CurrentUser.last_name;
        }

        // Загружаем статистику только текущего клиента
        private void LoadStatistics()
        {
            var vehicles = Core.Core.Context.vehicles
                .Where(x => x.client_id == clientId)
                .ToList();

            var orders = Core.Core.Context.work_orders
                .Where(x => x.vehicles.client_id == clientId)
                .ToList();

            VehiclesCountTextBlock.Text =
                vehicles.Count.ToString();

            OrdersCountTextBlock.Text =
                orders.Count.ToString();

            CompletedOrdersCountTextBlock.Text =
                orders.Count(x =>
                    x.status != null &&
                    (x.status.ToLower() == "завершён" ||
                     x.status.ToLower() == "завершен"))
                .ToString();
        }

        // Поиск и сортировка только данных текущего клиента
        private void ApplySearch()
        {
            if (AuthService.CurrentUser == null)
                return;

            string search = SearchTextBox.Text.Trim().ToLower();
            int tabIndex = DataTabControl.SelectedIndex;
            int sortIndex = SortComboBox.SelectedIndex;

            if (tabIndex == 0)
            {
                var vehicles = Core.Core.Context.vehicles
                    .Where(x => x.client_id == clientId)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    vehicles = vehicles.Where(x =>
                        (x.make != null &&
                         x.make.ToLower().Contains(search)) ||
                        (x.model != null &&
                         x.model.ToLower().Contains(search)) ||
                        (x.vin != null &&
                         x.vin.ToLower().Contains(search)) ||
                        (x.license_plate != null &&
                         x.license_plate.ToLower().Contains(search)))
                        .ToList();
                }

                if (sortIndex == 1)
                {
                    vehicles = vehicles
                        .OrderBy(x => x.make)
                        .ToList();
                }
                else if (sortIndex == 2)
                {
                    vehicles = vehicles
                        .OrderByDescending(x => x.make)
                        .ToList();
                }
                else
                {
                    vehicles = vehicles
                        .OrderBy(x => x.vehicle_id)
                        .ToList();
                }

                VehiclesDataGrid.ItemsSource = vehicles;
            }
            else if (tabIndex == 1)
            {
                var orders = Core.Core.Context.work_orders
                    .Where(x => x.vehicles.client_id == clientId)
                    .ToList();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    orders = orders.Where(x =>
                        (x.status != null &&
                         x.status.ToLower().Contains(search)) ||
                        x.order_id.ToString().Contains(search) ||
                        x.vehicle_id.ToString().Contains(search))
                        .ToList();
                }

                if (sortIndex == 1)
                {
                    orders = orders
                        .OrderBy(x => x.start_date)
                        .ToList();
                }
                else if (sortIndex == 2)
                {
                    orders = orders
                        .OrderByDescending(x => x.start_date)
                        .ToList();
                }
                else
                {
                    orders = orders
                        .OrderByDescending(x => x.start_date)
                        .ToList();
                }

                OrdersDataGrid.ItemsSource = orders;
            }
        }

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            if (IsInitialized)
                ApplySearch();
        }

        private void SortComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (IsInitialized)
                ApplySearch();
        }

        private void DataTabControl_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsInitialized ||
                SearchTextBox == null ||
                SortComboBox == null)
                return;

            SearchTextBox.Clear();
            SortComboBox.SelectedIndex = 0;

            ApplySearch();
        }

        private void ResetButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            SortComboBox.SelectedIndex = 0;

            LoadStatistics();
            ApplySearch();
        }

        private void ChangePasswordButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new ChangePasswordPage());
        }

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите выйти?",
                "Выход",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            AuthService.Logout();

            NavigationService.Navigate(new LoginPage());
        }

        private void ThemeButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ThemeManager.ToggleTheme();
        }
    }
}
