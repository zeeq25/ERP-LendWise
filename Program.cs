using System;
using System.Windows.Forms;

namespace LendWise_ERP
{
    internal static class Program
    {
        // Local:
        public static string ConnectionString = @"Data Source=DESKTOP-ZEED\SQLEXPRESS;Initial Catalog=LendwiseDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";

        // MonsterASP:
        //public static string ConnectionString = @"Server=db50852.public.databaseasp.net;Database=db50852;User Id=db50852;Password=r_2F7T@h!jX5;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;";

        /// local db server | Data Source=DESKTOP-ZEED\SQLEXPRESS;Initial Catalog=LendwiseDB;Integrated Security=True;Encrypt=True;Trust Server Certificate=True
        /// Remote monsterasp db server | Server=db50852.public.databaseasp.net; Database=db50852; User Id=db50852; Password=r_2F7T@h!jX5; Encrypt=True; TrustServerCertificate=True; MultipleActiveResultSets=True;


        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// 
        public static int LoggedInUserID { get; set; }
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}