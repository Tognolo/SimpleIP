namespace SimpleIP.Models;

public class IpAddressConfig
{
    public string IpAddress { get; set; } = string.Empty;
    public string SubnetMask { get; set; } = string.Empty;
}

public class Ipv6AddressConfig
{
    public string IpAddress { get; set; } = string.Empty;
    public int PrefixLength { get; set; } = 64;
}

public class AdapterConfiguration
{
    public string AdapterName { get; set; } = string.Empty;
    public bool IsDhcp { get; set; } = false;
    public bool IsDhcpV6 { get; set; } = false;
    public List<string> Gateways { get; set; } = [];
    public List<string> GatewaysV6 { get; set; } = [];
    public List<IpAddressConfig> IpAddresses { get; set; } = [];
    public List<Ipv6AddressConfig> IpAddressesV6 { get; set; } = [];
    public List<string> DnsServersV4 { get; set; } = [];
    public List<string> DnsServersV6 { get; set; } = [];
    public bool DhcpDns { get; set; } = false;

    // Backward compatibility
    public List<string> DnsServers 
    { 
        get => DnsServersV4;
        set => DnsServersV4 = value;
    }
}

public class NetworkConfiguration
{
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public List<AdapterConfiguration> AdapterConfigurations { get; set; } = [];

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
