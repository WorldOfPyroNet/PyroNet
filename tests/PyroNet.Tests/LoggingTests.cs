using Xunit;

namespace PyroNet.Tests;

public class LoggingTests
{
    [Fact]
    public void LogCallback_RespectsMinimumLevel()
    {
        var captured = new List<PyroNetLogMessage>();
        try
        {
            PyroNetClient.SetLogCallback(msg => captured.Add(msg), PyroNetLogLevel.Warning);

            PyroNetClient.Log(PyroNetLogLevel.Debug, "Test", "ignored debug");
            PyroNetClient.Log(PyroNetLogLevel.Info, "Test", "ignored info");
            PyroNetClient.Log(PyroNetLogLevel.Warning, "Test", "warn msg");
            PyroNetClient.Log(PyroNetLogLevel.Error, "Test", "err msg");

            Assert.Equal(2, captured.Count);
            Assert.Equal(PyroNetLogLevel.Warning, captured[0].Level);
            Assert.Equal("warn msg", captured[0].Message);
            Assert.Equal(PyroNetLogLevel.Error, captured[1].Level);
        }
        finally
        {
            PyroNetClient.SetLogCallback(null);
        }
    }
}
