using System.Runtime.CompilerServices;
using Glimpse.API;

namespace Glimpse;

public class Logger : ILogger
{
    private StreamWriter _writer;
    private bool _writeTraceLogs;

    public string? CurrentLogFilePath { get; }
    
#if !DEBUG
    public Logger()
    {
        // delete the old pre 1.3 LastSession.log file if it exists, as it's not needed and may cause confusion.
        string lastSessionLocation = Path.Combine(IConfigManager.BaseDir, "LastSession.log");
        if (File.Exists(lastSessionLocation))
            File.Delete(lastSessionLocation);
        
        Directory.CreateDirectory(ILogger.Directory);
        
        DirectoryInfo dir = new DirectoryInfo(ILogger.Directory);
        uint numFiles = 0;
        // only keep the newest MaxLogFiles + Current, and delete the old ones
        
        foreach (FileInfo file in dir.EnumerateFiles("*.log").OrderByDescending(file => file.CreationTimeUtc))
        {
            if (numFiles++ >= ILogger.MaxLogFiles)
                file.Delete();
        }
        
        // todo API 0.2.0: maybe move the logger to Glimpse.API so we can make it static? or at least have an ILogger.Instance?
        DateTime now = DateTime.Now;
        string fileLocation = Path.Combine(ILogger.Directory, $"Glimpse-{now:yyyy-MM-dd-HH-mm-ss}.log");
        CurrentLogFilePath = fileLocation;
        
        Console.WriteLine($"Initializing log file {fileLocation}");
        _writer = new StreamWriter(fileLocation)
        {
            AutoFlush = true
        };

        if (Environment.GetEnvironmentVariable("GLIMPSE_TRACE") == "1")
            _writeTraceLogs = true;
    }
#endif
    
    //[Conditional("DEBUG")]
    public void Log(LogSeverity severity, string message, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string file = "")
    {
#if !DEBUG
        if (severity == LogSeverity.Verbose && !_writeTraceLogs)
            return;
#endif
        
        string logSeverity = severity switch
        {
            LogSeverity.Verbose => "[Trace] ",
            LogSeverity.Debug =>   "[Debug] ",
            LogSeverity.Info =>    "[Info]  ",
            LogSeverity.Warning => "[Warn]  ",
            LogSeverity.Error =>   "[ERROR] ",
            _ => throw new ArgumentOutOfRangeException(nameof(severity), severity, null)
        };
        
        string localFile = Path.GetFileName(file);

        string logText = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {logSeverity} ({localFile}:{lineNumber}) {message}";
#if !DEBUG
        _writer.WriteLine(logText);
#else
        Console.WriteLine(logText);
#endif
    }

    public void Log(string message, [CallerLineNumber] int lineNumber = 0, [CallerFilePath] string file = "")
        => Log(LogSeverity.Verbose, message, lineNumber, file);
}