using SimpleIP.Models;
using SimpleIP.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace SimpleIP.ViewModels;

public class RelayCommand : ICommand
{
    private readonly Action<object?> _execute;
    private readonly Predicate<object?>? _canExecute;

    public event EventHandler? CanExecuteChanged
    {
        add { CommandManager.RequerySuggested += value; }
        remove { CommandManager.RequerySuggested -= value; }
    }

    public RelayCommand(Action<object?> execute, Predicate<object?>? canExecute = null)
    {
        _execute = execute;
        _canExecute = canExecute;
    }

    public bool CanExecute(object? parameter) => _canExecute?.Invoke(parameter) ?? true;
    public void Execute(object? parameter) => _execute(parameter);
}

public class MainViewModel : INotifyPropertyChanged
{
    private NetworkConfiguration? _selectedConfiguration;
    private string _configurationName = string.Empty;
    private string _selectedAdapter = string.Empty;
    private bool _isDhcp = false;
    private ObservableCollection<string> _availableAdapters;
    private ObservableCollection<(string IpAddress, string SubnetMask)> _ipAddresses;
    private ObservableCollection<string> _gateways;
    private ObservableCollection<string> _dnsServersList;
    private ObservableCollection<NetworkConfiguration> _configurations;
    private readonly ConfigurationManager _configManager;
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
            }
        }
    }

    public string ConfigurationName
    {
        get => _configurationName;
        set => SetProperty(ref _configurationName, value);
    }

    public string SelectedAdapter
    {
        get => _selectedAdapter;
        set => SetProperty(ref _selectedAdapter, value);
    }

    public bool IsDhcp
    {
        get => _isDhcp;
        set => SetProperty(ref _isDhcp, value);
    }

    public ObservableCollection<string> AvailableAdapters
    {
        get => _availableAdapters;
        private set => SetProperty(ref _availableAdapters, value);
    }

    public ObservableCollection<(string IpAddress, string SubnetMask)> IpAddresses
    {
        get => _ipAddresses;
        private set => SetProperty(ref _ipAddresses, value);
    }

    public ObservableCollection<string> Gateways
    {
        get => _gateways;
        private set => SetProperty(ref _gateways, value);
    }

    public ObservableCollection<string> DnsServersList
    {
        get => _dnsServersList;
        private set => SetProperty(ref _dnsServersList, value);
    }

    public ObservableCollection<NetworkConfiguration> Configurations
    {
        get => _configurations;
        private set => SetProperty(ref _configurations, value);
    }

    // Commands
    public ICommand NewConfigurationCommand { get; }
    public ICommand DeleteConfigurationCommand { get; }
    public ICommand ImportAdapterCommand { get; }
    public ICommand AddIpAddressCommand { get; }
    public ICommand AddGatewayCommand { get; }
    public ICommand AddDnsServerCommand { get; }
    public ICommand RemoveIpAddressCommand { get; }
    public ICommand RemoveGatewayCommand { get; }
    public ICommand RemoveDnsServerCommand { get; }

    public MainViewModel()
    {
        _availableAdapters = new ObservableCollection<string>();
        _ipAddresses = new ObservableCollection<(string, string)>();
        _gateways = new ObservableCollection<string>();
        _dnsServersList = new ObservableCollection<string>();
        _configurations = new ObservableCollection<NetworkConfiguration>();
        _configManager = new ConfigurationManager();

        // Initialize Commands
        NewConfigurationCommand = new RelayCommand(_ => ExecuteNewConfiguration());
        DeleteConfigurationCommand = new RelayCommand(_ => ExecuteDeleteConfiguration(), _ => SelectedConfiguration != null);
        ImportAdapterCommand = new RelayCommand(_ => ExecuteImportAdapter(), _ => !string.IsNullOrEmpty(SelectedAdapter));
        AddIpAddressCommand = new RelayCommand(_ => AddIpAddress());
        AddGatewayCommand = new RelayCommand(_ => AddGateway());
        AddDnsServerCommand = new RelayCommand(_ => AddDnsServer());

        RemoveIpAddressCommand = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveIpAddress(index);
        });

        RemoveGatewayCommand = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveGateway(index);
        });

        RemoveDnsServerCommand = new RelayCommand(param =>
        {
            if (param is int index)
                RemoveDnsServer(index);
        });

        LoadConfigurations();
    }

    public void SetMessageAction(Action<string> showMessage)
    {
        _showMessage = showMessage;
    }

    public void LoadConfigurations()
    {
        Configurations.Clear();
        var configs = _configManager.GetAllConfigurations();
        foreach (var config in configs)
        {
            Configurations.Add(config);
        }
    }

    private void ExecuteNewConfiguration()
    {
        // Questo sarà gestito da una dialog nel code-behind, ma la logica di salvataggio è qui
        var config = new NetworkConfiguration(ConfigurationName);

        if (SelectedConfiguration?.AdapterConfigurations.Count > 0 || 
            IpAddresses.Count > 0 || Gateways.Count > 0 || DnsServersList.Count > 0)
        {
            var adapterConfig = new Models.AdapterConfiguration
            {
                AdapterName = SelectedAdapter,
                IsDhcp = IsDhcp,
                Gateway = Gateways.FirstOrDefault(),
                DnsServers = DnsServersList.ToList()
            };

            foreach (var (ip, subnet) in IpAddresses)
            {
                adapterConfig.IpAddresses.Add(new IpAddressConfig { IpAddress = ip, SubnetMask = subnet });
            }

            config.AdapterConfigurations.Add(adapterConfig);
        }

        _configManager.SaveConfiguration(config);
        LoadConfigurations();
        _showMessage?.Invoke($"Configuration '{config.Name}' saved successfully");
    }

    private void ExecuteDeleteConfiguration()
    {
        if (SelectedConfiguration == null)
            return;

        _configManager.DeleteConfiguration(SelectedConfiguration.Name);
        LoadConfigurations();
        SelectedConfiguration = null;
        _showMessage?.Invoke($"Configuration deleted successfully");
    }

    private void ExecuteImportAdapter()
    {
        if (string.IsNullOrEmpty(SelectedAdapter))
            return;

        LoadAdapterConfiguration(SelectedAdapter);
        _showMessage?.Invoke($"Configuration imported from adapter '{SelectedAdapter}'");
    }

    public void SetAvailableAdapters(List<string> adapters)
    {
        AvailableAdapters.Clear();
        foreach (var adapter in adapters)
        {
            AvailableAdapters.Add(adapter);
        }
    }

    public void AddIpAddress(string ipAddress = "", string subnetMask = "")
    {
        IpAddresses.Add((ipAddress, subnetMask));
    }

    public void RemoveIpAddress(int index)
    {
        if (index >= 0 && index < IpAddresses.Count)
        {
            IpAddresses.RemoveAt(index);
        }
    }

    public void UpdateIpAddress(int index, string ipAddress, string subnetMask)
    {
        if (index >= 0 && index < IpAddresses.Count)
        {
            IpAddresses[index] = (ipAddress, subnetMask);
        }
    }

    public void AddGateway(string gateway = "")
    {
        Gateways.Add(gateway);
    }

    public void RemoveGateway(int index)
    {
        if (index >= 0 && index < Gateways.Count)
        {
            Gateways.RemoveAt(index);
        }
    }

    public void UpdateGateway(int index, string gateway)
    {
        if (index >= 0 && index < Gateways.Count)
        {
            Gateways[index] = gateway;
        }
    }

    public void AddDnsServer(string dnsServer = "")
    {
        DnsServersList.Add(dnsServer);
    }

    public void RemoveDnsServer(int index)
    {
        if (index >= 0 && index < DnsServersList.Count)
        {
            DnsServersList.RemoveAt(index);
        }
    }

    public void UpdateDnsServer(int index, string dnsServer)
    {
        if (index >= 0 && index < DnsServersList.Count)
        {
            DnsServersList[index] = dnsServer;
        }
    }

    public void ClearConfigurationData()
    {
        ConfigurationName = string.Empty;
        SelectedAdapter = string.Empty;
        IsDhcp = false;
        IpAddresses.Clear();
        Gateways.Clear();
        DnsServersList.Clear();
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

            IsDhcp = ipv4Properties.IsDhcpEnabled;

            IpAddresses.Clear();
            foreach (var unicastAddress in ipProperties.UnicastAddresses.Where(ua => 
                ua.Address.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork))
            {
                IpAddresses.Add((unicastAddress.Address.ToString(), unicastAddress.IPv4Mask?.ToString() ?? ""));
            }

            Gateways.Clear();
            foreach (var gateway in ipProperties.GatewayAddresses)
            {
                Gateways.Add(gateway.Address.ToString());
            }

            DnsServersList.Clear();
            foreach (var dnsAddress in ipProperties.DnsAddresses)
            {
                DnsServersList.Add(dnsAddress.ToString());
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
            IsDhcp = adapterConfig.IsDhcp;

            IpAddresses.Clear();
            foreach (var ipAddr in adapterConfig.IpAddresses)
            {
                IpAddresses.Add((ipAddr.IpAddress, ipAddr.SubnetMask));
            }

            Gateways.Clear();
            if (!string.IsNullOrEmpty(adapterConfig.Gateway))
            {
                Gateways.Add(adapterConfig.Gateway);
            }

            DnsServersList.Clear();
            foreach (var dns in adapterConfig.DnsServers)
            {
                DnsServersList.Add(dns);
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
}
