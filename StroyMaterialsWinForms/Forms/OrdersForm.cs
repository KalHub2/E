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
    public sealed class OrdersForm : Form
    {
        private UserSession _session;
        private OrderRepository _repository;
        private DataGridView _ordersGrid;
        private List<OrderView> _orders;

        public OrdersForm(UserSession session)
        {
            _session = session;
            _repository = new OrderRepository();
            _orders = new List<OrderView>();

            UiStyles.ApplyForm(this);
            Text = "Заказы";
            StartPosition = FormStartPosition.CenterParent;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1100, 650);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 70,
                BackColor = UiStyles.SecondaryBackground
            };
            Controls.Add(header);

            Label title = new Label
            {
                Left = 20,
                Top = 18,
                Width = 350,
                Height = 30,
                Text = "Заказы",
                Font = new Font("Calibri", 18F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(title);

            Button backButton = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Width = 110,
                Height = 32,
                Top = 18,
                Text = "Назад"
            };
            backButton.Left = header.Width - backButton.Width - 15;
            backButton.Click += delegate { Close(); };
            header.Controls.Add(backButton);
            header.Resize += delegate { backButton.Left = header.Width - backButton.Width - 15; };

            Panel tools = new Panel
            {
                Dock = DockStyle.Top,
                Height = _session.IsAdmin ? 58 : 12,
                BackColor = Color.WhiteSmoke
            };
            Controls.Add(tools);

            Button addButton = UiStyles.CreateAccentButton("Добавить заказ");
            addButton.Left = 20;
            addButton.Top = 12;
            addButton.Width = 140;
            addButton.Visible = _session.IsAdmin;
            addButton.Click += delegate { OpenEditor(0); };
            tools.Controls.Add(addButton);

            Button editButton = UiStyles.CreateAccentButton("Редактировать");
            editButton.Left = 175;
            editButton.Top = 12;
            editButton.Width = 130;
            editButton.Visible = _session.IsAdmin;
            editButton.Click += delegate { EditSelected(); };
            tools.Controls.Add(editButton);

            Button deleteButton = UiStyles.CreateAccentButton("Удалить");
            deleteButton.Left = 320;
            deleteButton.Top = 12;
            deleteButton.Width = 100;
            deleteButton.Visible = _session.IsAdmin;
            deleteButton.Click += delegate { DeleteSelected(); };
            tools.Controls.Add(deleteButton);

            _ordersGrid = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = false,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells
            };
            AddColumns();
            Controls.Add(_ordersGrid);

            Load += delegate { LoadOrders(); };
            _ordersGrid.CellDoubleClick += delegate { if (_session.IsAdmin) EditSelected(); };
        }

        private void AddColumns()
        {
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "№", DataPropertyName = "OrderId", Width = 60 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата заказа", DataPropertyName = "OrderDateText", Width = 110 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Дата доставки", DataPropertyName = "DeliveryDateText", Width = 115 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Пункт выдачи", DataPropertyName = "PickupAddress", Width = 260 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Клиент", DataPropertyName = "ClientFullName", Width = 210 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Код", DataPropertyName = "ReceiveCode", Width = 70 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Статус", DataPropertyName = "StatusName", Width = 100 });
            _ordersGrid.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Состав заказа", DataPropertyName = "ItemsText", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        }

        private void LoadOrders()
        {
            try
            {
                _orders = _repository.GetOrders();
                _ordersGrid.DataSource = null;
                _ordersGrid.DataSource = _orders;
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось загрузить заказы из базы данных.\n\n" + ex.Message);
            }
        }

        private int GetSelectedOrderId()
        {
            if (_ordersGrid.CurrentRow == null || _ordersGrid.CurrentRow.DataBoundItem == null)
            {
                return 0;
            }

            OrderView order = _ordersGrid.CurrentRow.DataBoundItem as OrderView;
            return order == null ? 0 : order.OrderId;
        }

        private void EditSelected()
        {
            int orderId = GetSelectedOrderId();
            if (orderId == 0)
            {
                MessageService.Warning("Выберите заказ для редактирования.");
                return;
            }

            OpenEditor(orderId);
        }

        private void OpenEditor(int orderId)
        {
            if (!_session.IsAdmin)
            {
                MessageService.Warning("Добавление и редактирование заказов доступно только администратору.");
                return;
            }

            using (OrderEditForm form = new OrderEditForm(orderId))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadOrders();
                }
            }
        }

        private void DeleteSelected()
        {
            if (!_session.IsAdmin)
            {
                MessageService.Warning("Удаление заказов доступно только администратору.");
                return;
            }

            int orderId = GetSelectedOrderId();
            if (orderId == 0)
            {
                MessageService.Warning("Выберите заказ для удаления.");
                return;
            }

            if (!MessageService.Confirm("Удалить заказ №" + orderId.ToString(CultureInfo.InvariantCulture) + "? Операция необратима."))
            {
                return;
            }

            try
            {
                _repository.DeleteOrder(orderId);
                MessageService.Info("Заказ удален.");
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось удалить заказ.\n\n" + ex.Message);
            }
        }
    }
}
