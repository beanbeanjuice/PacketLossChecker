using System.Net.NetworkInformation;

namespace PacketLossChecker;

public class PacketLossChecker
{
    private static readonly byte[] _pingBuffer = System.Text.Encoding.ASCII.GetBytes("abcdefghijklmnopqrstuvwabcdefghi");
    private static readonly PingOptions _pingOptions = new PingOptions(ttl: 128, dontFragment: false);

    public string IpAddress;
    private int _intervalMs;
    private int _timeoutMs = 4_000;

    public int PacketsSent = 0;
    public int PacketsLost = 0;

    public static int TotalPacketsSent = 0;
    public static int TotalPacketsLost = 0;
    
    public PacketLossChecker(string ipAddress, int intervalMs)
    {
        this.IpAddress = ipAddress;
        this._intervalMs = intervalMs;
    }

    public PacketLossChecker(string ipAddress, int intervalMs, int timeoutMs)
    {
        this.IpAddress = ipAddress;
        this._intervalMs = intervalMs;
        this._timeoutMs = timeoutMs;
    }

    public Task Start(CancellationToken ct = default) => CheckPacketLossAsync(ct);

    private void _LogLoss(string reason)
    {
        Interlocked.Increment(ref TotalPacketsLost);
        PacketsLost++;
        
        FileWriter.Append(reason, IpAddress);
    }

    private void _LogSuccess(long roundTripTime)
    {
        FileWriter.Append("PASS", IpAddress, roundTripTime);
    }

    private async Task CheckPacketLossAsync(CancellationToken ct)
    {
        using var ping = new Ping();
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(_intervalMs));

        try
        {
            while (await timer.WaitForNextTickAsync(ct))
            {
                try
                {
                    Interlocked.Increment(ref TotalPacketsSent);
                    PacketsSent++;

                    PingReply reply = await ping.SendPingAsync(IpAddress, TimeSpan.FromMilliseconds(_timeoutMs), _pingBuffer, _pingOptions, ct);

                    if (reply.Status != IPStatus.Success)
                    {
                        _LogLoss(reply.Status.ToString());
                        continue;
                    }

                    _LogSuccess(reply.RoundtripTime);
                }
                catch (OperationCanceledException) when (ct.IsCancellationRequested) { throw; }
                catch (Exception e)
                {
                    _LogLoss(e.GetType().Name);
                    // Console.WriteLine(e.Message);
                }
            }
        }
        catch (OperationCanceledException) { }
    }
}
