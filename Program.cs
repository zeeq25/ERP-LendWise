using System;
using System.Windows.Forms;

namespace LendWise_ERP
{
    internal static class Program
    {
        public static string ConnectionString =
            @"Server=DESKTOP-ZEED\SQLEXPRESS;Database=LendwiseDB;Integrated Security=True;TrustServerCertificate=True;";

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