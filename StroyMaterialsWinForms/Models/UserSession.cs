namespace StroyMaterialsWinForms.Models
{
    public sealed class UserSession
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string RoleName { get; set; }
        public string Login { get; set; }
        public bool IsGuest { get; set; }

        public bool IsAdmin
        {
            get { return RoleName == "Администратор"; }
        }

        public bool IsManager
        {
            get { return RoleName == "Менеджер"; }
        }

        public bool IsClient
        {
            get { return RoleName == "Авторизированный клиент"; }
        }

        public bool CanUseCatalogTools
        {
            get { return IsAdmin || IsManager; }
        }

        public bool CanViewOrders
        {
            get { return IsAdmin || IsManager; }
        }

        public static UserSession CreateGuest()
        {
            return new UserSession
            {
                UserId = 0,
                FullName = "Гость",
                RoleName = "Гость",
                Login = string.Empty,
                IsGuest = true
            };
        }
    }
}
