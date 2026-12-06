using DotNetEnv;

namespace PacketLossChecker;

public static class EnvironmentHelper
{

    private static bool _isLoaded = false;

    private static void LoadEnvironmentFile()
    {
        if (_isLoaded) return;
        
        Env.Load();
        _isLoaded = true;
    }
    
    public static string? TryGetVariable(string variable)
    {
        if (!_isLoaded) LoadEnvironmentFile();
        return Environment.GetEnvironmentVariable(variable);
    }

    public static string GetVariable(string variable)
    {
        if (!_isLoaded) LoadEnvironmentFile();
        
        string? temp = Environment.GetEnvironmentVariable(variable);

        if (temp == null)
        {
            throw new NullReferenceException($"{variable} is not set up.");
        }

        return temp;
    }
    
}
