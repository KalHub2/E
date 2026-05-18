using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using StroyMaterialsWinForms.Data;
using StroyMaterialsWinForms.Models;
using StroyMaterialsWinForms.Services;

namespace StroyMaterialsWinForms.Forms
{
    public sealed class OrderEditForm : Form
    {
        private int _orderId;
        private OrderRepository _orderRepository;
        private ProductRepository _productRepository;
        private Order _order;
        private List<Product> _products;

        private DateTimePicker _orderDatePicker;
        private DateTimePicker _deliveryDatePicker;
        private ComboBox _pickupComboBox;
        private ComboBox _clientComboBox;
        private ComboBox _statusComboBox;
        private TextBox _receiveCodeTextBox;
        private DataGridView _itemsGrid;

        public OrderEditForm(int orderId)
        {
            _orderId = orderId;
            _orderRepository = new OrderRepository();
            _productRepository = new ProductRepository();
            _products = new List<Product>();

            UiStyles.ApplyForm(this);
            Text = orderId == 0 ? "Добавление заказа" : "Редактирование заказа";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(820, 640);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = UiStyles.SecondaryBackground
            };
            Controls.Add(header);

            Label title = new Label
            {
                Left = 18,
                Top = 16,
                Width = 550,
                Height = 28,
                Text = Text,
                Font = new Font("Calibri", 16F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(title);

            int labelLeft = 25;
            int inputLeft = 170;
            int top = 85;
            int row = 38;

            _orderDatePicker = AddDatePicker(labelLeft, inputLeft, top, "Дата заказа:");
            _deliveryDatePicker = AddDatePicker(labelLeft, inputLeft, top + row, "Дата доставки:");
            _pickupComboBox = AddComboBox(labelLeft, inputLeft, top + row * 2, "Пункт выдачи:", 570);
            _clientComboBox = AddComboBox(labelLeft, inputLeft, top + row * 3, "Клиент:", 350);
            _statusComboBox = AddComboBox(labelLeft, inputLeft, top + row * 4, "Статус:", 220);
            _receiveCodeTextBox = AddTextBox(labelLeft, inputLeft, top + row * 5, "Код получения:");

            Label itemsLabel = new Label
            {
                Left = 25,
                Top = 320,
                Width = 180,
                Height = 22,
                Text = "Товары заказа:"
            };
            Controls.Add(itemsLabel);

            _itemsGrid = new DataGridView
            {
                Left = 25,
                Top = 345,
                Width = 760,
                Height = 180,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };
            Controls.Add(_itemsGrid);

            Button addItemButton = UiStyles.CreateAccentButton("Добавить позицию");
            addItemButton.Left = 25;
            addItemButton.Top = 535;
            addItemButton.Width = 155;
            addItemButton.Click += delegate { AddItemRow(); };
            Controls.Add(addItemButton);

            Button deleteItemButton = new Button
            {
                Left = 195,
                Top = 535,
                Width = 145,
                Height = 34,
                Text = "Удалить позицию"
            };
            deleteItemButton.Click += delegate { DeleteItemRow(); };
            Controls.Add(deleteItemButton);

            Button saveButton = UiStyles.CreateAccentButton("Сохранить");
            saveButton.Left = 540;
            saveButton.Top = 535;
            saveButton.Width = 120;
            saveButton.Click += SaveButton_Click;
            Controls.Add(saveButton);

            Button cancelButton = new Button
            {
                Left = 675,
                Top = 535,
                Width = 110,
                Height = 34,
                Text = "Отмена"
            };
            cancelButton.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(cancelButton);

            Load += OrderEditForm_Load;
        }

        private DateTimePicker AddDatePicker(int labelLeft, int inputLeft, int top, string caption)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 130, Height = 22, Text = caption };
            Controls.Add(label);
            DateTimePicker picker = new DateTimePicker
            {
                Left = inputLeft,
                Top = top,
                Width = 180,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy"
            };
            Controls.Add(picker);
            return picker;
        }

        private ComboBox AddComboBox(int labelLeft, int inputLeft, int top, string caption, int width)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 130, Height = 22, Text = caption };
            Controls.Add(label);
            ComboBox comboBox = new ComboBox
            {
                Left = inputLeft,
                Top = top,
                Width = width,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            Controls.Add(comboBox);
            return comboBox;
        }

        private TextBox AddTextBox(int labelLeft, int inputLeft, int top, string caption)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 130, Height = 22, Text = caption };
            Controls.Add(label);
            TextBox textBox = new TextBox { Left = inputLeft, Top = top, Width = 180 };
            Controls.Add(textBox);
            return textBox;
        }

        private void OrderEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                _products = _productRepository.GetProducts();

                _pickupComboBox.DataSource = _orderRepository.GetPickupPoints();
                _pickupComboBox.DisplayMember = "Name";
                _pickupComboBox.ValueMember = "Id";

                _clientComboBox.DataSource = _orderRepository.GetClients();
                _clientComboBox.DisplayMember = "Name";
                _clientComboBox.ValueMember = "Id";

                _statusComboBox.DataSource = _orderRepository.GetStatuses();
                _statusComboBox.DisplayMember = "Name";
                _statusComboBox.ValueMember = "Id";

                ConfigureItemsGrid();

                if (_orderId == 0)
                {
                    _order = new Order
                    {
                        OrderDate = DateTime.Today,
                        DeliveryDate = DateTime.Today.AddDays(3),
                        ReceiveCode = new Random().Next(100, 999)
                    };
                }
                else
                {
                    _order = _orderRepository.GetOrder(_orderId);
                    if (_order == null)
                    {
                        MessageService.Error("Заказ не найден в базе данных.");
                        DialogResult = DialogResult.Cancel;
                        Close();
                        return;
                    }
                }

                FillForm();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось открыть форму заказа.\n\n" + ex.Message);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void ConfigureItemsGrid()
        {
            _itemsGrid.Columns.Clear();

            DataGridViewComboBoxColumn productColumn = new DataGridViewComboBoxColumn
            {
                HeaderText = "Товар",
                DataPropertyName = "ProductId",
                DataSource = _products,
                DisplayMember = "DisplayName",
                ValueMember = "ProductId",
                Width = 560
            };
            _itemsGrid.Columns.Add(productColumn);
            _itemsGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Количество", DataPropertyName = "Quantity", Width = 120 });
        }

        private void FillForm()
        {
            _orderDatePicker.Value = _order.OrderDate == DateTime.MinValue ? DateTime.Today : _order.OrderDate;
            _deliveryDatePicker.Value = _order.DeliveryDate == DateTime.MinValue ? DateTime.Today.AddDays(3) : _order.DeliveryDate;
            _receiveCodeTextBox.Text = _order.ReceiveCode.ToString(CultureInfo.InvariantCulture);

            if (_order.PickupPointId > 0)
            {
                _pickupComboBox.SelectedValue = _order.PickupPointId;
            }

            if (_order.ClientUserId > 0)
            {
                _clientComboBox.SelectedValue = _order.ClientUserId;
            }

            if (_order.StatusId > 0)
            {
                _statusComboBox.SelectedValue = _order.StatusId;
            }

            _itemsGrid.Rows.Clear();
            foreach (OrderItem item in _order.Items)
            {
                _itemsGrid.Rows.Add(item.ProductId, item.Quantity);
            }

            if (_order.Items.Count == 0)
            {
                AddItemRow();
            }
        }

        private void AddItemRow()
        {
            if (_products.Count == 0)
            {
                MessageService.Warning("В базе нет товаров для добавления в заказ.");
                return;
            }

            _itemsGrid.Rows.Add(_products[0].ProductId, 1);
        }

        private void DeleteItemRow()
        {
            if (_itemsGrid.CurrentRow == null)
            {
                MessageService.Warning("Выберите позицию заказа для удаления.");
                return;
            }

            _itemsGrid.Rows.Remove(_itemsGrid.CurrentRow);
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                Order order = BuildOrderFromForm();
                if (order == null)
                {
                    return;
                }

                _orderRepository.SaveOrder(order);
                MessageService.Info("Данные заказа сохранены.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось сохранить заказ. Проверьте введенные данные.\n\n" + ex.Message);
            }
        }

        private Order BuildOrderFromForm()
        {
            if (_pickupComboBox.SelectedItem == null || _clientComboBox.SelectedItem == null || _statusComboBox.SelectedItem == null)
            {
                MessageService.Warning("Заполните пункт выдачи, клиента и статус заказа.");
                return null;
            }

            if (_deliveryDatePicker.Value.Date < _orderDatePicker.Value.Date)
            {
                MessageService.Warning("Дата доставки не может быть раньше даты заказа.");
                return null;
            }

            int receiveCode;
            if (!int.TryParse(_receiveCodeTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out receiveCode) || receiveCode <= 0)
            {
                MessageService.Warning("Код получения должен быть положительным целым числом.");
                _receiveCodeTextBox.Focus();
                return null;
            }

            List<OrderItem> items = new List<OrderItem>();
            foreach (DataGridViewRow row in _itemsGrid.Rows)
            {
                if (row.IsNewRow)
                {
                    continue;
                }

                object productValue = row.Cells[0].Value;
                object quantityValue = row.Cells[1].Value;
                if (productValue == null || quantityValue == null)
                {
                    continue;
                }

                int productId = Convert.ToInt32(productValue, CultureInfo.InvariantCulture);
                int quantity;
                if (!int.TryParse(Convert.ToString(quantityValue), NumberStyles.Integer, CultureInfo.InvariantCulture, out quantity) || quantity <= 0)
                {
                    MessageService.Warning("Количество в каждой позиции заказа должно быть положительным целым числом.");
                    return null;
                }

                items.Add(new OrderItem { ProductId = productId, Quantity = quantity });
            }

            if (items.Count == 0)
            {
                MessageService.Warning("Добавьте хотя бы одну позицию в заказ.");
                return null;
            }

            LookupItem pickup = (LookupItem)_pickupComboBox.SelectedItem;
            LookupItem client = (LookupItem)_clientComboBox.SelectedItem;
            LookupItem status = (LookupItem)_statusComboBox.SelectedItem;

            _order.OrderDate = _orderDatePicker.Value.Date;
            _order.DeliveryDate = _deliveryDatePicker.Value.Date;
            _order.PickupPointId = pickup.Id;
            _order.ClientUserId = client.Id;
            _order.StatusId = status.Id;
            _order.ReceiveCode = receiveCode;
            _order.Items = items;
            return _order;
        }
    }
}
