using CommunityToolkit.Mvvm.ComponentModel;
using SimpleIP.Models;
using System.Collections.ObjectModel;

namespace SimpleIP.ViewModels;

/// <summary>
/// ViewModel-level AdapterConfiguration using CommunityToolkit.Mvvm for MVVM support
/// </summary>
public partial class AdapterConfiguration : ObservableObject
{
    [ObservableProperty]
    private string adapterName = string.Empty;

    [ObservableProperty]
    private bool isDhcp = false;

    [ObservableProperty]
    private bool isDhcpV6 = false;

    [ObservableProperty]
    private string? gateway;

    [ObservableProperty]
    private string? gatewayV6;

    [ObservableProperty]
    private ObservableCollection<IpAddressConfig> ipAddresses = [];

    [ObservableProperty]
    private ObservableCollection<Ipv6AddressConfig> ipAddressesV6 = [];

    [ObservableProperty]
    private ObservableCollection<string> dnsServersV4 = [];

    [ObservableProperty]
    private ObservableCollection<string> dnsServersV6 = [];

    [ObservableProperty]
    private ObservableCollection<string> gatewaysV4 = [];

    [ObservableProperty]
    private ObservableCollection<string> gatewaysV6 = [];

    [ObservableProperty]
    private bool dhcpDns = false;

    // Backward compatibility
    public ObservableCollection<string> DnsServers 
    { 
        get => DnsServersV4;
        set => DnsServersV4 = value;
    }

    /// <summary>
    /// Creates a deep copy of the current AdapterConfiguration instance
    /// </summary>
    /// <returns>A new instance with copied values</returns>
    public AdapterConfiguration GetCopy()
    {
        return new AdapterConfiguration
        {
            AdapterName = AdapterName,
            IsDhcp = IsDhcp,
            IsDhcpV6 = IsDhcpV6,
            Gateway = Gateway,
            GatewayV6 = GatewayV6,
            IpAddresses = new ObservableCollection<IpAddressConfig>(IpAddresses.Select(ip => new IpAddressConfig 
            { 
                IpAddress = ip.IpAddress, 
                SubnetMask = ip.SubnetMask 
            })),
            IpAddressesV6 = new ObservableCollection<Ipv6AddressConfig>(IpAddressesV6.Select(ip => new Ipv6AddressConfig 
            { 
                IpAddress = ip.IpAddress, 
                PrefixLength = ip.PrefixLength 
            })),
            DnsServersV4 = new ObservableCollection<string>(DnsServersV4),
            DnsServersV6 = new ObservableCollection<string>(DnsServersV6),
            GatewaysV4 = new ObservableCollection<string>(GatewaysV4),
            GatewaysV6 = new ObservableCollection<string>(GatewaysV6),
            DhcpDns = DhcpDns
        };
    }

    /// <summary>
    /// Converts the ViewModel AdapterConfiguration to a Model AdapterConfiguration
    /// </summary>
    /// <returns>A new Models.AdapterConfiguration instance</returns>
    public Models.AdapterConfiguration ToModel()
    {
        return new Models.AdapterConfiguration
        {
            AdapterName = AdapterName,
            IsDhcp = IsDhcp,
            IsDhcpV6 = IsDhcpV6,
            Gateway = Gateway,
            GatewayV6 = GatewayV6,
            IpAddresses = new List<IpAddressConfig>(IpAddresses),
            IpAddressesV6 = new List<Ipv6AddressConfig>(IpAddressesV6),
            DnsServersV4 = new List<string>(DnsServersV4),
            DnsServersV6 = new List<string>(DnsServersV6),
            DhcpDns = DhcpDns
        };
    }

    /// <summary>
    /// Creates a ViewModel AdapterConfiguration from a Model AdapterConfiguration
    /// </summary>
    /// <param name="modelConfig">The model configuration to convert</param>
    /// <returns>A new ViewModel AdapterConfiguration instance</returns>
    public static AdapterConfiguration FromModel(Models.AdapterConfiguration modelConfig)
    {
        return new AdapterConfiguration
        {
            AdapterName = modelConfig.AdapterName,
            IsDhcp = modelConfig.IsDhcp,
            IsDhcpV6 = modelConfig.IsDhcpV6,
            Gateway = modelConfig.Gateway,
            GatewayV6 = modelConfig.GatewayV6,
            IpAddresses = new ObservableCollection<IpAddressConfig>(modelConfig.IpAddresses),
            IpAddressesV6 = new ObservableCollection<Ipv6AddressConfig>(modelConfig.IpAddressesV6),
            DnsServersV4 = new ObservableCollection<string>(modelConfig.DnsServersV4),
            DnsServersV6 = new ObservableCollection<string>(modelConfig.DnsServersV6),
            DhcpDns = modelConfig.DhcpDns
        };
    }
}
