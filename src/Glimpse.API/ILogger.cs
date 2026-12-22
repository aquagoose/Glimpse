using System.Runtime.CompilerServices;

namespace Glimpse.API;

public interface ILogger
{
    /// <summary>
    /// Defines the maximum number of log files can be contained in the <see cref="Directory"/> before old ones get
    /// automatically deleted.
    /// </summary>
    public const int MaxLogFiles = 5;
    
    /// <summary>
    /// Gets the directory containing the log files.
    /// </summary>
    public static string Directory => Path.Combine(IConfigManager.BaseDir, "Logs");
    
    /// <summary>
    /// Gets the current log file path.
    /// </summary>
    /// <remarks>This value will <b>NEVER</b> be null unless Glimpse is running in debug mode.</remarks>
    public string? CurrentLogFilePath { get; }
    
    public void Log(LogSeverity severity, string message, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string file = "");

    public void Log(string message, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string file = "")
        => Log(LogSeverity.Verbose, message, lineNumber, file);
}