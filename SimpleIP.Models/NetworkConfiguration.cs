namespace SimpleIP.Models;

public class IpAddressConfig
{
    public string IpAddress { get; set; } = string.Empty;
    public string SubnetMask { get; set; } = string.Empty;
}

public class AdapterConfiguration
{
    public string AdapterName { get; set; } = string.Empty;
    public bool IsDhcp { get; set; } = false;
    public string? Gateway { get; set; }
    public List<IpAddressConfig> IpAddresses { get; set; } = new();
    public List<string> DnsServers { get; set; } = new();
    public bool DhcpDns { get; set; } = false;
}

public class NetworkConfiguration
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public List<AdapterConfiguration> AdapterConfigurations { get; set; } = new();

    public NetworkConfiguration()
    {
    }

    public NetworkConfiguration(string name)
    {
        Name = name;
        CreatedDate = DateTime.Now;
    }

    public override string ToString()
    {
        return $"{Name} ({CreatedDate:yyyy-MM-dd HH:mm})";
    }
}
