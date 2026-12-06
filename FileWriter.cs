namespace PacketLossChecker;

public class FileWriter
{
    // This will be in the form of the following
    // TIME,PASS,IP,RTT
    // TIME,FAIL,IP
    private static readonly string DATA_DIR = Path.Combine(AppContext.BaseDirectory, "data");
    private static readonly string FILE_PATH = Path.Combine(DATA_DIR, "packets.csv");
    private static readonly object _lock = new();

    public static void Append(string reason, string ipAddress, long? RTT = null)
    {
        DateTime now = DateTime.UtcNow;
        
        lock (_lock)
        {
            string? folderPath = Path.GetDirectoryName(FILE_PATH);
            if (!string.IsNullOrEmpty(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }
            
            using var writer = new StreamWriter(FILE_PATH, append: true);
            
            string line = $"{now:o},{reason},{ipAddress}";

            if (RTT.HasValue)
            {
                line = $"{line},{RTT.Value}";
            }
            
            writer.WriteLine(line);
            // Console.WriteLine(line);
        }
    }
}
