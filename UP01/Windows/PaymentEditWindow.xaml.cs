
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;

namespace AutoService.Windows
{
    public partial class PaymentEditWindow : Window
    {
        private payments currentPayment;
        private bool isEditMode;

        public PaymentEditWindow()
        {
            InitializeComponent();

            currentPayment = new payments();
            isEditMode = false;

            WindowTitle.Text = "Добавление оплаты";

            LoadOrders();

            PaymentDatePicker.SelectedDate = DateTime.Today;
            AmountTextBox.Text = "0";

            PaymentMethodComboBox.SelectedIndex = 0;
            PaymentStatusComboBox.SelectedIndex = 0;
        }

        public PaymentEditWindow(payments payment)
        {
            InitializeComponent();

            currentPayment = payment;
            isEditMode = true;

            WindowTitle.Text = "Редактирование оплаты";

            LoadOrders();

            OrderComboBox.SelectedValue = payment.order_id;
            PaymentDatePicker.SelectedDate = payment.payment_date;

            AmountTextBox.Text =
                payment.amount.ToString(CultureInfo.CurrentCulture);

            SelectComboBoxItem(
                PaymentMethodComboBox,
                payment.payment_method);

            SelectComboBoxItem(
                PaymentStatusComboBox,
                payment.payment_status);
        }

        private void LoadOrders()
        {
            var orders = Core.Core.Context.work_orders
                .OrderByDescending(x => x.start_date)
                .ToList()
                .Select(x => new OrderChoice
                {
                    OrderId = x.order_id,
                    DisplayText =
                        "Заказ №" + x.order_id +
                        " — " + x.status +
                        " — " + x.total_amount.ToString("N2") + " руб."
                })
                .ToList();

            OrderComboBox.ItemsSource = orders;
        }

        private void SelectComboBoxItem(
            System.Windows.Controls.ComboBox comboBox,
            string value)
        {
            foreach (System.Windows.Controls.ComboBoxItem item
                in comboBox.Items)
            {
                if (item.Content.ToString() == value)
                {
                    comboBox.SelectedItem = item;
                    return;
                }
            }

            comboBox.SelectedIndex = -1;
        }

        private void SaveButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            decimal amount;

            if (OrderComboBox.SelectedValue == null)
            {
                MessageBox.Show(
                    "Выберите заказ.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (PaymentDatePicker.SelectedDate == null)
            {
                MessageBox.Show(
                    "Укажите дату оплаты.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!decimal.TryParse(
                AmountTextBox.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out amount))
            {
                MessageBox.Show(
                    "Введите корректную сумму.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show(
                    "Сумма оплаты должна быть больше нуля.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (PaymentMethodComboBox.SelectedItem == null ||
                PaymentStatusComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите способ и статус оплаты.",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            currentPayment.order_id =
                (int)OrderComboBox.SelectedValue;

            currentPayment.payment_date =
                PaymentDatePicker.SelectedDate.Value;

            currentPayment.amount = amount;

            currentPayment.payment_method =
                ((System.Windows.Controls.ComboBoxItem)
                PaymentMethodComboBox.SelectedItem)
                .Content.ToString();

            currentPayment.payment_status =
                ((System.Windows.Controls.ComboBoxItem)
                PaymentStatusComboBox.SelectedItem)
                .Content.ToString();

            try
            {
                if (!isEditMode)
                {
                    Core.Core.Context.payments.Add(currentPayment);
                }

                Core.Core.Context.SaveChanges();

                MessageBox.Show(
                    "Оплата успешно сохранена.",
                    "Готово",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось сохранить оплату:\n\n" + ex.Message,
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

    public class OrderChoice
    {
        public int OrderId { get; set; }

        public string DisplayText { get; set; }
    }
}

