class Program
{
    static void Main(string[] args)
    {
        // =========================== Bad code ================================
        // ConfigManager orderConfig = new ConfigManager();
        // Console.WriteLine("Order config max retries: " + orderConfig.GetConfig("maxRetries"));

        // ConfigManager paymentConfig = new ConfigManager();
        // paymentConfig.SetConfig("maxRetries", "5");
        // Console.WriteLine("Payment config max retires: " + paymentConfig.GetConfig("maxRetries"));

        // Console.WriteLine("Order config max retries: " + orderConfig.GetConfig("maxRetries"));

        // ============================= Good code ================================
        ConfigManager2 orderConfig2 = ConfigManager2.GetInstance();
        Console.WriteLine("Order config max retries: " + orderConfig2.GetConfig("maxRetries"));

        ConfigManager2 paymentConfig2 = ConfigManager2.GetInstance();
        paymentConfig2.SetConfig("maxRetries", "5");
        Console.WriteLine("Payment config max retires: " + paymentConfig2.GetConfig("maxRetries"));

        Console.WriteLine("Order config max retries: " + paymentConfig2.GetConfig("maxRetries"));
    }
}

#region Application configuration manager
public class ConfigManager
{
    // =========================== Bad code ================================
    private Dictionary<string, string> settings = new Dictionary<string, string>();
    public ConfigManager()
    {
        settings["conStr"] = "ms-sql connection string...";
        settings["maxRetries"] = "3";
    }
    public string GetConfig(string key)
    {
        return settings[key];
    }
    public void SetConfig(string key, string value)
    {
        settings[key] = value;
    }
}

// ============================= Good code ================================
public class ConfigManager2
{
    public static ConfigManager2? configManager = null;
    private Dictionary<string, string> settings = new Dictionary<string, string>();
    private ConfigManager2()
    {
        settings["conStr"] = "ms-sql connection stirng...";
        settings["maxRetries"] = "3";
    }
    public static ConfigManager2 GetInstance()
    {
        if (configManager == null) configManager = new ConfigManager2();
        return configManager;
    }
    public string GetConfig(string key)
    {
        return settings[key];
    }
    public void SetConfig(string key, string value)
    {
        settings[key] = value;
    }
}
#endregion
