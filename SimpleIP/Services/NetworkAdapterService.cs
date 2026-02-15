using System.Net.NetworkInformation;
using System.Diagnostics;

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
            try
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
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'impostazione dell'indirizzo IP: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool AddSecondaryIpAddress(string adapterName, string ipAddress, string subnetMask)
        {
            try
            {
                ExecuteNetshCommand($"netsh interface ip add address name=\"{adapterName}\" {ipAddress} {subnetMask}");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'aggiunta dell'indirizzo IP secondario: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool SetIpAddressDhcp(string adapterName)
        {
            try
            {
                ExecuteNetshCommand($"netsh interface ip set address name=\"{adapterName}\" dhcp");
                ExecuteNetshCommand($"netsh interface ip set dnsservers name=\"{adapterName}\" dhcp");
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'impostazione di DHCP: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public static bool SetDnsServers(string adapterName, List<string> dnsServers, bool useDhcp = false)
        {
            try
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
            catch (Exception ex)
            {
                MessageBox.Show($"Errore nell'impostazione dei DNS: {ex.Message}", "Errore", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
