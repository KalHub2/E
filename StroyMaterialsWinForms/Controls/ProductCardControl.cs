using System;
using System.Drawing;
using System.Windows.Forms;
using StroyMaterialsWinForms.Models;
using StroyMaterialsWinForms.Services;

namespace StroyMaterialsWinForms.Controls
{
    public sealed class ProductCardControl : UserControl
    {
        private PictureBox _pictureBox;
        private Label _nameLabel;
        private Label _categoryLabel;
        private Label _descriptionLabel;
        private Label _manufacturerLabel;
        private Label _supplierLabel;
        private Label _unitLabel;
        private Label _stockLabel;
        private Label _discountLabel;
        private Label _priceLabel;
        private Label _finalPriceLabel;
        private bool _selected;

        public ProductCardControl(Product product)
        {
            Product = product;
            Height = 170;
            Margin = new Padding(8, 6, 8, 6);
            BorderStyle = BorderStyle.FixedSingle;
            Cursor = Cursors.Hand;
            BackColor = GetBackgroundColor(product);
            Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);

            _pictureBox = new PictureBox
            {
                Left = 12,
                Top = 12,
                Width = 130,
                Height = 130,
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(_pictureBox);

            _nameLabel = CreateLabel(155, 10, 530, 24, product.Name + " [" + product.Article + "]", true);
            _categoryLabel = CreateLabel(155, 38, 520, 20, "Категория: " + product.CategoryName, false);
            _descriptionLabel = CreateLabel(155, 62, 600, 42, "Описание: " + product.Description, false);
            _manufacturerLabel = CreateLabel(155, 108, 300, 20, "Производитель: " + product.ManufacturerName, false);
            _supplierLabel = CreateLabel(155, 130, 300, 20, "Поставщик: " + product.SupplierName, false);
            _unitLabel = CreateLabel(470, 108, 180, 20, "Ед. изм.: " + product.UnitName, false);
            _stockLabel = CreateLabel(470, 130, 210, 20, "На складе: " + product.StockQuantity.ToString(), false);
            _discountLabel = CreateLabel(700, 108, 160, 20, "Скидка: " + product.Discount.ToString() + "%", false);
            _priceLabel = CreateLabel(700, 130, 100, 22, product.Price.ToString("N2") + " руб.", false);
            _finalPriceLabel = CreateLabel(805, 130, 150, 22, string.Empty, false);

            if (product.Discount > 0)
            {
                _priceLabel.ForeColor = Color.Red;
                _priceLabel.Font = new Font(Font, FontStyle.Strikeout);
                _finalPriceLabel.Text = product.FinalPrice.ToString("N2") + " руб.";
                _finalPriceLabel.ForeColor = Color.Black;
            }
            else
            {
                _priceLabel.ForeColor = Color.Black;
                _finalPriceLabel.Visible = false;
            }

            try
            {
                _pictureBox.Image = ImageService.LoadImageCopy(product.PhotoPath);
            }
            catch
            {
                _pictureBox.Image = ImageService.LoadImageCopy(ImageService.DefaultImageRelativePath);
            }

            WireClickEvents(this);
        }

        public Product Product { get; private set; }

        public event EventHandler ProductClicked;
        public event EventHandler ProductDoubleClicked;

        public void SetSelected(bool selected)
        {
            _selected = selected;
            Padding = selected ? new Padding(3) : new Padding(0);
            BackColor = selected ? Color.FromArgb(245, 245, 220) : GetBackgroundColor(Product);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (_selected)
            {
                using (Pen pen = new Pen(UiStyles.Accent, 3))
                {
                    e.Graphics.DrawRectangle(pen, 1, 1, Width - 3, Height - 3);
                }
            }
        }

        private Label CreateLabel(int left, int top, int width, int height, string text, bool bold)
        {
            Label label = new Label
            {
                Left = left,
                Top = top,
                Width = width,
                Height = height,
                Text = text,
                AutoEllipsis = true,
                BackColor = Color.Transparent,
                Font = new Font("Calibri", bold ? 11F : 10F, bold ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point)
            };
            Controls.Add(label);
            return label;
        }

        private static Color GetBackgroundColor(Product product)
        {
            if (product.StockQuantity == 0)
            {
                return UiStyles.NoStock;
            }

            if (product.Discount > 12)
            {
                return UiStyles.HighDiscount;
            }

            return Color.White;
        }

        private void WireClickEvents(Control control)
        {
            control.Click += delegate { OnProductClicked(); };
            control.DoubleClick += delegate { OnProductDoubleClicked(); };
            foreach (Control child in control.Controls)
            {
                WireClickEvents(child);
            }
        }

        private void OnProductClicked()
        {
            EventHandler handler = ProductClicked;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }

        private void OnProductDoubleClicked()
        {
            EventHandler handler = ProductDoubleClicked;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
