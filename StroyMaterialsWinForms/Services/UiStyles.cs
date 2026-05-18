using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroyMaterialsWinForms.Data;

namespace StroyMaterialsWinForms.Services
{
    public static class UiStyles
    {
        public static readonly Color MainBackground = Color.White;
        public static readonly Color SecondaryBackground = Color.FromArgb(0xDA, 0xA5, 0x20);
        public static readonly Color Accent = Color.FromArgb(0xB8, 0x86, 0x0B);
        public static readonly Color HighDiscount = Color.FromArgb(0xF4, 0xA4, 0x60);
        public static readonly Color NoStock = Color.LightBlue;

        public static void ApplyForm(Form form)
        {
            form.BackColor = MainBackground;
            form.Font = new Font("Calibri", 10F, FontStyle.Regular, GraphicsUnit.Point);
            Icon icon = LoadIcon();
            if (icon != null)
            {
                form.Icon = icon;
            }
        }

        public static Button CreateAccentButton(string text)
        {
            Button button = new Button();
            button.Text = text;
            button.BackColor = Accent;
            button.ForeColor = Color.White;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.Height = 34;
            button.Cursor = Cursors.Hand;
            return button;
        }

        public static Icon LoadIcon()
        {
            string path = Path.Combine(Db.ImagesDirectory, "app.ico");
            try
            {
                if (File.Exists(path))
                {
                    return new Icon(path);
                }
            }
            catch
            {
            }

            return null;
        }
    }
}
