using p3ppc.naturalLevel99.Configuration;
using Reloaded.Memory.SigScan.ReloadedII.Interfaces;
using Reloaded.Mod.Interfaces;
using System.Diagnostics;
using System.Drawing;

namespace p3ppc.naturalLevel99;

internal static unsafe class Utils
{
    private const string Prefix = "[Natural Level 99]";
    private static ILogger _logger = null!;
    private static Config _config = null!;
    private static IStartupScanner _startupScanner = null!;

    internal static nint BaseAddress { get; private set; }

    internal static bool Initialise(ILogger logger, Config config, IModLoader modLoader)
    {
        _logger = logger;
        _config = config;

        using Process process = Process.GetCurrentProcess();
        BaseAddress = process.MainModule?.BaseAddress ?? 0;
        if (BaseAddress == 0)
        {
            LogError("The P3P game module is not ready.");
            return false;
        }

        var controller = modLoader.GetController<IStartupScanner>();
        if (controller == null || !controller.TryGetTarget(out var scanner) || scanner == null)
        {
            LogError("Reloaded.Memory.SigScan.ReloadedII is unavailable.");
            return false;
        }

        _startupScanner = scanner;
        return true;
    }

    internal static void UpdateConfiguration(Config config) => _config = config;

    internal static void Log(string message) => _logger.WriteLine($"{Prefix} {message}");

    internal static void LogDebug(string message)
    {
        if (_config.DebugEnabled)
        {
            Log(message);
        }
    }

    internal static void LogError(string message) => _logger.WriteLine($"{Prefix} ERROR: {message}", Color.Red);

    internal static void LogError(string message, Exception exception) => _logger.WriteLine($"{Prefix} ERROR: {message}: {exception.Message}", Color.Red);

    internal static void SigScan(string pattern, string name, Action<nint> action)
    {
        _startupScanner.AddMainModuleScan(pattern, result =>
        {
            if (!result.Found)
            {
                LogError($"Unable to find {name}.");
                return;
            }

            nint address = BaseAddress + result.Offset;
            LogDebug($"Resolved {name}.");

            try
            {
                action(address);
            }
            catch (Exception exception)
            {
                LogError($"Failed to initialise {name}.", exception);
            }
        });
    }

    internal static nuint GetGlobalAddress(nuint ptrAddress) => (nuint)(*(int*)ptrAddress) + ptrAddress + 4;

    internal static nint ResolveCallTarget(nint callInstruction)
    {
        if (*(byte*)callInstruction != 0xE8)
        {
            return 0;
        }

        return callInstruction + 5 + *(int*)(callInstruction + 1);
    }
}
