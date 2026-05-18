using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using StroyMaterialsWinForms.Data;
using StroyMaterialsWinForms.Models;
using StroyMaterialsWinForms.Services;

namespace StroyMaterialsWinForms.Forms
{
    public sealed class ProductEditForm : Form
    {
        private int _productId;
        private ProductRepository _repository;
        private Product _product;
        private string _selectedImagePath;

        private TextBox _idTextBox;
        private TextBox _articleTextBox;
        private TextBox _nameTextBox;
        private ComboBox _categoryComboBox;
        private TextBox _descriptionTextBox;
        private ComboBox _manufacturerComboBox;
        private TextBox _supplierTextBox;
        private TextBox _priceTextBox;
        private TextBox _unitTextBox;
        private TextBox _stockTextBox;
        private TextBox _discountTextBox;
        private PictureBox _pictureBox;

        public ProductEditForm(int productId)
        {
            _productId = productId;
            _repository = new ProductRepository();

            UiStyles.ApplyForm(this);
            Text = productId == 0 ? "Добавление товара" : "Редактирование товара";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(780, 680);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = UiStyles.SecondaryBackground
            };
            Controls.Add(header);

            Label title = new Label
            {
                Left = 20,
                Top = 16,
                Width = 620,
                Height = 30,
                Text = Text,
                Font = new Font("Calibri", 16F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(title);

            Panel content = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };
            Controls.Add(content);

            int leftLabel = 260;
            int leftInput = 420;
            int top = 25;
            int row = 38;

            _pictureBox = new PictureBox
            {
                Left = 30,
                Top = 30,
                Width = 200,
                Height = 150,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            content.Controls.Add(_pictureBox);

            Button chooseImageButton = UiStyles.CreateAccentButton("Выбрать фото");
            chooseImageButton.Left = 30;
            chooseImageButton.Top = 195;
            chooseImageButton.Width = 200;
            chooseImageButton.Click += ChooseImageButton_Click;
            content.Controls.Add(chooseImageButton);

            _idTextBox = AddTextBox(content, leftLabel, leftInput, top, "ID товара:", true);
            _articleTextBox = AddTextBox(content, leftLabel, leftInput, top + row, "Артикул:", true);
            _nameTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 2, "Наименование:", false);
            _categoryComboBox = AddComboBox(content, leftLabel, leftInput, top + row * 3, "Категория:");
            _descriptionTextBox = AddMultilineTextBox(content, leftLabel, leftInput, top + row * 4, "Описание:");
            _manufacturerComboBox = AddComboBox(content, leftLabel, leftInput, top + row * 6 + 22, "Производитель:");
            _supplierTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 7 + 22, "Поставщик:", false);
            _priceTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 8 + 22, "Цена:", false);
            _unitTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 9 + 22, "Ед. измерения:", false);
            _stockTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 10 + 22, "Кол-во на складе:", false);
            _discountTextBox = AddTextBox(content, leftLabel, leftInput, top + row * 11 + 22, "Скидка, %:", false);

            Button saveButton = UiStyles.CreateAccentButton("Сохранить");
            saveButton.Left = 420;
            saveButton.Top = 555;
            saveButton.Width = 135;
            saveButton.Click += SaveButton_Click;
            content.Controls.Add(saveButton);

            Button cancelButton = new Button
            {
                Left = 575,
                Top = 555,
                Width = 120,
                Height = 34,
                Text = "Отмена"
            };
            cancelButton.Click += delegate { DialogResult = DialogResult.Cancel; Close(); };
            content.Controls.Add(cancelButton);

            Load += ProductEditForm_Load;
        }

        private void ProductEditForm_Load(object sender, EventArgs e)
        {
            try
            {
                _categoryComboBox.DataSource = _repository.GetCategories();
                _categoryComboBox.DisplayMember = "Name";
                _categoryComboBox.ValueMember = "Id";

                _manufacturerComboBox.DataSource = _repository.GetManufacturers();
                _manufacturerComboBox.DisplayMember = "Name";
                _manufacturerComboBox.ValueMember = "Id";

                if (_productId == 0)
                {
                    _product = new Product
                    {
                        ProductId = 0,
                        Article = _repository.GenerateArticle(),
                        PhotoPath = ImageService.DefaultImageRelativePath,
                        Discount = 0,
                        StockQuantity = 0,
                        Price = 0m
                    };
                    _idTextBox.Visible = false;
                    foreach (Control control in _idTextBox.Parent.Controls)
                    {
                        Label label = control as Label;
                        if (label != null && label.Text == "ID товара:")
                        {
                            label.Visible = false;
                            break;
                        }
                    }
                }
                else
                {
                    _product = _repository.GetProduct(_productId);
                    if (_product == null)
                    {
                        MessageService.Error("Товар не найден в базе данных.");
                        DialogResult = DialogResult.Cancel;
                        Close();
                        return;
                    }
                }

                FillForm();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось открыть форму товара.\n\n" + ex.Message);
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void FillForm()
        {
            _idTextBox.Text = _product.ProductId == 0 ? string.Empty : _product.ProductId.ToString(CultureInfo.InvariantCulture);
            _articleTextBox.Text = _product.Article;
            _nameTextBox.Text = _product.Name;
            _descriptionTextBox.Text = _product.Description;
            _supplierTextBox.Text = _product.SupplierName;
            _priceTextBox.Text = _product.Price.ToString("0.00", CultureInfo.CurrentCulture);
            _unitTextBox.Text = _product.UnitName;
            _stockTextBox.Text = _product.StockQuantity.ToString(CultureInfo.InvariantCulture);
            _discountTextBox.Text = _product.Discount.ToString(CultureInfo.InvariantCulture);

            if (_product.CategoryId > 0)
            {
                _categoryComboBox.SelectedValue = _product.CategoryId;
            }

            if (_product.ManufacturerId > 0)
            {
                _manufacturerComboBox.SelectedValue = _product.ManufacturerId;
            }

            try
            {
                _pictureBox.Image = ImageService.LoadImageCopy(_product.PhotoPath);
            }
            catch
            {
                _pictureBox.Image = ImageService.LoadImageCopy(ImageService.DefaultImageRelativePath);
            }
        }

        private static TextBox AddTextBox(Control parent, int labelLeft, int inputLeft, int top, string caption, bool readOnly)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 150, Height = 22, Text = caption };
            parent.Controls.Add(label);

            TextBox textBox = new TextBox { Left = inputLeft, Top = top, Width = 270, ReadOnly = readOnly };
            parent.Controls.Add(textBox);
            return textBox;
        }

        private static ComboBox AddComboBox(Control parent, int labelLeft, int inputLeft, int top, string caption)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 150, Height = 22, Text = caption };
            parent.Controls.Add(label);

            ComboBox comboBox = new ComboBox
            {
                Left = inputLeft,
                Top = top,
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            parent.Controls.Add(comboBox);
            return comboBox;
        }

        private static TextBox AddMultilineTextBox(Control parent, int labelLeft, int inputLeft, int top, string caption)
        {
            Label label = new Label { Left = labelLeft, Top = top + 4, Width = 150, Height = 22, Text = caption };
            parent.Controls.Add(label);

            TextBox textBox = new TextBox
            {
                Left = inputLeft,
                Top = top,
                Width = 270,
                Height = 82,
                Multiline = true,
                ScrollBars = ScrollBars.Vertical
            };
            parent.Controls.Add(textBox);
            return textBox;
        }

        private void ChooseImageButton_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите изображение товара";
                dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp|Все файлы|*.*";
                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                _selectedImagePath = dialog.FileName;
                try
                {
                    using (Image image = Image.FromFile(_selectedImagePath))
                    {
                        _pictureBox.Image = new Bitmap(image);
                    }
                }
                catch (Exception ex)
                {
                    _selectedImagePath = null;
                    MessageService.Error("Выбранный файл не удалось открыть как изображение.\n\n" + ex.Message);
                }
            }
        }

        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                Product product = BuildProductFromForm();
                if (product == null)
                {
                    return;
                }

                string oldImage = _product.PhotoPath;
                if (!string.IsNullOrWhiteSpace(_selectedImagePath))
                {
                    product.PhotoPath = ImageService.SaveProductImage(_selectedImagePath, product.Article);
                }
                else if (string.IsNullOrWhiteSpace(product.PhotoPath))
                {
                    product.PhotoPath = ImageService.DefaultImageRelativePath;
                }

                _repository.SaveProduct(product);
                if (!string.IsNullOrWhiteSpace(_selectedImagePath) && !string.Equals(oldImage, product.PhotoPath, StringComparison.OrdinalIgnoreCase))
                {
                    ImageService.DeleteIfCustomImage(oldImage);
                }

                MessageService.Info("Данные товара сохранены.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageService.Error("Не удалось сохранить товар. Проверьте введенные данные и повторите попытку.\n\n" + ex.Message);
            }
        }

        private Product BuildProductFromForm()
        {
            string name = _nameTextBox.Text.Trim();
            string supplier = _supplierTextBox.Text.Trim();
            string unit = _unitTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageService.Warning("Введите наименование товара.");
                _nameTextBox.Focus();
                return null;
            }

            if (_categoryComboBox.SelectedItem == null)
            {
                MessageService.Warning("Выберите категорию товара.");
                _categoryComboBox.Focus();
                return null;
            }

            if (_manufacturerComboBox.SelectedItem == null)
            {
                MessageService.Warning("Выберите производителя товара.");
                _manufacturerComboBox.Focus();
                return null;
            }

            if (string.IsNullOrWhiteSpace(supplier))
            {
                MessageService.Warning("Введите поставщика товара.");
                _supplierTextBox.Focus();
                return null;
            }

            if (string.IsNullOrWhiteSpace(unit))
            {
                MessageService.Warning("Введите единицу измерения.");
                _unitTextBox.Focus();
                return null;
            }

            decimal price;
            if (!TryParseDecimal(_priceTextBox.Text, out price) || price < 0m)
            {
                MessageService.Warning("Цена должна быть неотрицательным числом. Можно использовать сотые части, например 125,50.");
                _priceTextBox.Focus();
                return null;
            }

            int stock;
            if (!int.TryParse(_stockTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out stock) || stock < 0)
            {
                MessageService.Warning("Количество на складе должно быть целым неотрицательным числом.");
                _stockTextBox.Focus();
                return null;
            }

            int discount;
            if (!int.TryParse(_discountTextBox.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out discount) || discount < 0 || discount > 100)
            {
                MessageService.Warning("Скидка должна быть целым числом от 0 до 100.");
                _discountTextBox.Focus();
                return null;
            }

            LookupItem category = (LookupItem)_categoryComboBox.SelectedItem;
            LookupItem manufacturer = (LookupItem)_manufacturerComboBox.SelectedItem;

            _product.Name = name;
            _product.Article = string.IsNullOrWhiteSpace(_product.Article) ? _repository.GenerateArticle() : _product.Article;
            _product.CategoryId = category.Id;
            _product.CategoryName = category.Name;
            _product.ManufacturerId = manufacturer.Id;
            _product.ManufacturerName = manufacturer.Name;
            _product.SupplierId = _repository.GetOrCreateSupplier(supplier);
            _product.SupplierName = supplier;
            _product.UnitId = _repository.GetOrCreateUnit(unit);
            _product.UnitName = unit;
            _product.Price = price;
            _product.StockQuantity = stock;
            _product.Discount = discount;
            _product.Description = description;

            return _product;
        }

        private static bool TryParseDecimal(string text, out decimal value)
        {
            text = text.Trim();
            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out value))
            {
                return true;
            }

            return decimal.TryParse(text.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out value);
        }
    }
}
