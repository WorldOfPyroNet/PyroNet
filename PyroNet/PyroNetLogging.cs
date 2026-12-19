namespace PyroNet;

/// <summary>
/// Severity levels emitted by PyroNet's internal logger.
/// </summary>
public enum PyroNetLogLevel
{
    Debug = 1,
    Info = 2,
    Warning = 3,
    Error = 4,
}

/// <summary>
/// Structured log entry passed to <see cref="PyroNetClient.SetLogCallback"/>.
/// </summary>
public sealed record PyroNetLogMessage(
    PyroNetLogLevel Level,
    string Category,
    string Message,
    DateTimeOffset Timestamp);

public sealed partial class PyroNetClient
{
    private static Action<PyroNetLogMessage>? _logCallback;
    private static PyroNetLogLevel _minLogLevel = PyroNetLogLevel.Info;

    // Register a custom log sink; pass null to disable logging.
    public static void SetLogCallback(Action<PyroNetLogMessage>? callback, PyroNetLogLevel minLevel = PyroNetLogLevel.Info)
    {
        _logCallback = callback;
        _minLogLevel = minLevel;
    }

    // Convenience helper for quick console debugging.
    public static void EnableConsoleLogging(PyroNetLogLevel minLevel = PyroNetLogLevel.Info)
    {
        SetLogCallback(log =>
        {
            Console.WriteLine($"[{log.Timestamp:HH:mm:ss}] [PyroNet] [{log.Level}] [{log.Category}] {log.Message}");
        }, minLevel);
    }

    internal static void Log(PyroNetLogLevel level, string category, string message)
    {
        var cb = _logCallback;
        if (cb is null || level < _minLogLevel)
            return;

        cb(new PyroNetLogMessage(level, category, message, DateTimeOffset.Now));
    }
}
