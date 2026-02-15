namespace SimpleIP.Models
{
    public class NetworkConfiguration
    {
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public List<AdapterConfiguration> AdapterConfigurations { get; set; } = new();

        public NetworkConfiguration() { }

        public NetworkConfiguration(string name)
        {
            Name = name;
        }
    }

    public class AdapterConfiguration
    {
        public string AdapterName { get; set; } = string.Empty;
        public string InterfaceIndex { get; set; } = string.Empty;
        public bool IsDhcp { get; set; }
        public List<IpAddressConfig> IpAddresses { get; set; } = new();
        public string? Gateway { get; set; }
        public List<string> DnsServers { get; set; } = new();
        public bool DhcpDns { get; set; }

        public override string ToString() => AdapterName;
    }

    public class IpAddressConfig
    {
        public string IpAddress { get; set; } = string.Empty;
        public string SubnetMask { get; set; } = string.Empty;
    }
}
