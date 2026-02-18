using System.Diagnostics;
using System.Net.NetworkInformation;

namespace SimpleIP.Services
{
    public class NetworkAdapterService
    {
        public static List<NetworkInterface> GetNetworkAdapters()
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(ni => ni.NetworkInterfaceType == NetworkInterfaceType.Ethernet ||
                            ni.NetworkInterfaceType == NetworkInterfaceType.Wireless80211)
                .ToList();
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
    }
}
