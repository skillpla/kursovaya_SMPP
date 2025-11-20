using kursovaya_SMPP.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System.Configuration;
using System.Data;
using System.Security.Cryptography.X509Certificates;
using System.Windows;

namespace kursovaya_SMPP
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static Models.KursovayaSmppContext db;
        public static Admin CurrentAdmin { get; set; }
        public static User CurrentUser { get; set; }

        public App()
        {
            // Создаем объект DbContextOptions
            var optionsBuilder = new DbContextOptionsBuilder<KursovayaSmppContext>();
            optionsBuilder.UseSqlServer("Data Source=DESKTOP-8VFOGQA\\SQLEXPRESS;Initial Catalog=kursovaya_SMPP;Integrated Security=True;Trust Server Certificate=True");

            // Инициализируем контекст с переданным options
            db = new KursovayaSmppContext(optionsBuilder.Options);
        }
    }

}
