using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using IctBaden.Framework.Logging;
using Microsoft.Extensions.Logging;
using Xunit;

namespace IctBaden.Framework.Test.Logging;

public sealed class ConsoleLoggerTests : IDisposable
{
    private readonly ITestOutputHelper _testOutputHelper;
    private readonly TextWriter _originalConsoleOut;
    private readonly StringWriter _consoleWriter;
    private readonly ILogger _logger;

    public ConsoleLoggerTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
        _originalConsoleOut = Console.Out;
        _consoleWriter = new StringWriter();
        Console.SetOut(_consoleWriter);
        
        Logger.TimestampFormat = "hh:mm:ss ";
        var config = Logger.GetLogConfiguration(LogLevel.Warning);
#pragma warning disable IDISP004
        _logger = Logger.CreateConsoleAndTronFactory(config).CreateLogger("ConsoleLogger");
#pragma warning restore IDISP004
    }
    public void Dispose()
    {
        Console.SetOut(_originalConsoleOut);
        _consoleWriter.Dispose();
    }
    
    [Fact]
    public void ConsoleLogShouldHaveTimestamp()
    {
        _logger.LogError("LogWithTimestamp");
        var logText = _consoleWriter.ToString();
        _testOutputHelper.WriteLine(">>>> Log output: " + logText);
        Assert.True(new Regex("[0-9]+:[0-9]+:[0-9]+").Match(logText).Success);
    }

    [Fact]
    public async Task ConsoleLogShouldOnlyShowWarningsAndErrors()
    {
        var logTextSoFar = _consoleWriter.ToString();
        if (string.IsNullOrEmpty(logTextSoFar)) logTextSoFar = " ";

        _logger.LogTrace("LogTrace");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        var logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        logTextSoFar = _consoleWriter.ToString();
        if (string.IsNullOrEmpty(logTextSoFar)) logTextSoFar = " ";
        _testOutputHelper.WriteLine(">>>> Log output 1: " + logText);
        Assert.DoesNotContain("LogTrace", logText);
        
        _logger.LogDebug("LogDebug");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        logTextSoFar = _consoleWriter.ToString();
        if (string.IsNullOrEmpty(logTextSoFar)) logTextSoFar = " ";
        _testOutputHelper.WriteLine(">>>> Log output 2: " + logText);
        Assert.DoesNotContain("LogDebug", logText);

        _logger.LogInformation("LogInformation");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        logTextSoFar = logText;
        if (string.IsNullOrEmpty(logTextSoFar)) logTextSoFar = " ";
        _testOutputHelper.WriteLine(">>>> Log output 3: " + logText);
        Assert.DoesNotContain("LogInformation", logText);
        
        _logger.LogWarning("LogWarning");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        logTextSoFar = logText;
        _testOutputHelper.WriteLine(">>>> Log output 4: " + logText);
        Assert.Contains("ConsoleLogger", logText);
        Assert.Contains("LogWarning", logText);

        _logger.LogError("LogError");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        logTextSoFar = logText;
        _testOutputHelper.WriteLine(">>>> Log output 5: " + logText);
        Assert.Contains("ConsoleLogger", logText);
        Assert.Contains("LogError", logText);

        _logger.LogCritical("LogCritical");
        await Task.Delay(200, TestContext.Current.CancellationToken);
        logText = _consoleWriter.ToString().Replace(logTextSoFar, "");
        _testOutputHelper.WriteLine(">>>> Log output 6: " + logText);
        Assert.Contains("ConsoleLogger", logText);
        Assert.Contains("LogCritical", logText);
    }

}