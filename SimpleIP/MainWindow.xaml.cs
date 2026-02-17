using SimpleIP.Services;
using SimpleIP.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SimpleIP;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel;

    public MainWindow()
    {
        InitializeComponent();

        _viewModel = (MainViewModel)this.DataContext;

        _viewModel.SetMessageAction(message =>
            MessageBox.Show(message, "Information", MessageBoxButton.OK, MessageBoxImage.Information));

        LoadNetworkAdapters(_viewModel);
        _viewModel.LoadConfigurations();
    }

    private void LoadNetworkAdapters(MainViewModel viewModel)
    {
        var adapters = NetworkAdapterService.GetNetworkAdapters()
            .Select(a => a.Name)
            .ToList();

        viewModel.SetAvailableAdapters(adapters);
    }

    private void BtnRemoveIpv4Address_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = IpAddressesv4ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveIpv4Address(index);
            }
        }
    }

    private void BtnRemoveIpv6Address_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = IpAddressesv6ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveIpv6Address(index);
            }
        }
    }

    private void BtnRemoveGatewayv4_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = Gatewaysv4ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveGatewayv4(index);
            }
        }
    }

    private void BtnRemoveGatewayv6_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = Gatewaysv6ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveGatewayv6(index);
            }
        }
    }

    private void BtnRemoveDnsServerv4_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = DnsServersv4ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveDnsServerv4(index);
            }
        }
    }

    private void BtnRemoveDnsServerv6_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = DnsServersv6ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveDnsServerv6(index);
            }
        }
    }

    private void BtnRemoveDnsServer_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn)
        {
            var index = DnsServersv4ItemsControl.Items.IndexOf(btn.Tag);
            if (index >= 0)
            {
                _viewModel.RemoveDnsServerv4(index);
            }
        }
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
