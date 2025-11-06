using Microsoft.Extensions.DependencyInjection;
using QuanLyCafe.DataBase.Repository;
using QuanLyCafe.Service;
using QuanLyCafe.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyCafe
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            // Đăng ký DAL
            services.AddScoped<IAccountRepository, AccountRepository>();
            // Đăng ký BLL
            services.AddScoped<IAccountService, AccountService>();
            // Đăng ký Form
            services.AddScoped<frmLogin>();
            services.AddScoped<frmMain>();
            services.AddScoped<frmAdmin>();

            var provider = services.BuildServiceProvider();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(provider.GetRequiredService<frmLogin>());
        }
    }
}
