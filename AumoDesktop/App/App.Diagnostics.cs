using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using AumoDesktop.Extensions;
using AumoDesktop.Services;
using AumoDesktop.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Serilog;

namespace AumoDesktop;

public partial class App
{
    private void RegisterGlobalExceptionHandlers()
    {
        this.UnhandledException += (_, e) =>
        {
            var report = FormatExceptionDiagnostics(e.Exception, e.Message);
            AppLogger.Fatal("WinUI.UnhandledException", report, e.Exception);
            AppLogger.FlushAndClose();
        };

        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            var ex = e.ExceptionObject as Exception;
            var report = ex is not null
                ? FormatExceptionDiagnostics(ex, $"IsTerminating={e.IsTerminating}")
                : $"IsTerminating={e.IsTerminating}: {e.ExceptionObject}";

            AppLogger.Fatal("AppDomain.UnhandledException", report, ex);
            if (e.IsTerminating)
            {
                AppLogger.FlushAndClose();
            }
        };

        TaskScheduler.UnobservedTaskException += (_, e) =>
        {
            var report = FormatExceptionDiagnostics(e.Exception, "Unobserved task exception");
            AppLogger.Error("TaskScheduler.Unobserved", report, e.Exception);
            e.SetObserved();
        };
    }

    private static string FormatExceptionDiagnostics(Exception? rootException, string? fallbackMessage)
    {
        var sb = new StringBuilder();
        sb.AppendLine(string.IsNullOrWhiteSpace(fallbackMessage) ? "Unhandled Exception" : fallbackMessage);
        sb.AppendLine(CultureInfo.InvariantCulture, $"  BaseDirectory  : {AppContext.BaseDirectory}");
        sb.AppendLine(CultureInfo.InvariantCulture, $"  HasResourcesPri: {File.Exists(Path.Combine(AppContext.BaseDirectory, "resources.pri"))}");

        var current = rootException;
        for (int depth = 0; current is not null; depth++, current = current.InnerException)
        {
            string prefix = depth == 0 ? "RootException" : $"InnerException[{depth}]";
            sb.AppendLine(CultureInfo.InvariantCulture, $"  {prefix}: {current.GetType().FullName} (HResult: 0x{current.HResult:X8})");
            sb.AppendLine(CultureInfo.InvariantCulture, $"    Message: {current.Message}");
            AppendStackTrace(sb, current.StackTrace);
        }

        return sb.ToString().TrimEnd();
    }

    private static void AppendStackTrace(StringBuilder sb, string? stackTrace)
    {
        if (string.IsNullOrWhiteSpace(stackTrace))
        {
            return;
        }

        sb.AppendLine("    StackTrace:");
        foreach (var line in stackTrace.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries))
        {
            sb.AppendLine(CultureInfo.InvariantCulture, $"      {line.Trim()}");
        }
    }
}