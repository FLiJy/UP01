
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AutoService.Windows
{
    public partial class OrderEditWindow : Window
    {
        private work_orders currentOrder;
        private bool isEdit;

        private ObservableCollection<OrderItem> serviceItems;
        private ObservableCollection<OrderItem> partItems;

        public OrderEditWindow()
        {
            InitializeComponent();

            isEdit = false;
            currentOrder = Core.Core.Context.work_orders.Create();

            LoadEmployees();
            LoadVehicles();
            LoadItems();

            StartDatePicker.SelectedDate = DateTime.Today;
            StatusComboBox.SelectedIndex = 0;
        }

        public OrderEditWindow(work_orders order)
        {
            InitializeComponent();

            isEdit = true;

            currentOrder = Core.Core.Context.work_orders
                .Include("order_services")
                .Include("order_parts")
                .FirstOrDefault(x => x.order_id == order.order_id);

            if (currentOrder == null)
                currentOrder = order;

            TitleTextBlock.Text = "Редактирование заказа";

            LoadEmployees();
            LoadVehicles();
            LoadItems();
            LoadOrder();
        }

        private void LoadEmployees()
        {
            var employees = Core.Core.Context.employees
                .Where(x => x.is_active == true)
                .OrderBy(x => x.last_name)
                .Select(x => new
                {
                    x.employee_id,
                    DisplayName = x.last_name + " " +
                                  x.first_name + " (" +
                                  x.position + ")"
                })
                .ToList();

            EmployeeComboBox.ItemsSource = employees;
        }

        private void LoadVehicles()
        {
            var vehicles = Core.Core.Context.vehicles
                .Select(x => new
                {
                    x.vehicle_id,
                    DisplayName = x.make + " " +
                                  x.model + " - " +
                                  x.license_plate
                })
                .ToList();

            VehicleComboBox.ItemsSource = vehicles;
        }

        private void LoadItems()
        {
            serviceItems = new ObservableCollection<OrderItem>();
            partItems = new ObservableCollection<OrderItem>();

            var services = Core.Core.Context.services
                .OrderBy(x => x.service_name)
                .ToList();

            foreach (var service in services)
            {
                var oldItem = currentOrder.order_services
                    .FirstOrDefault(x => x.service_id == service.service_id);

                serviceItems.Add(new OrderItem(
                    service.service_id,
                    service.service_name,
                    oldItem != null,
                    oldItem != null ? oldItem.quantity : 1,
                    oldItem != null ? oldItem.unit_price : service.price,
                    0,
                    RecalculateTotal));
            }

            var parts = Core.Core.Context.parts
                .OrderBy(x => x.part_name)
                .ToList();

            foreach (var part in parts)
            {
                var oldItem = currentOrder.order_parts
                    .FirstOrDefault(x => x.part_id == part.part_id);

                partItems.Add(new OrderItem(
                    part.part_id,
                    part.part_name,
                    oldItem != null,
                    oldItem != null ? oldItem.quantity : 1,
                    oldItem != null ? oldItem.unit_price : part.sale_price,
                    part.quantity_in_stock,
                    RecalculateTotal));
            }

            ServicesDataGrid.ItemsSource = serviceItems;
            PartsDataGrid.ItemsSource = partItems;

            RecalculateTotal();
        }

        private void LoadOrder()
        {
            EmployeeComboBox.SelectedValue = currentOrder.employee_id;
            VehicleComboBox.SelectedValue = currentOrder.vehicle_id;

            StartDatePicker.SelectedDate = currentOrder.start_date;
            CompletionDatePicker.SelectedDate = currentOrder.completion_date;

            for (int i = 0; i < StatusComboBox.Items.Count; i++)
            {
                ComboBoxItem item = StatusComboBox.Items[i] as ComboBoxItem;

                if (item != null &&
                    item.Content.ToString() == currentOrder.status)
                {
                    StatusComboBox.SelectedIndex = i;
                    break;
                }
            }

            RecalculateTotal();
        }

        private void RecalculateTotal()
        {
            if (serviceItems == null || partItems == null)
                return;

            decimal total = 0;

            foreach (var item in serviceItems.Where(x => x.IsSelected))
            {
                total += item.UnitPrice * item.Quantity;
            }

            foreach (var item in partItems.Where(x => x.IsSelected))
            {
                total += item.UnitPrice * item.Quantity;
            }

            TotalAmountTextBox.Text = total.ToString("N2");
        }

        private void ItemsDataGrid_CellEditEnding(
            object sender,
            DataGridCellEditEndingEventArgs e)
        {
            Dispatcher.BeginInvoke(
                new Action(RecalculateTotal),
                DispatcherPriority.Background);
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            ErrorTextBlock.Text = "";

            ServicesDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            ServicesDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

            PartsDataGrid.CommitEdit(DataGridEditingUnit.Cell, true);
            PartsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);

            if (VehicleComboBox.SelectedValue == null)
            {
                ErrorTextBlock.Text = "Выберите автомобиль.";
                return;
            }

            if (StatusComboBox.SelectedItem == null)
            {
                ErrorTextBlock.Text = "Выберите статус.";
                return;
            }

            if (StartDatePicker.SelectedDate == null)
            {
                ErrorTextBlock.Text = "Выберите дату начала.";
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate.Value;
            DateTime? completionDate = CompletionDatePicker.SelectedDate;

            if (completionDate.HasValue &&
                completionDate.Value < startDate)
            {
                ErrorTextBlock.Text =
                    "Дата завершения не может быть раньше даты начала.";
                return;
            }

            foreach (var item in serviceItems.Where(x => x.IsSelected))
            {
                if (item.Quantity <= 0)
                {
                    ErrorTextBlock.Text =
                        "Количество услуг должно быть больше нуля.";
                    return;
                }
            }

            foreach (var item in partItems.Where(x => x.IsSelected))
            {
                if (item.Quantity <= 0)
                {
                    ErrorTextBlock.Text =
                        "Количество запчастей должно быть больше нуля.";
                    return;
                }

                if (item.Quantity > item.Stock)
                {
                    ErrorTextBlock.Text =
                        "Недостаточно запчастей на складе: " + item.Name;
                    return;
                }
            }

            ComboBoxItem statusItem =
                StatusComboBox.SelectedItem as ComboBoxItem;

            currentOrder.employee_id =
                EmployeeComboBox.SelectedValue == null
                    ? (int?)null
                    : Convert.ToInt32(EmployeeComboBox.SelectedValue);

            currentOrder.vehicle_id =
                Convert.ToInt32(VehicleComboBox.SelectedValue);

            currentOrder.status = statusItem.Content.ToString();
            currentOrder.start_date = startDate;
            currentOrder.completion_date = completionDate;

            decimal total = 0;

            foreach (var item in serviceItems.Where(x => x.IsSelected))
                total += item.UnitPrice * item.Quantity;

            foreach (var item in partItems.Where(x => x.IsSelected))
                total += item.UnitPrice * item.Quantity;

            currentOrder.total_amount = total;

            try
            {
                if (!isEdit)
                {
                    Core.Core.Context.work_orders.Add(currentOrder);
                    Core.Core.Context.SaveChanges();
                }

                Core.Core.Context.order_services.RemoveRange(
                    currentOrder.order_services.ToList());

                Core.Core.Context.order_parts.RemoveRange(
                    currentOrder.order_parts.ToList());

                foreach (var item in serviceItems.Where(x => x.IsSelected))
                {
                    Core.Core.Context.order_services.Add(
                        new order_services
                        {
                            order_id = currentOrder.order_id,
                            service_id = item.ItemId,
                            quantity = item.Quantity,
                            unit_price = item.UnitPrice
                        });
                }

                foreach (var item in partItems.Where(x => x.IsSelected))
                {
                    Core.Core.Context.order_parts.Add(
                        new order_parts
                        {
                            order_id = currentOrder.order_id,
                            part_id = item.ItemId,
                            quantity = item.Quantity,
                            unit_price = item.UnitPrice
                        });
                }

                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    isEdit
                        ? "Заказ успешно изменён."
                        : "Заказ успешно добавлен.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка сохранения заказа:\n\n" + ex.Message,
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
        }
    }

    public class OrderItem : INotifyPropertyChanged
    {
        private bool isSelected;
        private int quantity;
        private readonly Action onChanged;

        public int ItemId { get; set; }
        public string Name { get; set; }
        public decimal UnitPrice { get; set; }
        public int Stock { get; set; }

        public bool IsSelected
        {
            get { return isSelected; }
            set
            {
                isSelected = value;
                OnPropertyChanged("IsSelected");

                if (onChanged != null)
                    onChanged();
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                quantity = value;
                OnPropertyChanged("Quantity");

                if (onChanged != null)
                    onChanged();
            }
        }

        public OrderItem(
            int itemId,
            string name,
            bool selected,
            int itemQuantity,
            decimal unitPrice,
            int stock,
            Action changed)
        {
            ItemId = itemId;
            Name = name;
            isSelected = selected;
            quantity = itemQuantity;
            UnitPrice = unitPrice;
            Stock = stock;
            onChanged = changed;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(
                    this,
                    new PropertyChangedEventArgs(propertyName));
            }
        }
    }
}
