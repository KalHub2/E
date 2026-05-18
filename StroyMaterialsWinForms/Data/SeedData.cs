using System;

namespace StroyMaterialsWinForms.Data
{
    internal sealed class ProductSeed
    {
        public ProductSeed(string article, string name, string unitName, decimal price, string supplierName, string manufacturerName, string categoryName, int discount, int stockQuantity, string description, string photoPath)
        {
            Article = article;
            Name = name;
            UnitName = unitName;
            Price = price;
            SupplierName = supplierName;
            ManufacturerName = manufacturerName;
            CategoryName = categoryName;
            Discount = discount;
            StockQuantity = stockQuantity;
            Description = description;
            PhotoPath = photoPath;
        }

        public string Article { get; private set; }
        public string Name { get; private set; }
        public string UnitName { get; private set; }
        public decimal Price { get; private set; }
        public string SupplierName { get; private set; }
        public string ManufacturerName { get; private set; }
        public string CategoryName { get; private set; }
        public int Discount { get; private set; }
        public int StockQuantity { get; private set; }
        public string Description { get; private set; }
        public string PhotoPath { get; private set; }
    }

    internal sealed class UserSeed
    {
        public UserSeed(string roleName, string fullName, string login, string password)
        {
            RoleName = roleName;
            FullName = fullName;
            Login = login;
            Password = password;
        }

        public string RoleName { get; private set; }
        public string FullName { get; private set; }
        public string Login { get; private set; }
        public string Password { get; private set; }
    }

    internal sealed class OrderItemSeed
    {
        public OrderItemSeed(string article, int quantity)
        {
            Article = article;
            Quantity = quantity;
        }

        public string Article { get; private set; }
        public int Quantity { get; private set; }
    }

    internal sealed class OrderSeed
    {
        public OrderSeed(int orderNumber, string orderDate, string deliveryDate, int pickupPointId, string clientFullName, int receiveCode, string statusName, OrderItemSeed[] items)
        {
            OrderNumber = orderNumber;
            OrderDate = DateTime.ParseExact(orderDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            DeliveryDate = DateTime.ParseExact(deliveryDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
            PickupPointId = pickupPointId;
            ClientFullName = clientFullName;
            ReceiveCode = receiveCode;
            StatusName = statusName;
            Items = items;
        }

        public int OrderNumber { get; private set; }
        public DateTime OrderDate { get; private set; }
        public DateTime DeliveryDate { get; private set; }
        public int PickupPointId { get; private set; }
        public string ClientFullName { get; private set; }
        public int ReceiveCode { get; private set; }
        public string StatusName { get; private set; }
        public OrderItemSeed[] Items { get; private set; }
    }

    internal static class SeedData
    {
        public static readonly string[] Roles =
        {
            "Администратор",
            "Менеджер",
            "Авторизированный клиент"
        };

        public static readonly ProductSeed[] Products =
        {
            new ProductSeed("PMEZMH", "Цемент", "шт.", 440m, "М500", "М500", "Общестроительные материалы", 8, 34, "Цемент Евроцемент М500 Д0 ЦЕМ I 42,5 50 кг", "Images\\PMEZMH.jpg"),
            new ProductSeed("BPV4MM", "Пленка техническая", "шт.", 8m, "Изостронг", "Изостронг", "Общестроительные материалы", 8, 2, "Пленка техническая полиэтиленовая Изостронг 60 мк 3 м рукав 1,5 м, пог.м", "Images\\BPV4MM.jpg"),
            new ProductSeed("JVL42J", "Пленка техническая", "шт.", 13m, "Изостронг", "Изостронг", "Общестроительные материалы", 4, 34, "Пленка техническая полиэтиленовая Изостронг 100 мк 3 м рукав 1,5 м, пог.м", "Images\\JVL42J.jpg"),
            new ProductSeed("F895RB", "Песок строительный", "шт.", 102m, "Knauf", "Knauf", "Общестроительные материалы", 6, 7, "Песок строительный 50 кг", "Images\\F895RB.jpg"),
            new ProductSeed("3XBOTN", "Керамзит фракция", "шт.", 110m, "MixMaster", "MixMaster", "Общестроительные материалы", 5, 21, "Керамзит фракция 10-20 мм 0,05 куб.м", "Images\\3XBOTN.jpg"),
            new ProductSeed("3L7RCZ", "Газобетон", "шт.", 7400m, "ЛСР", "ЛСР", "Стеновые и фасадные материалы", 2, 20, "Газобетон ЛСР 100х250х625 мм D400", "Images\\3L7RCZ.jpg"),
            new ProductSeed("S72AM3", "Пазогребневая плита ", "шт.", 500m, "ВОЛМА", "ВОЛМА", "Стеновые и фасадные материалы", 5, 35, "Пазогребневая плита ВОЛМА Гидро 667х500х80 мм полнотелая", "Images\\S72AM3.jpg"),
            new ProductSeed("2G3280", "Угол наружный", "шт.", 795m, "Vinylon", "Vinylon", "Стеновые и фасадные материалы", 9, 20, "Угол наружный Vinylon 3050 мм серо-голубой", "Images\\2G3280.jpg"),
            new ProductSeed("MIO8YV", "Кирпич", "шт.", 30m, "ВОЛМА", "ВОЛМА", "Стеновые и фасадные материалы", 9, 31, "Кирпич рядовой Боровичи полнотелый М150 250х120х65 мм 1NF", "Images\\MIO8YV.jpg"),
            new ProductSeed("UER2QD", "Скоба для пазогребневой плиты", "шт.", 25m, "Knauf", "Knauf", "Стеновые и фасадные материалы", 8, 27, "Скоба для пазогребневой плиты Knauf С1 120х100 мм", "Images\\UER2QD.jpg"),
            new ProductSeed("ZR70B4", "Кирпич", "шт.", 16m, "Павловский завод", "Павловский завод", "Стеновые и фасадные материалы", 3, 0, "Кирпич рядовой силикатный Павловский завод полнотелый М200 250х120х65 мм 1NF", "Images\\picture.png"),
            new ProductSeed("LPDDM4", "Штукатурка гипсовая", "шт.", 500m, "Knauf", "Knauf", "Сухие строительные смеси и гидроизоляция", 6, 38, "Штукатурка гипсовая Knauf Ротбанд 30 кг", "Images\\picture.png"),
            new ProductSeed("LQ48MW", "Штукатурка гипсовая", "шт.", 462m, "Weber", "Weber", "Сухие строительные смеси и гидроизоляция", 6, 33, "Штукатурка гипсовая Knauf МП-75 машинная 30 кг", "Images\\picture.png"),
            new ProductSeed("O43COU", "Шпаклевка", "шт.", 750m, "ВОЛМА", "ВОЛМА", "Сухие строительные смеси и гидроизоляция", 1, 16, "Шпаклевка полимерная Weber.vetonit LR + для сухих помещений белая 20 кг", "Images\\picture.png"),
            new ProductSeed("M26EXW", "Клей для плитки, керамогранита и камня", "шт.", 340m, "Knauf", "Knauf", "Сухие строительные смеси и гидроизоляция", 8, 0, "Клей для плитки, керамогранита и камня Крепс Усиленный серый (класс С1) 25 кг", "Images\\picture.png"),
            new ProductSeed("K0YACK", "Смесь цементно-песчаная", "шт.", 160m, "MixMaster", "MixMaster", "Сухие строительные смеси и гидроизоляция", 8, 19, "Смесь цементно-песчаная (ЦПС) 300 по ТУ MixMaster Универсал 25 кг", "Images\\picture.png"),
            new ProductSeed("ASPXSG", "Ровнитель", "шт.", 711m, "Weber", "Weber", "Сухие строительные смеси и гидроизоляция", 10, 20, "Ровнитель (наливной пол) финишный Weber.vetonit 4100 самовыравнивающийся высокопрочный 20 кг", "Images\\picture.png"),
            new ProductSeed("ZKQ5FF", "Лезвие для ножа ", "шт.", 65m, "Hesler", "Hesler", "Ручной инструмент", 6, 6, "Лезвие для ножа Hesler 18 мм прямое (10 шт.)", "Images\\picture.png"),
            new ProductSeed("4WZEOT", "Лезвие для ножа ", "шт.", 110m, "Armero", "Armero", "Ручной инструмент", 6, 17, "Лезвие для ножа Armero 18 мм прямое (10 шт.)", "Images\\picture.png"),
            new ProductSeed("4JR1HN", "Шпатель", "шт.", 26m, "Hesler", "Hesler", "Ручной инструмент", 6, 7, "Шпатель малярный 100 мм с пластиковой ручкой", "Images\\picture.png"),
            new ProductSeed("Z3XFSP", "Нож строительный ", "шт.", 63m, "Hesler", "Hesler", "Ручной инструмент", 8, 5, "Нож строительный Hesler 18 мм с ломающимся лезвием пластиковый корпус", "Images\\picture.png"),
            new ProductSeed("I6MH89", "Валик", "шт.", 326m, "Wenzo Roma", "Wenzo Roma", "Ручной инструмент", 12, 3, "Валик Wenzo Roma полиакрил 250 мм ворс 18 мм для красок грунтов и антисептиков на водной основе с рукояткой", "Images\\picture.png"),
            new ProductSeed("83M5ME", "Кисть", "шт.", 122m, "Armero", "Armero", "Ручной инструмент", 9, 26, "Кисть плоская смешанная щетина 100х12 мм для красок и антисептиков на водной основе", "Images\\picture.png"),
            new ProductSeed("61PGH3", "Очки защитные", "шт.", 184m, "KILIMGRIN", "KILIMGRIN", "Защита лица, глаз, головы", 6, 25, "Очки защитные Delta Plus KILIMANDJARO (KILIMGRIN) открытые с прозрачными линзами", "Images\\picture.png"),
            new ProductSeed("GN6ICZ", "Каска защитная ", "шт.", 154m, "Исток", "Исток", "Защита лица, глаз, головы", 15, 8, "Каска защитная Исток (КАС001О) оранжевая", "Images\\picture.png"),
            new ProductSeed("Z3LO0U", "Очки защитные ", "шт.", 228m, "RUIZ", "RUIZ", "Защита лица, глаз, головы", 9, 11, "Очки защитные Delta Plus RUIZ (RUIZ1VI) закрытые с прозрачными линзами", "Images\\picture.png"),
            new ProductSeed("QHNOKR", "Маска защитная", "шт.", 251m, "Исток", "Исток", "Защита лица, глаз, головы", 2, 22, "Маска защитная Исток (ЩИТ001) ударопрочная и термостойкая", "Images\\picture.png"),
            new ProductSeed("EQ6RKO", "Подшлемник", "шт.", 36m, "Husqvarna", "Husqvarna", "Защита лица, глаз, головы", 17, 22, "Подшлемник для каски одноразовый", "Images\\picture.png"),
            new ProductSeed("81F1WG", "Каска защитная", "шт.", 1500m, "Delta", "Delta", "Защита лица, глаз, головы", 2, 13, "Каска защитная Delta Plus BASEBALL DIAMOND V UP (DIAM5UPBCFLBS) белая", "Images\\picture.png"),
            new ProductSeed("0YGHZ7", "Очки защитные ", "шт.", 700m, "Husqvarna", "Husqvarna", "Защита лица, глаз, головы", 9, 36, "Очки защитные Husqvarna Clear (5449638-01) открытые с прозрачными линзами", "Images\\picture.png"),
        };

        public static readonly UserSeed[] Users =
        {
            new UserSeed("Администратор", "Ворсин Петр Евгеньевич", "94d5ous@gmail.com", "uzWC67"),
            new UserSeed("Администратор", "Старикова Елена Павловна", "uth4iz@mail.com", "2L6KZG"),
            new UserSeed("Администратор", "Одинцов Серафим Артёмович", "yzls62@outlook.com", "JlFRCZ"),
            new UserSeed("Менеджер", "Степанов Михаил Артёмович", "1diph5e@tutanota.com", "8ntwUp"),
            new UserSeed("Менеджер", "Ворсин Петр Евгеньевич", "tjde7c@yahoo.com", "YOyhfR"),
            new UserSeed("Менеджер", "Старикова Елена Павловна", "wpmrc3do@tutanota.com", "RSbvHv"),
            new UserSeed("Авторизированный клиент", "Михайлюк Анна Вячеславовна", "5d4zbu@tutanota.com", "rwVDh9"),
            new UserSeed("Авторизированный клиент", "Ситдикова Елена Анатольевна", "ptec8ym@yahoo.com", "LdNyos"),
            new UserSeed("Авторизированный клиент", "Никифорова Весения Николаевна", "1qz4kw@mail.com", "gynQMT"),
            new UserSeed("Авторизированный клиент", "Сазонов Руслан Германович", "4np6se@mail.com", "AtnDjr"),
        };

        public static readonly string[] PickupPoints =
        {
            "420151, г. Лесной, ул. Вишневая, 32",
            "125061, г. Лесной, ул. Подгорная, 8",
            "630370, г. Лесной, ул. Шоссейная, 24",
            "400562, г. Лесной, ул. Зеленая, 32",
            "614510, г. Лесной, ул. Маяковского, 47",
            "410542, г. Лесной, ул. Светлая, 46",
            "620839, г. Лесной, ул. Цветочная, 8",
            "443890, г. Лесной, ул. Коммунистическая, 1",
            "603379, г. Лесной, ул. Спортивная, 46",
            "603721, г. Лесной, ул. Гоголя, 41",
            "410172, г. Лесной, ул. Северная, 13",
            "614611, г. Лесной, ул. Молодежная, 50",
            "454311, г.Лесной, ул. Новая, 19",
            "660007, г.Лесной, ул. Октябрьская, 19",
            "603036, г. Лесной, ул. Садовая, 4",
            "394060, г.Лесной, ул. Фрунзе, 43",
            "410661, г. Лесной, ул. Школьная, 50",
            "625590, г. Лесной, ул. Коммунистическая, 20",
            "625683, г. Лесной, ул. 8 Марта",
            "450983, г.Лесной, ул. Комсомольская, 26",
            "394782, г. Лесной, ул. Чехова, 3",
            "603002, г. Лесной, ул. Дзержинского, 28",
            "450558, г. Лесной, ул. Набережная, 30",
            "344288, г. Лесной, ул. Чехова, 1",
            "614164, г.Лесной,  ул. Степная, 30",
            "394242, г. Лесной, ул. Коммунистическая, 43",
            "660540, г. Лесной, ул. Солнечная, 25",
            "125837, г. Лесной, ул. Шоссейная, 40",
            "125703, г. Лесной, ул. Партизанская, 49",
            "625283, г. Лесной, ул. Победы, 46",
            "614753, г. Лесной, ул. Полевая, 35",
            "426030, г. Лесной, ул. Маяковского, 44",
            "450375, г. Лесной ул. Клубная, 44",
            "625560, г. Лесной, ул. Некрасова, 12",
            "630201, г. Лесной, ул. Комсомольская, 17",
            "190949, г. Лесной, ул. Мичурина, 26",
        };

        public static readonly OrderSeed[] Orders =
        {
            new OrderSeed(1, "2025-02-27", "2025-04-20", 1, "Михайлюк Анна Вячеславовна", 901, "Завершен", new[] { new OrderItemSeed("PMEZMH", 2), new OrderItemSeed("BPV4MM", 2) }),
            new OrderSeed(2, "2024-09-28", "2025-04-21", 11, "Ситдикова Елена Анатольевна", 902, "Завершен", new[] { new OrderItemSeed("JVL42J", 1), new OrderItemSeed("F895RB", 1) }),
            new OrderSeed(3, "2025-03-21", "2025-04-22", 2, "Никифорова Весения Николаевна", 903, "Завершен", new[] { new OrderItemSeed("3XBOTN", 10), new OrderItemSeed("3L7RCZ", 10) }),
            new OrderSeed(4, "2025-02-20", "2025-04-23", 11, "Сазонов Руслан Германович", 904, "Завершен", new[] { new OrderItemSeed("S72AM3", 5), new OrderItemSeed("2G3280", 4) }),
            new OrderSeed(5, "2025-03-17", "2025-04-24", 2, "Михайлюк Анна Вячеславовна", 905, "Завершен", new[] { new OrderItemSeed("MIO8YV", 2), new OrderItemSeed("UER2QD", 2) }),
            new OrderSeed(6, "2025-03-01", "2025-04-25", 15, "Ситдикова Елена Анатольевна", 906, "Завершен", new[] { new OrderItemSeed("ZR70B4", 1), new OrderItemSeed("LPDDM4", 1) }),
            new OrderSeed(7, "2025-02-28", "2025-04-26", 3, "Никифорова Весения Николаевна", 907, "Завершен", new[] { new OrderItemSeed("LQ48MW", 10), new OrderItemSeed("O43COU", 10) }),
            new OrderSeed(8, "2025-03-31", "2025-04-27", 19, "Сазонов Руслан Германович", 908, "Новый", new[] { new OrderItemSeed("M26EXW", 5), new OrderItemSeed("K0YACK", 4) }),
            new OrderSeed(9, "2025-04-02", "2025-04-28", 5, "Никифорова Весения Николаевна", 909, "Новый", new[] { new OrderItemSeed("ASPXSG", 5), new OrderItemSeed("ZKQ5FF", 1) }),
            new OrderSeed(10, "2025-04-03", "2025-04-29", 19, "Сазонов Руслан Германович", 910, "Новый", new[] { new OrderItemSeed("4WZEOT", 5), new OrderItemSeed("4JR1HN", 5) }),
        };
    }
}
