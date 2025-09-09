using System;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore;
using SalesManagerApp.Data;
using SalesManagerApp.Services;

namespace SalesManagerApp
{
    public partial class App : Application
    {
    private static AppDbContext? _dbContext;

    protected override void OnStartup(StartupEventArgs e)
        {
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;

            base.OnStartup(e);

            try
            {
                // Trace merged dictionary sources
                if (this.Resources?.MergedDictionaries != null)
                {
                    foreach (var rd in this.Resources.MergedDictionaries)
                    {
                        try
                        {
                            System.Diagnostics.Debug.WriteLine($"MergedDictionary: {rd.Source}");
                        }
                        catch { }
                    }
                }

                // Use an explicit db file path inside the app folder so we know where the DB will be created
                var dbFile = System.IO.Path.Combine(System.AppContext.BaseDirectory, "salesmanager.db");
                LogMessageToFile($"DB file path: {dbFile}");

                var options = new DbContextOptionsBuilder<AppDbContext>()
                    .UseSqlite($"Data Source={dbFile}")
                    .Options;

                // create a long-lived DbContext for the application lifetime
                _dbContext = new AppDbContext(options);

                try
                {
                    _dbContext.Database.Migrate();
                    LogMessageToFile("Database.Migrate() completed");
                }
                catch (System.Exception ex)
                {
                    LogMessageToFile($"Database.Migrate() threw: {ex.GetType().Name}: {ex.Message}");
                }

                // List sqlite_master tables if possible
                var tableNames = new System.Collections.Generic.List<string>();
                try
                {
                    var conn = _dbContext.Database.GetDbConnection();
                    if (conn.State != System.Data.ConnectionState.Open) conn.Open();
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table';";
                    using var rdr = cmd.ExecuteReader();
                    while (rdr.Read()) tableNames.Add(rdr.GetString(0));
                    LogMessageToFile($"Existing tables after migrate: {string.Join(',', tableNames)}");
                }
                catch (System.Exception ex2)
                {
                    LogMessageToFile($"Failed to list tables after migrate: {ex2.GetType().Name}: {ex2.Message}");
                }

                // If Users table missing after migrate, attempt EnsureCreated as a fallback
                if (!tableNames.Contains("Users"))
                {
                    try
                    {
                        LogMessageToFile("Users table missing after migrate; attempting EnsureCreated()");
                        var ensured = _dbContext.Database.EnsureCreated();
                        LogMessageToFile($"EnsureCreated returned: {ensured}");
                        // re-list tables
                        tableNames.Clear();
                        var conn2 = _dbContext.Database.GetDbConnection();
                        if (conn2.State != System.Data.ConnectionState.Open) conn2.Open();
                        using var cmd2 = conn2.CreateCommand();
                        cmd2.CommandText = "SELECT name FROM sqlite_master WHERE type='table';";
                        using var rdr2 = cmd2.ExecuteReader();
                        while (rdr2.Read()) tableNames.Add(rdr2.GetString(0));
                        LogMessageToFile($"Existing tables after EnsureCreated: {string.Join(',', tableNames)}");
                    }
                    catch (System.Exception ex3)
                    {
                        LogMessageToFile($"EnsureCreated fallback threw: {ex3.GetType().Name}: {ex3.Message}");
                    }
                }

                // Run seeder now that schema should exist (or not) - seeder will check tables before inserting
                try
                {
                    DbSeeder.SeedAsync(_dbContext).GetAwaiter().GetResult();
                }
                catch (System.Exception sex)
                {
                    LogMessageToFile($"DbSeeder threw: {sex.GetType().Name}: {sex.Message}");
                }

                // ServiceLocator.Register(_dbContext);
                // ServiceLocator.Register(new AuthService(_dbContext));
                // ServiceLocator.Register(new ProductService(_dbContext));
                // ServiceLocator.Register(new SettingsService("settings.json"));
                // ServiceLocator.Register(new AuditService(_dbContext));
                // ServiceLocator.Register(new ImportExportService(_dbContext));
                // ServiceLocator.Register(new LlmService(ServiceLocator.Resolve<SettingsService>()));
                // // Register a single ToastService for the app
                // ServiceLocator.Register(new Services.ToastService());

                // Theme resources are now loaded directly in XAML
                LogMessageToFile("Theme resources are loaded via XAML in App.xaml");
            }
            catch (System.Exception ex)
            {
                LogExceptionToFile(ex);
                throw;
            }
            //                 System.Diagnostics.Debug.WriteLine($"MergedDictionary: {rd.Source}");
            //             }
            //             catch { }
            //         }
            //     }

            //     // Use an explicit db file path inside the app folder so we know where the DB will be created
            //     var dbFile = System.IO.Path.Combine(System.AppContext.BaseDirectory, "salesmanager.db");
            //     LogMessageToFile($"DB file path: {dbFile}");

            //     var options = new DbContextOptionsBuilder<AppDbContext>()
            //         .UseSqlite($"Data Source={dbFile}")
            //         .Options;

            //     // create a long-lived DbContext for the application lifetime
            //     _dbContext = new AppDbContext(options);

            //     try
            //     {
            //         _dbContext.Database.Migrate();
            //         LogMessageToFile("Database.Migrate() completed");
            //     }
            //     catch (System.Exception ex)
            //     {
            //         LogMessageToFile($"Database.Migrate() threw: {ex.GetType().Name}: {ex.Message}");
            //     }

            //     // List sqlite_master tables if possible
            //     var tableNames = new System.Collections.Generic.List<string>();
            //     try
            //     {
            //         var conn = _dbContext.Database.GetDbConnection();
            //         if (conn.State != System.Data.ConnectionState.Open) conn.Open();
            //         using var cmd = conn.CreateCommand();
            //         cmd.CommandText = "SELECT name FROM sqlite_master WHERE type='table';";
            //         using var rdr = cmd.ExecuteReader();
            //         while (rdr.Read()) tableNames.Add(rdr.GetString(0));
            //         LogMessageToFile($"Existing tables after migrate: {string.Join(',', tableNames)}");
            //     }
            //     catch (System.Exception ex2)
            //     {
            //         LogMessageToFile($"Failed to list tables after migrate: {ex2.GetType().Name}: {ex2.Message}");
            //     }

            //     // If Users table missing after migrate, attempt EnsureCreated as a fallback
            //     if (!tableNames.Contains("Users"))
            //     {
            //         try
            //         {
            //             LogMessageToFile("Users table missing after migrate; attempting EnsureCreated()");
            //             var ensured = _dbContext.Database.EnsureCreated();
            //             LogMessageToFile($"EnsureCreated returned: {ensured}");
            //             // re-list tables
            //             tableNames.Clear();
            //             var conn2 = _dbContext.Database.GetDbConnection();
            //             if (conn2.State != System.Data.ConnectionState.Open) conn2.Open();
            //             using var cmd2 = conn2.CreateCommand();
            //             cmd2.CommandText = "SELECT name FROM sqlite_master WHERE type='table';";
            //             using var rdr2 = cmd2.ExecuteReader();
            //             while (rdr2.Read()) tableNames.Add(rdr2.GetString(0));
            //             LogMessageToFile($"Existing tables after EnsureCreated: {string.Join(',', tableNames)}");
            //         }
            //         catch (System.Exception ex3)
            //         {
            //             LogMessageToFile($"EnsureCreated fallback threw: {ex3.GetType().Name}: {ex3.Message}");
            //         }
            //     }

            //     // Run seeder now that schema should exist (or not) - seeder will check tables before inserting
            //     try
            //     {
            //         DbSeeder.SeedAsync(_dbContext).GetAwaiter().GetResult();
            //     }
            //     catch (System.Exception sex)
            //     {
            //         LogMessageToFile($"DbSeeder threw: {sex.GetType().Name}: {sex.Message}");
            //     }

            //     // ServiceLocator.Register(_dbContext);
            //     // ServiceLocator.Register(new AuthService(_dbContext));
            //     // ServiceLocator.Register(new ProductService(_dbContext));
            //     // ServiceLocator.Register(new SettingsService("settings.json"));
            //     // ServiceLocator.Register(new AuditService(_dbContext));
            //     // ServiceLocator.Register(new ImportExportService(_dbContext));
            //     // ServiceLocator.Register(new LlmService(ServiceLocator.Resolve<SettingsService>()));
            //     // // Register a single ToastService for the app
            //     // ServiceLocator.Register(new Services.ToastService());

            //     // Theme resources are now loaded directly in XAML
            //     LogMessageToFile("Theme resources are loaded via XAML in App.xaml");
            // }
            // catch (System.Exception ex)
            // {
            //     LogExceptionToFile(ex);
            //     throw;
            // }
        }

        private void App_DispatcherUnhandledException(object? sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            LogExceptionToFile(e.Exception);
            // allow default handling
        }

        private void CurrentDomain_UnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is System.Exception ex)
            {
                LogExceptionToFile(ex);
            }
        }

        private static void LogExceptionToFile(System.Exception ex)
        {
            try
            {
                var logDirectory = System.IO.Path.Combine(System.AppContext.BaseDirectory, "Logs");
                System.IO.Directory.CreateDirectory(logDirectory);
                var path = System.IO.Path.Combine(logDirectory, "startup-exception.log");
                var text = $"{System.DateTime.UtcNow:O} - {ex.GetType()}: {ex.Message}\n{ex}\n";
                System.IO.File.AppendAllText(path, text);
            }
            catch { }
        }

        private static void LogMessageToFile(string msg)
        {
            try
            {
                var logDirectory = System.IO.Path.Combine(System.AppContext.BaseDirectory, "Logs");
                System.IO.Directory.CreateDirectory(logDirectory);
                var path = System.IO.Path.Combine(logDirectory, "startup-exception.log");
                var text = $"{System.DateTime.UtcNow:O} - {msg}\n";
                System.IO.File.AppendAllText(path, text);
            }
            catch { }
        }
    }
}
