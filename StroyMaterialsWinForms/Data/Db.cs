using System;
using System.Data.OleDb;
using System.IO;

namespace StroyMaterialsWinForms.Data
{
    public static class Db
    {
        private static string providerName = "Microsoft.ACE.OLEDB.16.0";

        public static string AppDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        public static string ImagesDirectory
        {
            get { return Path.Combine(AppDirectory, "Images"); }
        }

        public static string DatabasePath
        {
            get { return FindDatabasePath(); }
        }

        public static string ProviderName
        {
            get { return providerName; }
            set { providerName = value; }
        }

        public static string ConnectionString
        {
            get
            {
                return "Provider=" + ProviderName + ";Data Source=" + DatabasePath + ";Persist Security Info=False;";
            }
        }

        public static OleDbConnection CreateConnection()
        {
            return new OleDbConnection(ConnectionString);
        }

        private static string FindDatabasePath()
        {
            string current = AppDirectory;

            while (!string.IsNullOrEmpty(current))
            {
                string csproj = Path.Combine(current, "StroyMaterialsWinForms.csproj");
                if (File.Exists(csproj))
                {
                    string databaseDirectory = Path.Combine(current, "Database");
                    Directory.CreateDirectory(databaseDirectory);
                    return Path.Combine(databaseDirectory, "StroyMaterials.accdb");
                }

                DirectoryInfo parent = Directory.GetParent(current);
                if (parent == null)
                {
                    break;
                }

                current = parent.FullName;
            }

            string fallbackDirectory = Path.Combine(AppDirectory, "Database");
            Directory.CreateDirectory(fallbackDirectory);
            return Path.Combine(fallbackDirectory, "StroyMaterials.accdb");
        }
    }
}
