using System;
using System.Windows.Forms;
using StroyMaterialsWinForms.Data;
using StroyMaterialsWinForms.Forms;

namespace StroyMaterialsWinForms
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DatabaseInitializer.EnsureCreated();
                Application.Run(new LoginForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось подготовить приложение к запуску.\n\n" +
                    "Проверьте, что установлен 64-разрядный Microsoft Access Database Engine/Office и что файл Database\\StroyMaterials.accdb не открыт в Microsoft Access.\n\n" +
                    "Техническая информация: " + ex.Message,
                    "Ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
