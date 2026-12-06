namespace PacketLossChecker;

public class ProgressUpdater
{
    private const int INTERVAL_MS = 10_000;
    
    private List<PacketLossChecker> _checkers;

    public ProgressUpdater(List<PacketLossChecker> checkers)
    {
        this._checkers = checkers;
    }

    public Task Start(CancellationToken ct) => GiveProgressUpdate(ct);
    
    private async Task GiveProgressUpdate(CancellationToken ct)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(INTERVAL_MS));

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                int totalPacketsLost = Interlocked.CompareExchange(ref PacketLossChecker.TotalPacketsLost, 0, 0);
                int totalPacketsSent = Interlocked.CompareExchange(ref PacketLossChecker.TotalPacketsSent, 0, 0);

                if (totalPacketsSent == 0)
                {
                    continue;
                }

                double packetLoss = (double)totalPacketsLost / totalPacketsSent * 100.0;

                Console.Write("\n\n\n");
                Console.WriteLine("========================");
                Console.WriteLine(DateTime.UtcNow);
                Console.WriteLine($"Total Packets Sent: {totalPacketsSent}");
                Console.WriteLine($"Total Packets Lost: {totalPacketsLost}");
                Console.WriteLine($"Packet Loss: {Math.Round(packetLoss, 2)}%");
                PrintIndividualSummary();
                Console.WriteLine("========================");
            }
        }
        catch (OperationCanceledException) { }
    }
    
    private void PrintIndividualSummary()
    {
        foreach (var c in _checkers)
        {
            int sent = c.PacketsSent, lost = c.PacketsLost;
            
            double loss = sent == 0 ? 0.0 : (double)lost / sent * 100.0;
            Console.WriteLine($"{c.IpAddress,-16} sent={sent,-6} lost={lost,-5} loss={loss:F2}%");
        }
    }
}
