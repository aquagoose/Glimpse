using System.IO.Pipes;
using System.Net.Sockets;
using Glimpse.API;
using Glimpse.Forms;
using piko.SDL3;

namespace Glimpse;

public static class Program
{
    [STAThread]
    public static unsafe void Main(string[] args)
    {
#if !DEBUG
        Console.WriteLine("Checking for an already existing instance.");
        NamedPipeClientStream pipeClient = new NamedPipeClientStream(".", Glimpse.PipeServerName, PipeDirection.Out);
        try
        {
            pipeClient.Connect(100);
            Console.WriteLine("Found!");
            BinaryWriter writer = new BinaryWriter(pipeClient);
            
            if (args.Length > 0)
            {
                string cwd = Environment.CurrentDirectory;
                
                foreach (string path in args)
                {
                    writer.Write((byte) CommunicationFlags.PlayFile);
                    
                    // Ensure the absolute path is always written otherwise the existing Glimpse instance won't know
                    // what to do with it.
                    if (Path.IsPathRooted(path))
                        writer.Write(path);
                    else
                        writer.Write(Path.Combine(cwd, path));
                }
            }
            else
                writer.Write((byte) CommunicationFlags.Focus);

            return;
        }
        catch (TimeoutException) { }
        catch (SocketException) { }

        pipeClient.Dispose();
        
#endif
        Logger logger = new Logger();
#if !DEBUG
        
        AppDomain.CurrentDomain.UnhandledException += (sender, eventArgs) =>
        {
            string msg = eventArgs.ExceptionObject?.ToString() ??
                         "An error occurred, but there was no message attached.";
            
            logger.Log(LogSeverity.Error, $"An unhandled exception occurred: {msg}");
            
            string logLocation = logger.CurrentLogFilePath!;
            string message = $"Oops! Glimpse crashed.\nLog file at: {logLocation}\nSet GLIMPSE_TRACE=1 to enable verbose debugging.\n\nPlease send log file + the following error to the developers:\n{msg}";
            
            SDL.ShowSimpleMessageBox(SDL.MessageBoxFlags.Error, "Glimpse", message, new SDL.Window());
        };

        try
#endif
        {
            Glimpse glimpse = new Glimpse();
            glimpse.Run(logger, new GlimpsePlayer(), args);
            glimpse.Dispose();
        }
#if !DEBUG
        catch (Exception e)
        {
            logger.Log(LogSeverity.Error, e.ToString());
            
            string logLocation = logger.CurrentLogFilePath!;
            string message = $"Oops! Glimpse crashed.\nLog file at: {logLocation}\nSet GLIMPSE_TRACE=1 to enable verbose debugging.\n\nPlease send log file + the following error to the developers:\n{e}";

            SDL.ShowSimpleMessageBox(SDL.MessageBoxFlags.Error, "Glimpse", message, new SDL.Window());
        }
#endif
    }

    [Flags]
    public enum CommunicationFlags : byte
    {
        None = 0,
        
        PlayFile = 1 << 0,
        
        Focus = 1 << 1,
    }
}