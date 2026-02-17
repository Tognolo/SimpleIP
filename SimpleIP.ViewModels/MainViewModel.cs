using SimpleIP.Models;
using SimpleIP.ViewModels.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SimpleIP.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;
    private readonly List<EventHandler> _canExecuteChangedHandlers = new();

    public event EventHandler? CanExecuteChanged
    {
        add 
        { 
            if (value != null)
                _canExecuteChangedHandlers.Add(value);
        }
        remove 
        { 
            if (value != null)
                _canExecuteChangedHandlers.Remove(value);
        }
    }

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;

    public void Execute(object? parameter) => _execute(parameter);

    public void RaiseCanExecuteChanged()
    {
        foreach (var handler in _canExecuteChangedHandlers)
        {
            handler(this, EventArgs.Empty);
        }
    }
}

public class MainViewModel : INotifyPropertyChanged
{
    private readonly ConfigurationPersistenceService _persistenceService;
    private NetworkConfiguration? _selectedConfiguration;
    private string _configurationName = string.Empty;
    private string _selectedAdapter = string.Empty;
    private string _statusMessage = "Ready";
    private bool _isDhcpv4 = false;
    private bool _isDhcpv6 = false;
    private ObservableCollection<string> _availableAdapters;
    private ObservableCollection<IpAddressConfig> _ipAddressesv4;
    private ObservableCollection<Ipv6AddressConfig> _ipAddressesv6;
    private ObservableCollection<string> _gatewaysv4;
    private ObservableCollection<string> _gatewaysv6;
    private ObservableCollection<string> _dnsServersListv4;
    private ObservableCollection<string> _dnsServersListv6;
    private ObservableCollection<NetworkConfiguration> _configurations;
    private Action<string>? _showMessage;

    public event PropertyChangedEventHandler? PropertyChanged;

    public NetworkConfiguration? SelectedConfiguration
    {
        get => _selectedConfiguration;
        set
        {
            if (_selectedConfiguration != value)
            {
                _selectedConfiguration = value;
                OnPropertyChanged();
                LoadConfigurationData();

                // Update Delete and Apply commands
                ((RelayCommand)DeleteConfigurationCommand).RaiseCanExecuteChanged();
                ((RelayCommand)ApplyConfigurationCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string ConfigurationName
    {
        get => _configurationName;
        set
        {
            if (SetPropertyWithCanExecuteChange(ref _configurationName, value))
            {
                ((RelayCommand)SaveConfigurationCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public string SelectedAdapter
    {
        get => _selectedAdapter;
        set
        {
            if (SetPropertyWithCanExecuteChange(ref _selectedAdapter, value))
            {
                ((RelayCommand)ImportAdapterCommand).RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsDhcpv4
    {
        get => _isDhcpv4;
        set => SetProperty(ref _isDhcpv4, value);
    }

    public bool IsDhcpv6
    {
        get => _isDhcpv6;
        set => SetProperty(ref _isDhcpv6, value);
    }

    public ObservableCollection<string> AvailableAdapters
    {
        get => _availableAdapters;
        private set => SetProperty(ref _availableAdapters, value);
    }

    public ObservableCollection<IpAddressConfig> IpAddressesv4
    {
        get => _ipAddressesv4;
        private set => SetProperty(ref _ipAddressesv4, value);
    }

    public ObservableCollection<Ipv6AddressConfig> IpAddressesv6
    {
        get => _ipAddressesv6;
        private set => SetProperty(ref _ipAddressesv6, value);
    }

    public ObservableCollection<string> Gatewaysv4
    {
        get => _gatewaysv4;
        private set => SetProperty(ref _gatewaysv4, value);
    }

    public ObservableCollection<string> Gatewaysv6
    {
        get => _gatewaysv6;
        private set => SetProperty(ref _gatewaysv6, value);
    }

    public ObservableCollection<string> DnsServersListv4
    {
        get => _dnsServersListv4;
        private set => SetProperty(ref _dnsServersListv4, value);
    }

    public ObservableCollection<string> DnsServersListv6
    {
        get => _dnsServersListv6;
        private set => SetProperty(ref _dnsServersListv6, value);
    }

    // Backward compatibility
    public ObservableCollection<string> DnsServersList => DnsServersListv4;

    public ObservableCollection<NetworkConfiguration> Configurations
    {
        get => _configurations;
        private set => SetProperty(ref _configurations, value);
    }

    // Commands
    public ICommand DeleteConfigurationCommand { get; }
    public ICommand ImportAdapterCommand { get; }
    public ICommand ApplyConfigurationCommand { get; }
    public ICommand SaveConfigurationCommand { get; }
    public ICommand AddIpv4AddressCommand { get; }
    public ICommand AddIpv6AddressCommand { get; }
    public ICommand AddGatewayv4Command { get; }
    public ICommand AddGatewayv6Command { get; }
    public ICommand AddDnsServerv4Command { get; }
    public ICommand AddDnsServerv6Command { get; }
    public ICommand RemoveIpv4AddressCommand { get; }
    public ICommand RemoveIpv6AddressCommand { get; }
    public ICommand RemoveGatewayv4Command { get; }
    public ICommand RemoveGatewayv6Command { get; }
    public ICommand RemoveDnsServerv4Command { get; }
    public ICommand RemoveDnsServerv6Command { get; }

    public MainViewModel()
    {
        _persistenceService = new ConfigurationPersistenceService();

        _availableAdapters = new ObservableCollection<string>();
        _ipAddressesv4 = new ObservableCollection<IpAddressConfig>();
        _ipAddressesv6 = new ObservableCollection<Ipv6AddressConfig>();
        _gatewaysv4 = new ObservableCollection<string>();
        _gatewaysv6 = new ObservableCollection<string>();
        _dnsServersListv4 = new ObservableCollection<string>();
        _dnsServersListv6 = new ObservableCollection<string>();
        _configurations = new ObservableCollection<NetworkConfiguration>();

        // Load persisted configurations
        var savedConfigurations = _persistenceService.LoadConfigurations();
        foreach (var config in savedConfigurations)
        {
            _configurations.Add(config);
        }

        // Initialize Commands
        DeleteConfigurationCommand = new RelayCommand(_ => ExecuteDeleteConfiguration(), _ => SelectedConfiguration != null);
        ImportAdapterCommand = new RelayCommand(_ => ExecuteImportAdapter(), _ => !string.IsNullOrEmpty(SelectedAdapter));
        ApplyConfigurationCommand = new RelayCommand(_ => ExecuteApplyConfiguration(), _ => SelectedConfiguration != null);
        SaveConfigurationCommand = new RelayCommand(_ => ExecuteSaveConfiguration(), _ => !string.IsNullOrEmpty(ConfigurationName));

        AddIpv4AddressCommand = new RelayCommand(_ => AddIpv4Address());
        AddIpv6AddressCommand = new RelayCommand(_ => AddIpv6Address());
        AddGatewayv4Command = new RelayCommand(_ => AddGatewayv4());
        AddGatewayv6Command = new RelayCommand(_ => AddGatewayv6());
        AddDnsServerv4Command = new RelayCommand(_ => AddDnsServerv4());
        AddDnsServerv6Command = new RelayCommand(_ => AddDnsServerv6());

        RemoveIpv4AddressCommand = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveIpv4Address(index);
        });

        RemoveIpv6AddressCommand = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveIpv6Address(index);
        });

        RemoveGatewayv4Command = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveGatewayv4(index);
        });

        RemoveGatewayv6Command = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveGatewayv6(index);
        });

        RemoveDnsServerv4Command = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveDnsServerv4(index);
        });

        RemoveDnsServerv6Command = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveDnsServerv6(index);
        });
    }

    public void SetMessageAction(Action<string> showMessage)
    {
        _showMessage = showMessage;
    }

    public void LoadConfigurations()
    {
        // Placeholder - sarà implementato dalla UI
    }

    private void ExecuteDeleteConfiguration()
    {
        if (SelectedConfiguration == null)
            return;

        var configName = SelectedConfiguration.Name;
        var configToDelete = SelectedConfiguration;
        Configurations.Remove(SelectedConfiguration);
        _persistenceService.DeleteConfiguration(configToDelete);
        StatusMessage = $"Configuration '{configName}' deleted successfully";
    }

    private void ExecuteImportAdapter()
    {
        if (string.IsNullOrEmpty(SelectedAdapter))
            return;

        LoadAdapterConfiguration(SelectedAdapter);
        StatusMessage = $"Configuration imported from adapter '{SelectedAdapter}'";
    }

    private void ExecuteApplyConfiguration()
    {
        if (SelectedConfiguration == null)
        {
            StatusMessage = "Error: No configuration selected";
            return;
        }

        if (string.IsNullOrEmpty(SelectedAdapter))
        {
            StatusMessage = "Error: Select an adapter first";
            return;
        }

        // Clear existing adapter configurations
        SelectedConfiguration.AdapterConfigurations.Clear();

        var adapterConfig = new AdapterConfiguration
        {
            AdapterName = SelectedAdapter,
            IsDhcp = IsDhcpv4,
            IsDhcpV6 = IsDhcpv6,
            Gateway = Gatewaysv4.FirstOrDefault() ?? string.Empty,
            GatewayV6 = Gatewaysv6.FirstOrDefault() ?? string.Empty,
            DnsServersV4 = DnsServersListv4.Where(d => !string.IsNullOrEmpty(d)).ToList(),
            DnsServersV6 = DnsServersListv6.Where(d => !string.IsNullOrEmpty(d)).ToList()
        };

        foreach (var ipAddr in IpAddressesv4)
        {
            adapterConfig.IpAddresses.Add(new IpAddressConfig 
            { 
                IpAddress = ipAddr.IpAddress, 
                SubnetMask = ipAddr.SubnetMask 
            });
        }

        foreach (var ipAddr in IpAddressesv6)
        {
            adapterConfig.IpAddressesV6.Add(new Ipv6AddressConfig 
            { 
                IpAddress = ipAddr.IpAddress, 
                PrefixLength = ipAddr.PrefixLength 
            });
        }

        SelectedConfiguration.AdapterConfigurations.Add(adapterConfig);
        StatusMessage = $"Configuration '{SelectedConfiguration.Name}' applied successfully";
        _persistenceService.SaveConfiguration(SelectedConfiguration);
    }

    private void ExecuteSaveConfiguration()
    {
        if (string.IsNullOrWhiteSpace(ConfigurationName))
        {
            StatusMessage = "Error: Configuration name cannot be empty";
            return;
        }

        // Check if configuration with this name already exists
        var existingConfig = Configurations.FirstOrDefault(c => c.Name == ConfigurationName);

        if (existingConfig != null)
        {
            // Update existing configuration
            existingConfig.AdapterConfigurations.Clear();

            var adapterConfig = new AdapterConfiguration
            {
                AdapterName = SelectedAdapter,
                IsDhcp = IsDhcpv4,
                IsDhcpV6 = IsDhcpv6,
                Gateway = Gatewaysv4.FirstOrDefault() ?? string.Empty,
                GatewayV6 = Gatewaysv6.FirstOrDefault() ?? string.Empty,
                DnsServersV4 = DnsServersListv4.Where(d => !string.IsNullOrEmpty(d)).ToList(),
                DnsServersV6 = DnsServersListv6.Where(d => !string.IsNullOrEmpty(d)).ToList()
            };

            foreach (var ipAddr in IpAddressesv4)
            {
                adapterConfig.IpAddresses.Add(new IpAddressConfig 
                { 
                    IpAddress = ipAddr.IpAddress, 
                    SubnetMask = ipAddr.SubnetMask 
                });
            }

            foreach (var ipAddr in IpAddressesv6)
            {
                adapterConfig.IpAddressesV6.Add(new Ipv6AddressConfig 
                { 
                    IpAddress = ipAddr.IpAddress, 
                    PrefixLength = ipAddr.PrefixLength 
                });
            }

            existingConfig.AdapterConfigurations.Add(adapterConfig);
            StatusMessage = $"Configuration '{ConfigurationName}' updated successfully";
            _persistenceService.SaveConfiguration(existingConfig);
        }
        else
        {
            // Create new configuration
            var newConfig = new NetworkConfiguration(ConfigurationName);

            var adapterConfig = new AdapterConfiguration
            {
                AdapterName = SelectedAdapter,
                IsDhcp = IsDhcpv4,
                IsDhcpV6 = IsDhcpv6,
                Gateway = Gatewaysv4.FirstOrDefault() ?? string.Empty,
                GatewayV6 = Gatewaysv6.FirstOrDefault() ?? string.Empty,
                DnsServersV4 = DnsServersListv4.Where(d => !string.IsNullOrEmpty(d)).ToList(),
                DnsServersV6 = DnsServersListv6.Where(d => !string.IsNullOrEmpty(d)).ToList()
            };

            foreach (var ipAddr in IpAddressesv4)
            {
                adapterConfig.IpAddresses.Add(new IpAddressConfig 
                { 
                    IpAddress = ipAddr.IpAddress, 
                    SubnetMask = ipAddr.SubnetMask 
                });
            }

            foreach (var ipAddr in IpAddressesv6)
            {
                adapterConfig.IpAddressesV6.Add(new Ipv6AddressConfig 
                { 
                    IpAddress = ipAddr.IpAddress, 
                    PrefixLength = ipAddr.PrefixLength 
                });
            }

            newConfig.AdapterConfigurations.Add(adapterConfig);
            Configurations.Add(newConfig);
            SelectedConfiguration = newConfig;
            StatusMessage = $"Configuration '{ConfigurationName}' saved successfully";
            _persistenceService.SaveConfiguration(newConfig);
        }
    }

    public void SetAvailableAdapters(List<string> adapters)
    {
        AvailableAdapters.Clear();
        foreach (var adapter in adapters)
        {
            AvailableAdapters.Add(adapter);
        }
    }

    public void AddIpv4Address(string ipAddress = "", string subnetMask = "")
    {
        IpAddressesv4.Add(new IpAddressConfig { IpAddress = ipAddress, SubnetMask = subnetMask });
    }

    public void RemoveIpv4Address(int index)
    {
        if (index >= 0 && index < IpAddressesv4.Count)
        {
            IpAddressesv4.RemoveAt(index);
        }
    }

    public void UpdateIpv4Address(int index, string ipAddress, string subnetMask)
    {
        if (index >= 0 && index < IpAddressesv4.Count)
        {
            IpAddressesv4[index].IpAddress = ipAddress;
            IpAddressesv4[index].SubnetMask = subnetMask;
        }
    }

    // Backward compatibility methods
    public void AddIpAddress(string ipAddress = "", string subnetMask = "")
    {
        AddIpv4Address(ipAddress, subnetMask);
    }

    public void RemoveIpAddress(int index)
    {
        RemoveIpv4Address(index);
    }

    public void UpdateIpAddress(int index, string ipAddress, string subnetMask)
    {
        UpdateIpv4Address(index, ipAddress, subnetMask);
    }

    public ObservableCollection<IpAddressConfig> IpAddresses => IpAddressesv4;

    public void AddIpv6Address(string ipAddress = "", int prefixLength = 64)
    {
        IpAddressesv6.Add(new Ipv6AddressConfig { IpAddress = ipAddress, PrefixLength = prefixLength });
    }

    public void RemoveIpv6Address(int index)
    {
        if (index >= 0 && index < IpAddressesv6.Count)
        {
            IpAddressesv6.RemoveAt(index);
        }
    }

    public void UpdateIpv6Address(int index, string ipAddress, int prefixLength)
    {
        if (index >= 0 && index < IpAddressesv6.Count)
        {
            IpAddressesv6[index].IpAddress = ipAddress;
            IpAddressesv6[index].PrefixLength = prefixLength;
        }
    }

    public void AddGatewayv4(string gateway = "")
    {
        Gatewaysv4.Add(gateway);
    }

    public void RemoveGatewayv4(int index)
    {
        if (index >= 0 && index < Gatewaysv4.Count)
        {
            Gatewaysv4.RemoveAt(index);
        }
    }

    public void UpdateGatewayv4(int index, string gateway)
    {
        if (index >= 0 && index < Gatewaysv4.Count)
        {
            Gatewaysv4[index] = gateway;
        }
    }

    // Backward compatibility methods
    public void AddGateway(string gateway = "")
    {
        AddGatewayv4(gateway);
    }

    public void RemoveGateway(int index)
    {
        RemoveGatewayv4(index);
    }

    public void UpdateGateway(int index, string gateway)
    {
        UpdateGatewayv4(index, gateway);
    }

    public ObservableCollection<string> Gateways => Gatewaysv4;

    public void AddGatewayv6(string gateway = "")
    {
        Gatewaysv6.Add(gateway);
    }

    public void RemoveGatewayv6(int index)
    {
        if (index >= 0 && index < Gatewaysv6.Count)
        {
            Gatewaysv6.RemoveAt(index);
        }
    }

    public void UpdateGatewayv6(int index, string gateway)
    {
        if (index >= 0 && index < Gatewaysv6.Count)
        {
            Gatewaysv6[index] = gateway;
        }
    }

    public void AddDnsServerv4(string dnsServer = "")
    {
        DnsServersListv4.Add(dnsServer);
    }

    public void RemoveDnsServerv4(int index)
    {
        if (index >= 0 && index < DnsServersListv4.Count)
        {
            DnsServersListv4.RemoveAt(index);
        }
    }

    public void UpdateDnsServerv4(int index, string dnsServer)
    {
        if (index >= 0 && index < DnsServersListv4.Count)
        {
            DnsServersListv4[index] = dnsServer;
        }
    }

    public void AddDnsServerv6(string dnsServer = "")
    {
        DnsServersListv6.Add(dnsServer);
    }

    public void RemoveDnsServerv6(int index)
    {
        if (index >= 0 && index < DnsServersListv6.Count)
        {
            DnsServersListv6.RemoveAt(index);
        }
    }

    public void UpdateDnsServerv6(int index, string dnsServer)
    {
        if (index >= 0 && index < DnsServersListv6.Count)
        {
            DnsServersListv6[index] = dnsServer;
        }
    }

    // Backward compatibility methods
    public void AddDnsServer(string dnsServer = "")
    {
        AddDnsServerv4(dnsServer);
    }

    public void RemoveDnsServer(int index)
    {
        RemoveDnsServerv4(index);
    }

    public void UpdateDnsServer(int index, string dnsServer)
    {
        UpdateDnsServerv4(index, dnsServer);
    }

    public void ClearConfigurationData()
    {
        ConfigurationName = string.Empty;
        SelectedAdapter = string.Empty;
        IsDhcpv4 = false;
        IsDhcpv6 = false;
        IpAddressesv4.Clear();
        IpAddressesv6.Clear();
        Gatewaysv4.Clear();
        Gatewaysv6.Clear();
        DnsServersListv4.Clear();
        DnsServersListv6.Clear();
    }

    public void LoadAdapterConfiguration(string adapterName)
    {
        try
        {
            var adapters = System.Net.NetworkInformation.NetworkInterface.GetAllNetworkInterfaces();
            var adapter = adapters.FirstOrDefault(a => a.Name == adapterName);

            if (adapter == null)
                return;

            var ipProperties = adapter.GetIPProperties();
            var ipv4Properties = ipProperties.GetIPv4Properties();

            IsDhcpv4 = ipv4Properties?.IsDhcpEnabled ?? false;
            IsDhcpv6 = false; // IPv6 autoconfig detection

            // Clear existing data
            IpAddressesv4.Clear();
            IpAddressesv6.Clear();
            Gatewaysv4.Clear();
            Gatewaysv6.Clear();

            // Load IPv4 Addresses
            foreach (var unicastAddress in ipProperties.UnicastAddresses.Where(ua => 
                ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
            {
                IpAddressesv4.Add(new IpAddressConfig
                {
                    IpAddress = unicastAddress.Address.ToString(),
                    SubnetMask = unicastAddress.IPv4Mask?.ToString() ?? ""
                });
            }

            // Load IPv6 Addresses
            foreach (var unicastAddress in ipProperties.UnicastAddresses.Where(ua => 
                ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6))
            {
                IpAddressesv6.Add(new Ipv6AddressConfig
                {
                    IpAddress = unicastAddress.Address.ToString(),
                    PrefixLength = unicastAddress.PrefixLength
                });
            }

            // Load IPv4 Gateways
            foreach (var gateway in ipProperties.GatewayAddresses.Where(g => 
                g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
            {
                Gatewaysv4.Add(gateway.Address.ToString());
            }

            // Load IPv6 Gateways
            foreach (var gateway in ipProperties.GatewayAddresses.Where(g => 
                g.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6))
            {
                Gatewaysv6.Add(gateway.Address.ToString());
            }

            // Load DNS Servers - separating IPv4 and IPv6
            DnsServersListv4.Clear();
            DnsServersListv6.Clear();
            foreach (var dnsAddress in ipProperties.DnsAddresses.Where(d => !string.IsNullOrEmpty(d.ToString())))
            {
                if (dnsAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    DnsServersListv4.Add(dnsAddress.ToString());
                }
                else if (dnsAddress.AddressFamily == System.Net.Sockets.AddressFamily.InterNetworkV6)
                {
                    DnsServersListv6.Add(dnsAddress.ToString());
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error loading adapter configuration: {ex.Message}");
        }
    }

    private void LoadConfigurationData()
    {
        if (_selectedConfiguration == null)
        {
            ClearConfigurationData();
            return;
        }

        ConfigurationName = _selectedConfiguration.Name;

        if (_selectedConfiguration.AdapterConfigurations.Count > 0)
        {
            var adapterConfig = _selectedConfiguration.AdapterConfigurations[0];
            SelectedAdapter = adapterConfig.AdapterName;
            IsDhcpv4 = adapterConfig.IsDhcp;
            IsDhcpv6 = adapterConfig.IsDhcpV6;

            // Load IPv4 Addresses
            IpAddressesv4.Clear();
            foreach (var ipAddr in adapterConfig.IpAddresses)
            {
                IpAddressesv4.Add(new IpAddressConfig { IpAddress = ipAddr.IpAddress, SubnetMask = ipAddr.SubnetMask });
            }

            // Load IPv6 Addresses
            IpAddressesv6.Clear();
            foreach (var ipAddr in adapterConfig.IpAddressesV6)
            {
                IpAddressesv6.Add(new Ipv6AddressConfig { IpAddress = ipAddr.IpAddress, PrefixLength = ipAddr.PrefixLength });
            }

            // Load IPv4 Gateways
            Gatewaysv4.Clear();
            if (!string.IsNullOrEmpty(adapterConfig.Gateway))
            {
                Gatewaysv4.Add(adapterConfig.Gateway);
            }

            // Load IPv6 Gateways
            Gatewaysv6.Clear();
            if (!string.IsNullOrEmpty(adapterConfig.GatewayV6))
            {
                Gatewaysv6.Add(adapterConfig.GatewayV6);
            }

            // Load DNS Servers - separating IPv4 and IPv6
            DnsServersListv4.Clear();
            DnsServersListv6.Clear();
            foreach (var dns in adapterConfig.DnsServersV4)
            {
                DnsServersListv4.Add(dns);
            }
            foreach (var dns in adapterConfig.DnsServersV6)
            {
                DnsServersListv6.Add(dns);
            }
        }
        else
        {
            ClearConfigurationData();
        }
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
        }
    }

    private bool SetPropertyWithCanExecuteChange<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (!EqualityComparer<T>.Default.Equals(field, value))
        {
            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
        return false;
    }
}
