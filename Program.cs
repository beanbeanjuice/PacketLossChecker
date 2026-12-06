using PacketLossChecker;
using System.Runtime.InteropServices;

Console.WriteLine("Starting PacketLossChecker...");

AppOptions options = AppOptions.Parse(args);
int interval = options.Interval;
string[] addresses = options.Addresses;

using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };
using var sigterm = PosixSignalRegistration.Create(PosixSignal.SIGTERM, ctx => { ctx.Cancel = true; cts.Cancel(); });

List<PacketLossChecker.PacketLossChecker> packetLossCheckers = new List<PacketLossChecker.PacketLossChecker>();
Console.WriteLine($"Checking the following addresses every {interval} milliseconds:");
foreach (string address in addresses)
{
    Console.WriteLine(address);
    packetLossCheckers.Add(new PacketLossChecker.PacketLossChecker(address, interval));
}

var tasks = packetLossCheckers.Select(c => c.Start(cts.Token)).ToList();
tasks.Add(new ProgressUpdater(packetLossCheckers).Start(cts.Token));
await Task.WhenAll(tasks);

Console.WriteLine("\n===== FINAL SUMMARY =====");
foreach (var c in packetLossCheckers)
{
    double l = c.PacketsSent == 0 ? 0.0 : (double)c.PacketsLost / c.PacketsSent * 100.0;
    Console.WriteLine($"{c.IpAddress,-16} sent={c.PacketsSent,-6} lost={c.PacketsLost,-5} loss={l:F2}%");
}
