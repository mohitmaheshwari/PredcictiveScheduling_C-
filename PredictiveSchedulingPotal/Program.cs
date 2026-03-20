using PredictiveSchedulingPortal;
using PredictiveSchedulingPortal.Classes;
using Serilog;
using System.Configuration;
using System.Reflection;
namespace PredictiveSchedulingPortal
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ConfigurationFile.LoadConfig();
            string logPath = Path.Combine( string.IsNullOrEmpty(ConfigurationFile.LogPath)? Directory.GetCurrentDirectory(): ConfigurationFile.LogPath, "logs", DateTime.Now.Date.ToString("MMMM dd,yyyy, dddd"));
            if (!Directory.Exists(logPath))
            {
                Directory.CreateDirectory(logPath);
            }
            Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.Console()
            .WriteTo.File(Path.Combine(logPath, "logs.txt")
                ,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: 31,
                fileSizeLimitBytes: 10485760, // Optional: set a maximum file size
                rollOnFileSizeLimit: true // Optional: roll the file on size limit
            )
            .CreateLogger();
            Log.Information("--------------- Starting Process --------------------");
            Log.Information($"******* Process Start Date :- {DateTime.Now.Date.ToString("MM-dd-yyyy")} *** Process Start Time :- {DateTime.Now.ToString("hh:mm:ss")}  ******");


            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}