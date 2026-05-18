using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using StroyMaterialsWinForms.Data;
using StroyMaterialsWinForms.Models;
using StroyMaterialsWinForms.Services;

namespace StroyMaterialsWinForms.Forms
{
    public sealed class LoginForm : Form
    {
        private TextBox _loginTextBox;
        private TextBox _passwordTextBox;
        private UserRepository _userRepository;

        public LoginForm()
        {
            _userRepository = new UserRepository();
            UiStyles.ApplyForm(this);
            Text = "ООО «СтройМатериалы» - вход";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(520, 420);

            Panel header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = UiStyles.SecondaryBackground
            };
            Controls.Add(header);

            PictureBox logo = new PictureBox
            {
                Left = 25,
                Top = 15,
                Width = 90,
                Height = 90,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            string logoPath = Path.Combine(Db.ImagesDirectory, "icon.png");
            if (File.Exists(logoPath))
            {
                logo.Image = ImageService.LoadImageCopy("Images\\icon.png");
            }
            header.Controls.Add(logo);

            Label title = new Label
            {
                Left = 130,
                Top = 35,
                Width = 350,
                Height = 60,
                Text = "ООО «СтройМатериалы»\nИнформационная система",
                Font = new Font("Calibri", 17F, FontStyle.Bold),
                ForeColor = Color.White
            };
            header.Controls.Add(title);

            Label loginLabel = new Label { Left = 80, Top = 165, Width = 120, Text = "Логин:" };
            Controls.Add(loginLabel);
            _loginTextBox = new TextBox { Left = 205, Top = 160, Width = 230 };
            Controls.Add(_loginTextBox);

            Label passwordLabel = new Label { Left = 80, Top = 215, Width = 120, Text = "Пароль:" };
            Controls.Add(passwordLabel);
            _passwordTextBox = new TextBox { Left = 205, Top = 210, Width = 230, UseSystemPasswordChar = true };
            Controls.Add(_passwordTextBox);

            Button loginButton = UiStyles.CreateAccentButton("Войти");
            loginButton.Left = 205;
            loginButton.Top = 270;
            loginButton.Width = 230;
            loginButton.Click += LoginButton_Click;
            Controls.Add(loginButton);

            Button guestButton = new Button
            {
                Left = 205,
                Top = 315,
                Width = 230,
                Height = 34,
                Text = "Войти как гость"
            };
            guestButton.Click += delegate { OpenProducts(UserSession.CreateGuest()); };
            Controls.Add(guestButton);

            AcceptButton = loginButton;
        }

        private void LoginButton_Click(object sender, EventArgs e)
        {
            string login = _loginTextBox.Text.Trim();
            string password = _passwordTextBox.Text;

            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            {
                MessageService.Warning("Введите логин и пароль. Данные учетной записи берутся из базы данных.");
                return;
            }

            try
            {
                UserSession session = _userRepository.Authenticate(login, password);
                if (session == null)
                {
                    MessageService.Error("Пользователь с указанным логином и паролем не найден. Проверьте введенные данные и повторите попытку.");
                    return;
                }

                OpenProducts(session);
            }
            catch (Exception ex)
            {
                MessageService.Error("Во время авторизации произошла ошибка. Проверьте подключение к базе данных.\n\n" + ex.Message);
            }
        }

        private void OpenProducts(UserSession session)
        {
            Hide();
            using (ProductsForm productsForm = new ProductsForm(session))
            {
                productsForm.ShowDialog(this);
            }

            _passwordTextBox.Clear();
            Show();
            _loginTextBox.Focus();
        }
    }
}
