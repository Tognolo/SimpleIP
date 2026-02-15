using SimpleIP.Models;
using SimpleIP.Services;
using System.Net.NetworkInformation;
using System.Windows;
using System.Windows.Controls;

namespace SimpleIP;

public partial class MainWindow : Window
{
    private readonly ConfigurationManager _configManager;
    private NetworkConfiguration? _selectedConfiguration;

    public MainWindow()
    {
        InitializeComponent();
        _configManager = new ConfigurationManager();
        LoadNetworkAdapters();
        RefreshConfigurationsList();
    }

    private void LoadNetworkAdapters()
    {
        CmbAdapter.Items.Clear();
        var adapters = NetworkAdapterService.GetNetworkAdapters();

        foreach (var adapter in adapters)
        {
            CmbAdapter.Items.Add(adapter.Name);
        }
    }

    private void RefreshConfigurationsList()
    {
        LstConfigurations.Items.Clear();
        var configurations = _configManager.GetAllConfigurations();

        foreach (var config in configurations)
        {
            LstConfigurations.Items.Add(config);
        }
    }

    private void LstConfigurations_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (LstConfigurations.SelectedItem is NetworkConfiguration config)
        {
            _selectedConfiguration = config;
            DisplayConfiguration(config);
        }
        else
        {
            ClearConfigurationDisplay();
        }
    }

    private void DisplayConfiguration(NetworkConfiguration config)
    {
        TxtName.Text = config.Name;

        if (config.AdapterConfigurations.Count > 0)
        {
            var adapterConfig = config.AdapterConfigurations[0];
            CmbAdapter.SelectedItem = adapterConfig.AdapterName;

            if (adapterConfig.IpAddresses.Count > 0)
            {
                var ipConfig = adapterConfig.IpAddresses[0];
                TxtIpAddress.Text = ipConfig.IpAddress;
                TxtSubnetMask.Text = ipConfig.SubnetMask;
            }
            else
            {
                TxtIpAddress.Clear();
                TxtSubnetMask.Clear();
            }

            TxtGateway.Text = adapterConfig.Gateway ?? "";
            TxtDnsServers.Text = string.Join(Environment.NewLine, adapterConfig.DnsServers);
        }
        else
        {
            ClearConfigurationDisplay();
        }
    }

    private void ClearConfigurationDisplay()
    {
        TxtName.Clear();
        CmbAdapter.SelectedIndex = -1;
        TxtIpAddress.Clear();
        TxtSubnetMask.Clear();
        TxtGateway.Clear();
        TxtDnsServers.Clear();
        _selectedConfiguration = null;
    }

    private void BtnNew_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new InputDialog("New Configuration", "Configuration Name:");
        if (dialog.ShowDialog() == true && !string.IsNullOrWhiteSpace(dialog.InputValue))
        {
            var config = new NetworkConfiguration(dialog.InputValue);
            _configManager.SaveConfiguration(config);
            RefreshConfigurationsList();
        }
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedConfiguration == null)
        {
            MessageBox.Show("Please select a configuration to delete.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show(
            $"Delete configuration '{_selectedConfiguration.Name}'?",
            "Confirm Deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            _configManager.DeleteConfiguration(_selectedConfiguration.Name);
            RefreshConfigurationsList();
        }
    }

    private void CmbAdapter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        // This handler can be used for adapter-specific logic in the future
        // For now, it's just a placeholder to handle selection changes
    }
}

public class InputDialog : Window
{
    private TextBox? _textBox;
    public string InputValue { get; set; } = string.Empty;

    public InputDialog(string title, string prompt)
    {
        Title = title;
        Width = 400;
        Height = 150;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;

        var grid = new Grid { Margin = new Thickness(10) };
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

        var label = new TextBlock { Text = prompt, Margin = new Thickness(0, 0, 0, 5) };
        Grid.SetRow(label, 0);
        grid.Children.Add(label);

        _textBox = new TextBox { Height = 24, Margin = new Thickness(0, 0, 0, 10) };
        Grid.SetRow(_textBox, 1);
        grid.Children.Add(_textBox);

        var buttonPanel = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        Grid.SetRow(buttonPanel, 2);

        var btnOK = new Button { Content = "OK", Width = 70, Height = 24, Margin = new Thickness(0, 0, 5, 0) };
        btnOK.Click += (s, e) =>
        {
            InputValue = _textBox.Text;
            DialogResult = true;
        };
        buttonPanel.Children.Add(btnOK);

        var btnCancel = new Button { Content = "Cancel", Width = 70, Height = 24 };
        btnCancel.Click += (s, e) => DialogResult = false;
        buttonPanel.Children.Add(btnCancel);

        grid.Children.Add(buttonPanel);

        Content = grid;
    }
}
