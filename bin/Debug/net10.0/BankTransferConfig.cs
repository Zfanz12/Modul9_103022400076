using Modul9_103022400076;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
public class BankTransferCOnfig
{
    public Config config;
    public string filepath;

    public BankTransferCOnfig()
    {
        config = new Config();
        filepath = @"bank_transfer_config.json";
    try
        {
            ReadConfigFile();
        } catch {
            SetDefault();
            WriteConfigFile();
        }
    }

    public void ReadConfigFile()
    {
        string json = File.ReadAllText(filepath);
        config = JsonSerializer.Deserialize<Config>(json);
    }

    public void WriteConfigFile()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        string jsonString = JsonSerializer.Serialize(config);
        options = new JsonSerializerOptions(JsonSerializerDefaults.Web);
    }

    public void SetDefault()
    {
        config.lang = "en";
        config.transfer = new Transfer(25000000, 6500, 15000);
        config.confirmation = new Confirmation("yes", "ya");
        config.methods = new List<string>() { "RTO (real-time)", "SKN", "RTGS", "BI FAST" };
    }
}