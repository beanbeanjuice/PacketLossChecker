namespace PacketLossChecker;

public sealed class AppOptions
{
    public int Interval { get; init; }
    public string[] Addresses { get; init; } = Array.Empty<string>();

    public static AppOptions Parse(string[] args)
    {
        string? intervalText = null;
        string? addressesText = null;

        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];

            if (a is "-h" or "--help")
            {
                PrintHelp(Console.Out);
                Environment.Exit(0);
            }
            else if (a is "-i" or "--interval")
            {
                intervalText = RequireValue(args, ref i, a);
            }
            else if (a is "-a" or "--addresses")
            {
                addressesText = RequireValue(args, ref i, a);
            }
            else if (a.StartsWith("--interval=", StringComparison.Ordinal))
            {
                intervalText = a.Substring("--interval=".Length);
            }
            else if (a.StartsWith("--addresses=", StringComparison.Ordinal))
            {
                addressesText = a.Substring("--addresses=".Length);
            }
            else
            {
                Fail($"Unknown argument: {a}");
            }
        }

        intervalText  ??= EnvironmentHelper.TryGetVariable("INTERVAL");
        addressesText ??= EnvironmentHelper.TryGetVariable("ADDRESSES");

        if (string.IsNullOrWhiteSpace(intervalText))
            Fail("INTERVAL is required (set --interval <ms> or env INTERVAL).");
        if (string.IsNullOrWhiteSpace(addressesText))
            Fail("ADDRESSES is required (set --addresses <csv> or env ADDRESSES).");

        if (!int.TryParse(intervalText, out int interval) || interval <= 0)
            Fail("INTERVAL must be a positive integer number of milliseconds.");

        string[] addresses = addressesText!.Split(
            ',',
            StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        if (addresses.Length == 0)
            Fail("ADDRESSES must contain at least one non-empty address.");

        return new AppOptions { Interval = interval, Addresses = addresses };
    }

    private static string RequireValue(string[] args, ref int i, string name)
    {
        if (i + 1 >= args.Length)
        {
            Fail($"Argument {name} requires a value.");
        }
        return args[++i];
    }

    private static void Fail(string message)
    {
        Console.Error.WriteLine(message);
        Console.Error.WriteLine();
        PrintHelp(Console.Error);
        Environment.Exit(2);
    }

    private static void PrintHelp(TextWriter w)
    {
        w.WriteLine("PacketLossChecker - ping one or more hosts on an interval and record packet loss.");
        w.WriteLine();
        w.WriteLine("Usage:");
        w.WriteLine("  PacketLossChecker [--interval <ms>] [--addresses <csv>]");
        w.WriteLine();
        w.WriteLine("Options:");
        w.WriteLine("  -i, --interval <ms>      Ping interval in milliseconds (positive integer).");
        w.WriteLine("  -a, --addresses <csv>    Comma-separated list of hosts or IPs.");
        w.WriteLine("  -h, --help               Show this help and exit.");
        w.WriteLine();
        w.WriteLine("Environment variables (used when the matching flag is NOT supplied):");
        w.WriteLine("  INTERVAL      Same as --interval");
        w.WriteLine("  ADDRESSES     Same as --addresses");
        w.WriteLine();
        w.WriteLine("Command-line values take precedence over environment variables.");
    }
}
