using System;
using System.Data.Entity;
using System.Collections.Generic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using AutoService.Core;
using AutoService.Windows;
using Xceed.Words.NET;
using Xceed.Document.NET;
using Xceed;

namespace AutoService.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();

            SortComboBox.SelectedIndex = 0;

            LoadEmployees();
            LoadAdmin();
            LoadClients();
            LoadVehicles();
            LoadOrders();
            LoadOrderStatusFilter();
            LoadStatistics();
            LoadParts();
            LoadServices();
            LoadPayments();
        }


        private void LoadAdmin()
        {
            if (AuthService.CurrentUser == null)
                return;

            AdminNameTextBlock.Text =
                AuthService.CurrentUser.first_name
                + " "
                + AuthService.CurrentUser.last_name;
        }
        private void LoadEmployees()
        {
            EmployeesDataGrid.ItemsSource = Core.Core.Context.employees
                .OrderBy(x => x.last_name)
                .ThenBy(x => x.first_name)
                .ToList();
        }

        private void LoadClients()
        {
            ClientsDataGrid.ItemsSource =
                Core.Core.Context.clients
                    .OrderBy(x => x.last_name)
                    .ToList();
        }


        private void LoadVehicles()
        {
            VehiclesDataGrid.ItemsSource =
                Core.Core.Context.vehicles
                    .OrderBy(x => x.make)
                    .ToList();
        }


        private void LoadOrders()
        {
            OrdersDataGrid.ItemsSource =
                Core.Core.Context.work_orders
                    .Include("employees")
                    .Include("vehicles")
                    .Include("payments")
                    .OrderByDescending(x => x.start_date)
                    .ToList();
        }
        private void LoadOrderStatusFilter()
        {
            List<string> statuses = new List<string>();

            statuses.Add("Все статусы");

            List<string> databaseStatuses = Core.Core.Context.work_orders
                .Select(x => x.status)
                .Where(x => x != null && x != "")
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            statuses.AddRange(databaseStatuses);

            OrderStatusFilterComboBox.ItemsSource = statuses;
            OrderStatusFilterComboBox.SelectedIndex = 0;
        }
        private void LoadParts()
        {
            PartsDataGrid.ItemsSource =
                Core.Core.Context.parts
                    .OrderBy(x => x.part_name)
                    .ToList();
        }



        // =========================
        // ПОИСК
        // =========================

        private void SearchTextBox_TextChanged(
            object sender,
            TextChangedEventArgs e)
        {
            ApplySearch();
        }



        private void ApplySearch()
        {
            string search = SearchTextBox.Text.Trim().ToLower();
            int tabIndex = AdminTabControl.SelectedIndex;
            int sortIndex = SortComboBox.SelectedIndex;

            // СОТРУДНИКИ
            if (tabIndex == 0)
            {
                var employees = Core.Core.Context.employees.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    employees = employees.Where(x =>
                        (x.first_name ?? "").ToLower().Contains(search) ||
                        (x.last_name ?? "").ToLower().Contains(search) ||
                        (x.phone ?? "").ToLower().Contains(search) ||
                        (x.position ?? "").ToLower().Contains(search));
                }

                if (sortIndex == 1)
                    employees = employees.OrderBy(x => x.first_name);
                else if (sortIndex == 2)
                    employees = employees.OrderBy(x => x.last_name);
                else
                    employees = employees.OrderBy(x => x.employee_id);

                EmployeesDataGrid.ItemsSource = employees.ToList();
            }

            // КЛИЕНТЫ
            else if (tabIndex == 1)
            {
                var clients = Core.Core.Context.clients.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    clients = clients.Where(x =>
                        (x.first_name ?? "").ToLower().Contains(search) ||
                        (x.last_name ?? "").ToLower().Contains(search) ||
                        (x.phone ?? "").ToLower().Contains(search) ||
                        (x.email ?? "").ToLower().Contains(search));
                }

                if (sortIndex == 1)
                    clients = clients.OrderBy(x => x.first_name);
                else if (sortIndex == 2)
                    clients = clients.OrderBy(x => x.last_name);
                else
                    clients = clients.OrderBy(x => x.client_id);

                ClientsDataGrid.ItemsSource = clients.ToList();
            }

            // АВТОМОБИЛИ
            else if (tabIndex == 2)
            {
                var vehicles = Core.Core.Context.vehicles.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    vehicles = vehicles.Where(x =>
                        (x.vin ?? "").ToLower().Contains(search) ||
                        (x.make ?? "").ToLower().Contains(search) ||
                        (x.model ?? "").ToLower().Contains(search) ||
                        (x.license_plate ?? "").ToLower().Contains(search));
                }

                if (sortIndex == 1)
                    vehicles = vehicles.OrderBy(x => x.make);
                else if (sortIndex == 2)
                    vehicles = vehicles.OrderBy(x => x.model);
                else
                    vehicles = vehicles.OrderBy(x => x.vehicle_id);

                VehiclesDataGrid.ItemsSource = vehicles.ToList();
            }

            // ЗАКАЗЫ
            else if (AdminTabControl.SelectedIndex == 3)
            {
                var orders = Core.Core.Context.work_orders
                    .Include("employees")
                    .Include("vehicles")
                    .AsQueryable();

                // Поиск по статусу, номеру заказа,
                // сотруднику и автомобилю
                if (!string.IsNullOrWhiteSpace(search))
                {
                    int orderId;

                    bool isOrderId = int.TryParse(search, out orderId);

                    orders = orders.Where(x =>
                        (x.status ?? "").ToLower().Contains(search) ||
                        (x.employees.first_name ?? "").ToLower().Contains(search) ||
                        (x.employees.last_name ?? "").ToLower().Contains(search) ||
                        (x.vehicles.make ?? "").ToLower().Contains(search) ||
                        (x.vehicles.model ?? "").ToLower().Contains(search) ||
                        (x.vehicles.license_plate ?? "").ToLower().Contains(search) ||
                        (isOrderId && x.order_id == orderId));
                }

                // Фильтрация по выбранному статусу
                string selectedStatus =
                    OrderStatusFilterComboBox.SelectedItem as string;

                if (!string.IsNullOrWhiteSpace(selectedStatus) &&
                    selectedStatus != "Все статусы")
                {
                    orders = orders.Where(x => x.status == selectedStatus);
                }

                // Сортировка
                if (SortComboBox.SelectedIndex == 1)
                {
                    orders = orders.OrderBy(x => x.status);
                }
                else
                {
                    orders = orders.OrderByDescending(x => x.start_date);
                }

                OrdersDataGrid.ItemsSource = orders.ToList();
            }

            // ЗАПЧАСТИ
            else if (tabIndex == 4)
            {
                var parts = Core.Core.Context.parts.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    parts = parts.Where(x =>
                        (x.part_name ?? "").ToLower().Contains(search) ||
                        (x.article ?? "").ToLower().Contains(search) ||
                        (x.category_name ?? "").ToLower().Contains(search) ||
                        (x.supplier_name ?? "").ToLower().Contains(search));
                }

                if (sortIndex == 1)
                    parts = parts.OrderBy(x => x.part_name);
                else if (sortIndex == 2)
                    parts = parts.OrderBy(x => x.category_name);
                else
                    parts = parts.OrderBy(x => x.part_id);

                PartsDataGrid.ItemsSource = parts.ToList();
            }

            // УСЛУГИ
            else if (tabIndex == 5)
            {
                var services = Core.Core.Context.services.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                {
                    services = services.Where(x =>
                        (x.service_name ?? "").ToLower().Contains(search) ||
                        (x.description ?? "").ToLower().Contains(search));
                }

                if (sortIndex == 1)
                    services = services.OrderBy(x => x.service_name);
                else if (sortIndex == 2)
                    services = services.OrderBy(x => x.price);
                else
                    services = services.OrderBy(x => x.service_id);

                ServicesDataGrid.ItemsSource = services.ToList();
            }
        }





        // =========================
        // СОРТИРОВКА
        // =========================

        private void SortComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsInitialized)
                return;

            ApplySearch();
        }

        // =========================
        // ФИЛЬТРАЦИЯ ЗАКАЗОВ ПО СТАТУСУ
        // =========================

        private void OrderStatusFilterComboBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsInitialized)
                return;

            ApplySearch();
        }


        // =========================
        // ВКЛАДКИ
        // =========================

        private void AdminTabControl_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e)
        {
            if (!IsInitialized)
                return;

            // Игнорируем события SelectionChanged от вложенных элементов,
            // например ComboBox внутри вкладок.
            if (!ReferenceEquals(e.OriginalSource, AdminTabControl))
                return;

            SearchTextBox.Clear();
            SortComboBox.SelectedIndex = 0;
            OrderStatusFilterComboBox.SelectedIndex = 0;

            ApplySearch();
        }


        // =========================
        // СБРОС
        // =========================


        private void ResetButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            SearchTextBox.Clear();
            SortComboBox.SelectedIndex = 0;
            OrderStatusFilterComboBox.SelectedIndex = 0;

            ApplySearch();

            LoadStatistics();
        }



        // =========================
        // СТАТИСТИКА
        // =========================

        private void LoadStatistics()
        {
            int clients =
                Core.Core.Context.clients.Count();

            int vehicles =
                Core.Core.Context.vehicles.Count();

            int orders =
                Core.Core.Context.work_orders.Count();

            StatisticsTextBlock.Text =
                "Клиентов: " + clients +
                "\nАвтомобилей: " + vehicles +
                "\nЗаказов: " + orders;
        }
        private void LoadServices()
        {
            ServicesDataGrid.ItemsSource =
                Core.Core.Context.services
                    .OrderBy(x => x.service_name)
                    .ToList();
        }

        private void LoadPayments()
        {
            PaymentsDataGrid.ItemsSource =
                Core.Core.Context.payments
                    .OrderByDescending(x => x.payment_date)
                    .ToList();
        }

        private void AddPaymentButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            PaymentEditWindow window =
                new PaymentEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadPayments();
            }
        }

        private void EditPaymentButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            payments selectedPayment =
                PaymentsDataGrid.SelectedItem as payments;

            if (selectedPayment == null)
            {
                MessageBox.Show(
                    "Выберите оплату для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            PaymentEditWindow window =
                new PaymentEditWindow(selectedPayment);

            if (window.ShowDialog() == true)
            {
                LoadPayments();
            }
        }

        private void DeletePaymentButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            payments selectedPayment =
                PaymentsDataGrid.SelectedItem as payments;

            if (selectedPayment == null)
            {
                MessageBox.Show(
                    "Выберите оплату для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result =
                MessageBox.Show(
                    "Удалить оплату №" +
                    selectedPayment.payment_id + "?",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Core.Core.Context.payments.Remove(selectedPayment);

                Core.Core.Context.SaveChanges();

                LoadPayments();

                MessageBox.Show(
                    "Оплата успешно удалена.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить оплату:\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }




        private void RefreshStatisticsButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            LoadStatistics();

            MessageBox.Show(
                "Статистика обновлена.",
                "Статистика",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }


        private void AddClientButton_Click(
         object sender,
         RoutedEventArgs e)
        {
            ClientEditWindow window =
                new ClientEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadClients();
            }
        }


        private void EditClientButton_Click(
         object sender,
         RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите клиента для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ClientEditWindow window =
                new ClientEditWindow(
                    ClientsDataGrid.SelectedItem);

            if (window.ShowDialog() == true)
            {
                LoadClients();
            }
        }


        private void DeleteClientButton_Click(
     object sender,
     RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите клиента для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            dynamic client =
                ClientsDataGrid.SelectedItem;

            MessageBoxResult result =
                MessageBox.Show(
                    "Вы действительно хотите удалить клиента "
                    + client.first_name + " "
                    + client.last_name
                    + "?\n\n"
                    + "Также будут удалены связанные автомобили и заказы.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Core.Core.Context.clients.Remove(client);

                Core.Core.Context.SaveChanges();

                LoadClients();
                LoadVehicles();
                LoadOrders();
                LoadStatistics();

                MessageBox.Show(
                    "Клиент успешно удалён.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить клиента.\n\n"
                    + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void AddVehicleButton_Click(
        object sender,
        RoutedEventArgs e)
        {
            VehicleEditWindow window =
            new VehicleEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadVehicles();
                LoadStatistics();
            }
        }


        private void EditVehicleButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите автомобиль для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            vehicles vehicle =
                VehiclesDataGrid.SelectedItem
                as vehicles;

            if (vehicle == null)
                return;

            VehicleEditWindow window =
                new VehicleEditWindow(vehicle);

            if (window.ShowDialog() == true)
            {
                LoadVehicles();
            }
        }


        private void DeleteVehicleButton_Click(
        object sender,
        RoutedEventArgs e)
        {
            if (VehiclesDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите автомобиль для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            vehicles vehicle =
                VehiclesDataGrid.SelectedItem
                as vehicles;

            if (vehicle == null)
                return;

            MessageBoxResult result =
                MessageBox.Show(
                    "Вы действительно хотите удалить автомобиль "
                    + vehicle.make + " "
                    + vehicle.model
                    + "?\n\n"
                    + "Связанные заказы также будут удалены.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Core.Core.Context.vehicles.Remove(vehicle);

                Core.Core.Context.SaveChanges();

                LoadVehicles();
                LoadOrders();
                LoadStatistics();

                MessageBox.Show(
                    "Автомобиль успешно удалён.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить автомобиль.\n\n"
                    + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        private void AddOrderButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            OrderEditWindow window = new OrderEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }


        private void EditOrderButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите заказ.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            work_orders order =
                OrdersDataGrid.SelectedItem
                as work_orders;

            if (order == null)
                return;


            OrderEditWindow window =
                new OrderEditWindow(order);

            if (window.ShowDialog() == true)
            {
                LoadOrders();
            }
        }


        private void DeleteOrderButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите заказ.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            work_orders order =
                OrdersDataGrid.SelectedItem
                as work_orders;

            if (order == null)
                return;


            MessageBoxResult result =
                MessageBox.Show(
                    "Вы действительно хотите удалить заказ №"
                    + order.order_id
                    + "?",
                    "Подтверждение",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;


            try
            {
                Core.Core.Context.work_orders.Remove(order);

                Core.Core.Context.SaveChanges();

                LoadOrders();

                MessageBox.Show(
                    "Заказ удалён.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить заказ:\n\n"
                    + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


        // =========================
        // СМЕНА ПАРОЛЯ
        // =========================

        private void ChangePasswordButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            NavigationService.Navigate(
                new ChangePasswordPage());
        }


        // =========================
        // ВЫХОД
        // =========================

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            MessageBoxResult result =
                MessageBox.Show(
                    "Вы действительно хотите выйти?",
                    "Выход",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            AuthService.Logout();

            NavigationService.Navigate(
                new LoginPage());
        }


        // =========================
        // ОТЧЁТ
        // =========================
        private void ExportDocxButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ReportService.ExportWord();
        }


        private void ExportPdfButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ReportService.ExportPdf();
        }



        private void ExportXlsxButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ReportService.ExportExcel();

        }

        private void StatisticsButton_Click(object sender, RoutedEventArgs e)
        {
            StatisticWindow window = new StatisticWindow();

            window.ShowDialog();
        }



        private void ThemeButton_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.ToggleTheme();
        }

        private void AddEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            EmployeeEditWindow window = new EmployeeEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadEmployees();
            }
        }

        private void EditEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            employees selectedEmployee = EmployeesDataGrid.SelectedItem as employees;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для редактирования.");
                return;
            }

            EmployeeEditWindow window = new EmployeeEditWindow(selectedEmployee);

            if (window.ShowDialog() == true)
            {
                LoadEmployees();
            }
        }

        private void DeleteEmployeeButton_Click(object sender, RoutedEventArgs e)
        {
            employees selectedEmployee = EmployeesDataGrid.SelectedItem as employees;

            if (selectedEmployee == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления.");
                return;
            }

            bool hasOrders = Core.Core.Context.work_orders
                .Any(x => x.employee_id == selectedEmployee.employee_id);

            if (hasOrders)
            {
                MessageBox.Show(
                    "Нельзя удалить сотрудника, за которым закреплены заказы.\n" +
                    "Сначала переназначьте эти заказы.",
                    "Удаление невозможно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить сотрудника " +
                selectedEmployee.last_name + " " + selectedEmployee.first_name + "?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Core.Core.Context.employees.Remove(selectedEmployee);
                Core.Core.Context.SaveChanges();

                LoadEmployees();

                MessageBox.Show("Сотрудник успешно удалён.");
            }
        }

        // =========================
        // ЗАПЧАСТИ - ДОБАВЛЕНИЕ
        // =========================

        private void AddPartButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            PartEditWindow window = new PartEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadParts();
            }
        }


        // =========================
        // ЗАПЧАСТИ - РЕДАКТИРОВАНИЕ
        // =========================

        private void EditPartButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            parts selectedPart =
                PartsDataGrid.SelectedItem as parts;

            if (selectedPart == null)
            {
                MessageBox.Show(
                    "Выберите запчасть для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            PartEditWindow window =
                new PartEditWindow(selectedPart);

            if (window.ShowDialog() == true)
            {
                LoadParts();
            }
        }


        // =========================
        // ЗАПЧАСТИ - УДАЛЕНИЕ
        // =========================

        private void DeletePartButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            parts selectedPart =
                PartsDataGrid.SelectedItem as parts;

            if (selectedPart == null)
            {
                MessageBox.Show(
                    "Выберите запчасть для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool hasOrders = Core.Core.Context.order_parts
                .Any(x => x.part_id == selectedPart.part_id);

            if (hasOrders)
            {
                MessageBox.Show(
                    "Нельзя удалить эту запчасть, так как она используется в заказах.",
                    "Удаление невозможно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить запчасть \""
                + selectedPart.part_name + "\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Core.Core.Context.parts.Remove(selectedPart);
                Core.Core.Context.SaveChanges();

                LoadParts();

                MessageBox.Show(
                    "Запчасть успешно удалена.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить запчасть:\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // =========================
        // УСЛУГИ - ДОБАВЛЕНИЕ
        // =========================

        private void AddServiceButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ServiceEditWindow window = new ServiceEditWindow();

            if (window.ShowDialog() == true)
            {
                LoadServices();
            }
        }


        // =========================
        // УСЛУГИ - РЕДАКТИРОВАНИЕ
        // =========================

        private void EditServiceButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            services selectedService =
                ServicesDataGrid.SelectedItem as services;

            if (selectedService == null)
            {
                MessageBox.Show(
                    "Выберите услугу для редактирования.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            ServiceEditWindow window =
                new ServiceEditWindow(selectedService);

            if (window.ShowDialog() == true)
            {
                LoadServices();
            }
        }


        // =========================
        // УСЛУГИ - УДАЛЕНИЕ
        // =========================

        private void DeleteServiceButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            services selectedService =
                ServicesDataGrid.SelectedItem as services;

            if (selectedService == null)
            {
                MessageBox.Show(
                    "Выберите услугу для удаления.",
                    "Внимание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            bool hasOrders = Core.Core.Context.order_services
                .Any(x => x.service_id == selectedService.service_id);

            if (hasOrders)
            {
                MessageBox.Show(
                    "Нельзя удалить эту услугу, так как она используется в заказах.",
                    "Удаление невозможно",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Вы действительно хотите удалить услугу \"" +
                selectedService.service_name + "\"?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result != MessageBoxResult.Yes)
                return;

            try
            {
                Core.Core.Context.services.Remove(selectedService);

                Core.Core.Context.SaveChanges();

                LoadServices();

                MessageBox.Show(
                    "Услуга успешно удалена.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось удалить услугу:\n\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }


    }
}

