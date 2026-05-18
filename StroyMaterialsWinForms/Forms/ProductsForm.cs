using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using StroyMaterialsWinForms.Controls;
using StroyMaterialsWinForms.Data;
using StroyMaterialsWinForms.Models;
using StroyMaterialsWinForms.Services;

namespace StroyMaterialsWinForms.Forms
{
    public sealed class ProductsForm : Form
    {
        private UserSession _session;
        private ProductRepository _repository;
        private FlowLayoutPanel _productsPanel;
        private TextBox _searchTextBox;
        private ComboBox _manufacturerComboBox;
        private ComboBox _sortComboBox;
        private Label _countLabel;
        private Button _addButton;
        private Button _editButton;
        private Button _deleteButton;
        private Product _selectedProduct;
        private ProductCardControl _selectedCard;
        private bool _editFormOpened;
        private List<Product> _allProducts;

        public ProductsForm(UserSession session)
        {
            _session = session;
            _repository = new ProductRepository();
            _allProducts = new List<Product>();

            UiStyles.ApplyForm(this);
            Text = "Список товаров";
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            MinimumSize = new Size(1050, 650);

            Panel header = BuildHeader();
            Controls.Add(header);

            Panel toolsPanel = BuildToolsPanel();
            Controls.Add(toolsPanel);

            _productsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.White
            };
            _productsPanel.Resize += delegate { ResizeCards(); };
            Controls.Add(_productsPanel);

            Load += delegate { LoadData(); };

            _searchTextBox.TextChanged += delegate { ApplyFilters(); };
            _manufacturerComboBox.SelectedIndexChanged += delegate { ApplyFilters(); };
            _sortComboBox.SelectedIndexChanged += delegate { ApplyFilters(); };
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 78,
                BackColor = UiStyles.SecondaryBackground
            };

            PictureBox logo = new PictureBox
            {
                Left = 15,
                Top = 9,
                Width = 60,
                Height = 60,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            try
            {
                logo.Image = ImageService.LoadImageCopy("Images\\icon.png");
            }
            catch
            {
            }
            header.Controls.Add(logo);

            Label title = new Label
            {
                Left = 90,
                Top = 18,
                Width = 420,
                Height = 35,
                Text = "Список товаров",
                Font = new Font("Calibri", 18F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(title);

            Label userLabel = new Label
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Left = 620,
                Top = 16,
                Width = 350,
                Height = 22,
                TextAlign = ContentAlignment.MiddleRight,
                Text = _session.FullName + " (" + _session.RoleName + ")",
                ForeColor = Color.White,
                Font = new Font("Calibri", 11F, FontStyle.Bold)
            };
            header.Controls.Add(userLabel);
            header.Resize += delegate { userLabel.Left = header.Width - userLabel.Width - 130; };

            Button logoutButton = new Button
            {
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Width = 105,
                Height = 32,
                Top = 14,
                Text = "Выйти"
            };
            logoutButton.Left = header.Width - logoutButton.Width - 15;
            logoutButton.Click += delegate { Close(); };
            header.Controls.Add(logoutButton);
            header.Resize += delegate { logoutButton.Left = header.Width - logoutButton.Width - 15; };

            return header;
        }

        private Panel BuildToolsPanel()
        {
            Panel tools = new Panel
            {
                Dock = DockStyle.Top,
                Height = _session.CanUseCatalogTools ? 115 : 50,
                BackColor = Color.WhiteSmoke
            };

            _countLabel = new Label
            {
                Left = 20,
                Top = 15,
                Width = 360,
                Height = 24,
                Font = new Font("Calibri", 11F, FontStyle.Bold)
            };
            tools.Controls.Add(_countLabel);

            _searchTextBox = new TextBox { Left = 20, Top = 62, Width = 270 };
            tools.Controls.Add(_searchTextBox);

            _manufacturerComboBox = new ComboBox
            {
                Left = 310,
                Top = 61,
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            tools.Controls.Add(_manufacturerComboBox);

            _sortComboBox = new ComboBox
            {
                Left = 560,
                Top = 61,
                Width = 230,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _sortComboBox.Items.AddRange(new object[]
            {
                "Без сортировки",
                "Количество на складе ↑",
                "Количество на складе ↓",
                "Цена ↑",
                "Цена ↓",
                "Скидка ↑",
                "Скидка ↓"
            });
            _sortComboBox.SelectedIndex = 0;
            tools.Controls.Add(_sortComboBox);

            Button ordersButton = UiStyles.CreateAccentButton("Заказы");
            ordersButton.Left = 810;
            ordersButton.Top = 58;
            ordersButton.Width = 100;
            ordersButton.Visible = _session.CanViewOrders;
            ordersButton.Click += OrdersButton_Click;
            tools.Controls.Add(ordersButton);

            _addButton = UiStyles.CreateAccentButton("Добавить товар");
            _addButton.Left = 925;
            _addButton.Top = 58;
            _addButton.Width = 130;
            _addButton.Visible = _session.IsAdmin;
            _addButton.Click += delegate { OpenProductEditor(null); };
            tools.Controls.Add(_addButton);

            _editButton = UiStyles.CreateAccentButton("Редактировать");
            _editButton.Left = 1070;
            _editButton.Top = 58;
            _editButton.Width = 125;
            _editButton.Visible = _session.IsAdmin;
            _editButton.Click += delegate { EditSelectedProduct(); };
            tools.Controls.Add(_editButton);

            _deleteButton = UiStyles.CreateAccentButton("Удалить");
            _deleteButton.Left = 1210;
            _deleteButton.Top = 58;
            _deleteButton.Width = 90;
            _deleteButton.Visible = _session.IsAdmin;
            _deleteButton.Click += delegate { DeleteSelectedProduct(); };
            tools.Controls.Add(_deleteButton);

            if (!_session.CanUseCatalogTools)
            {
                _searchTextBox.Visible = false;
                _manufacturerComboBox.Visible = false;
                _sortComboBox.Visible = false;
            }

            return tools;
        }

        private void LoadData()
        {
            try
            {
                _allProducts = _repository.GetProducts();
                LoadManufacturers();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось загрузить список товаров из базы данных.\n\n" + ex.Message);
            }
        }

        private void LoadManufacturers()
        {
            _manufacturerComboBox.DataSource = null;
            _manufacturerComboBox.DataSource = _repository.GetManufacturersForFilter();
            _manufacturerComboBox.DisplayMember = "Name";
            _manufacturerComboBox.ValueMember = "Id";
        }

        private void ApplyFilters()
        {
            IEnumerable<Product> query = _allProducts;

            if (_session.CanUseCatalogTools)
            {
                string search = _searchTextBox.Text.Trim().ToLower(CultureInfo.CurrentCulture);
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string[] words = search.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                    query = query.Where(product => words.All(word => ProductContains(product, word)));
                }

                LookupItem manufacturer = _manufacturerComboBox.SelectedItem as LookupItem;
                if (manufacturer != null && manufacturer.Id > 0)
                {
                    query = query.Where(product => product.ManufacturerId == manufacturer.Id);
                }

                query = ApplySort(query);
            }

            RenderProducts(query.ToList());
        }

        private IEnumerable<Product> ApplySort(IEnumerable<Product> query)
        {
            switch (_sortComboBox.SelectedIndex)
            {
                case 1:
                    return query.OrderBy(product => product.StockQuantity);
                case 2:
                    return query.OrderByDescending(product => product.StockQuantity);
                case 3:
                    return query.OrderBy(product => product.Price);
                case 4:
                    return query.OrderByDescending(product => product.Price);
                case 5:
                    return query.OrderBy(product => product.Discount);
                case 6:
                    return query.OrderByDescending(product => product.Discount);
                default:
                    return query.OrderBy(product => product.ProductId);
            }
        }

        private static bool ProductContains(Product product, string word)
        {
            string haystack = string.Join(" ", new[]
            {
                product.Article,
                product.Name,
                product.CategoryName,
                product.Description,
                product.ManufacturerName,
                product.SupplierName,
                product.UnitName
            }).ToLower(CultureInfo.CurrentCulture);

            return haystack.Contains(word);
        }

        private void RenderProducts(List<Product> products)
        {
            _productsPanel.SuspendLayout();
            try
            {
                foreach (Control control in _productsPanel.Controls)
                {
                    control.Dispose();
                }
                _productsPanel.Controls.Clear();
                _selectedProduct = null;
                _selectedCard = null;

                foreach (Product product in products)
                {
                    ProductCardControl card = new ProductCardControl(product);
                    card.Width = Math.Max(900, _productsPanel.ClientSize.Width - 30);
                    card.ProductClicked += Card_ProductClicked;
                    card.ProductDoubleClicked += Card_ProductDoubleClicked;
                    _productsPanel.Controls.Add(card);
                }

                _countLabel.Text = "Показано товаров: " + products.Count.ToString(CultureInfo.InvariantCulture) + " из " + _allProducts.Count.ToString(CultureInfo.InvariantCulture);
            }
            finally
            {
                _productsPanel.ResumeLayout();
            }
        }

        private void ResizeCards()
        {
            foreach (Control control in _productsPanel.Controls)
            {
                control.Width = Math.Max(900, _productsPanel.ClientSize.Width - 30);
            }
        }

        private void Card_ProductClicked(object sender, EventArgs e)
        {
            ProductCardControl card = sender as ProductCardControl;
            if (card == null)
            {
                return;
            }

            if (_selectedCard != null)
            {
                _selectedCard.SetSelected(false);
            }

            _selectedCard = card;
            _selectedCard.SetSelected(true);
            _selectedProduct = card.Product;
        }

        private void Card_ProductDoubleClicked(object sender, EventArgs e)
        {
            if (_session.IsAdmin)
            {
                ProductCardControl card = sender as ProductCardControl;
                if (card != null)
                {
                    OpenProductEditor(card.Product);
                }
            }
        }

        private void EditSelectedProduct()
        {
            if (_selectedProduct == null)
            {
                MessageService.Warning("Выберите товар в списке, затем нажмите кнопку редактирования.");
                return;
            }

            OpenProductEditor(_selectedProduct);
        }

        private void OpenProductEditor(Product product)
        {
            if (!_session.IsAdmin)
            {
                MessageService.Warning("Добавление и редактирование товаров доступно только администратору.");
                return;
            }

            if (_editFormOpened)
            {
                MessageService.Warning("Окно добавления/редактирования уже открыто. Завершите работу с ним перед изменением другого товара.");
                return;
            }

            _editFormOpened = true;
            using (ProductEditForm editForm = new ProductEditForm(product == null ? 0 : product.ProductId))
            {
                editForm.FormClosed += delegate { _editFormOpened = false; };
                if (editForm.ShowDialog(this) == DialogResult.OK)
                {
                    LoadData();
                }
            }
        }

        private void DeleteSelectedProduct()
        {
            if (!_session.IsAdmin)
            {
                MessageService.Warning("Удаление товаров доступно только администратору.");
                return;
            }

            if (_selectedProduct == null)
            {
                MessageService.Warning("Выберите товар, который необходимо удалить.");
                return;
            }

            try
            {
                if (_repository.ProductUsedInOrders(_selectedProduct.ProductId))
                {
                    MessageService.Warning("Выбранный товар присутствует в заказе. По условию задания такой товар удалять нельзя.");
                    return;
                }

                if (!MessageService.Confirm("Удалить товар «" + _selectedProduct.Name + "»? Операция необратима."))
                {
                    return;
                }

                string oldImage = _selectedProduct.PhotoPath;
                _repository.DeleteProduct(_selectedProduct.ProductId);
                ImageService.DeleteIfCustomImage(oldImage);
                MessageService.Info("Товар удален.");
                LoadData();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось удалить товар.\n\n" + ex.Message);
            }
        }

        private void OrdersButton_Click(object sender, EventArgs e)
        {
            if (!_session.CanViewOrders)
            {
                MessageService.Warning("Просмотр заказов доступен менеджеру и администратору.");
                return;
            }

            using (OrdersForm ordersForm = new OrdersForm(_session))
            {
                ordersForm.ShowDialog(this);
            }
        }
    }
}
