module;

#include <string>
#include <source_location>
#include <chrono>
#include <iostream>

export module Glimpse:Logger;

export namespace gmp
{
    enum class LogSeverity
    {
        Trace,
        Debug,
        Info,
        Warning,
        Error
    };
    
    class Logger final
    {
    public:
        template <typename... Args>
        void Log(LogSeverity severity, const std::string& message, std::source_location location = std::source_location::current())
        {
            auto now = std::chrono::time_point_cast<std::chrono::milliseconds>(std::chrono::system_clock::now());
            
            std::string severityStr;
            switch (severity)
            {
                case LogSeverity::Trace:
                    severityStr = "[Trace]";
                    break;
                case LogSeverity::Debug:
                    severityStr = "[Debug]";
                    break;
                case LogSeverity::Info:
                    severityStr = "[Info] ";
                    break;
                case LogSeverity::Warning:
                    severityStr = "[Warn] ";
                    break;
                case LogSeverity::Error:
                    severityStr = "[Error]";
                    break;
            }
            
            std::string msg = std::format("{:%F %T} {} ({}:{}) {}", now, severityStr, location.file_name(), location.line(), message);
            
#ifndef NDEBUG
            std::cout << msg << std::endl;
#endif
        }
        
        void Log(const std::string& message, std::source_location location = std::source_location::current())
        {
            Log(LogSeverity::Trace, message, location);
        }
    };
}