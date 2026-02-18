using SimpleIP.Extensions;
using SimpleIP.Models;
using System.Diagnostics;
using System.Management;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace SimpleIP.Services
{
    public static class NetworkAdapterService
    {
        public static IEnumerable<NetworkInterfaceWrapper> GetNetworkAdapters()
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(ni => ni.NetworkInterfaceType != NetworkInterfaceType.Loopback)
                .Select(ni => new NetworkInterfaceWrapper(ni));
        }

        public static bool SetIpAddressStatic(string adapterName, string ipAddress, string subnetMask, string? gateway = null)
        {
            var commands = new List<string>
                {
                    $"netsh interface ip set address name=\"{adapterName}\" static {ipAddress} {subnetMask}"
                };

            if (!string.IsNullOrEmpty(gateway))
            {
                commands.Add($"netsh interface ip set address name=\"{adapterName}\" gateway={gateway}");
            }

            foreach (var cmd in commands)
            {
                ExecuteNetshCommand(cmd);
            }

            return true;
        }

        public static bool AddSecondaryIpAddress(string adapterName, string ipAddress, string subnetMask)
        {
            ExecuteNetshCommand($"netsh interface ip add address name=\"{adapterName}\" {ipAddress} {subnetMask}");
            return true;
        }

        public static bool SetIpAddressDhcp(string adapterName)
        {
            ExecuteNetshCommand($"netsh interface ip set address name=\"{adapterName}\" dhcp");
            ExecuteNetshCommand($"netsh interface ip set dnsservers name=\"{adapterName}\" dhcp");
            return true;
        }

        public static bool SetDnsServers(string adapterName, List<string> dnsServers, bool useDhcp = false)
        {
            if (useDhcp)
            {
                ExecuteNetshCommand($"netsh interface ip set dnsservers name=\"{adapterName}\" dhcp");
            }
            else if (dnsServers.Count > 0)
            {
                ExecuteNetshCommand($"netsh interface ip set dnsservers name=\"{adapterName}\" static {dnsServers[0]}");

                for (int i = 1; i < dnsServers.Count; i++)
                {
                    ExecuteNetshCommand($"netsh interface ip add dnsservers name=\"{adapterName}\" {dnsServers[i]}");
                }
            }
            return true;
        }

        private static void ExecuteNetshCommand(string command)
        {
            ProcessStartInfo psi = new()
            {
                FileName = "netsh",
                Arguments = command.Replace("netsh ", ""),
                RedirectStandardOutput = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            using (Process? process = Process.Start(psi))
            {
                process?.WaitForExit();
            }
        }

        public static AdapterConfiguration? GetNetworkConfiguration(this NetworkInterfaceWrapper wrapper)
        {
            try
            {
                var ipProps = wrapper.NetworkInterface.GetIPProperties();
                var ipAddresses = ipProps.UnicastAddresses.Where(g => g.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(addr => new IpAddressConfig
                    {
                        IpAddress = addr.Address.ToString(),
                        SubnetMask = addr.IPv4Mask?.ToString() ?? ""
                    })
                    .ToList();
                var gateways = ipProps.GatewayAddresses.Where(g => g.Address.AddressFamily == AddressFamily.InterNetwork)
                    .Select(g => g.Address.ToString())
                    .ToList();

                var config = new AdapterConfiguration
                {
                    Name = $"Current - {wrapper}",
                    IpAddresses = ipAddresses,
                    Gateways = gateways,
                    UseDhcp = ipProps.GetIPv4Properties()?.IsDhcpEnabled ?? false,
                    InterfaceId = wrapper.Id
                };

                return config;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error reading current configuration: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public static string ApplyConfiguration(NetworkInterfaceWrapper wrapper, AdapterConfiguration config)
        {
            try
            {
                var adapter = GetAdapter(wrapper.Id);
                if (adapter == null)
                {
                    return "Network adapter not found.";
                }

                if (config.UseDhcp)
                {
                    // Enable DHCP
                    var result = adapter.InvokeMethod("EnableDHCP");
                    if (result == 0)
                        return string.Empty;

                    return $"Failed to enable DHCP. Return value: {result}";
                }

                // Prepare IP addresses and subnet masks
                var ipAddresses = config.IpAddresses.Select(ip => ip.IpAddress).ToArray();
                var subnetMasks = config.IpAddresses.Select(ip => ip.SubnetMask).ToArray();

                // Set IP addresses
                var setIP = adapter.InvokeMethod("EnableStatic", ipAddresses, subnetMasks);

                if (setIP != 0)
                {
                    return $"Failed to set IP address. Return value: {setIP}";
                }

                // Set gateways if provided
                if (config.Gateways.Count > 0)
                {
                    var gatewayMetrics = Enumerable.Repeat(1, config.Gateways.Count).ToArray();
                    var setGateway = adapter.InvokeMethod("SetGateways", config.Gateways.ToArray(), gatewayMetrics);

                    if (setGateway != 0)
                    {
                        return $"Failed to set gateway. Return value: {setGateway}";
                    }
                }

                return string.Empty;
            }
            catch (Exception ex)
            {
                return $"Error applying configuration: {ex.Message}\n\nMake sure you run the application as Administrator.";
            }
        }

        private static ManagementObject? GetAdapter(string adapterId)
        {
            var searcherId = new ManagementObjectSearcher($"SELECT * FROM Win32_NetworkAdapterConfiguration WHERE SettingID = '{adapterId}'");
            foreach (var o in searcherId.Get())
            {
                return (ManagementObject)o;
            }

            return null;
        }
    }
}
