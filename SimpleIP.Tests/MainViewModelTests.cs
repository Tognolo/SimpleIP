using SimpleIP.Models;
using SimpleIP.ViewModels;

namespace SimpleIP.Tests;

public class NetworkConfigurationTests
{
    [Fact]
    public void NetworkConfiguration_Constructor_SetsName()
    {
        // Arrange & Act
        var config = new NetworkConfiguration("TestConfig");

        // Assert
        Assert.Equal("TestConfig", config.Name);
        Assert.NotEqual(default, config.CreatedDate);
    }

    [Fact]
    public void NetworkConfiguration_AddAdapterConfiguration()
    {
        // Arrange
        var config = new NetworkConfiguration("TestConfig");
        var adapterConfig = new Models.AdapterConfiguration { AdapterName = "Ethernet" };

        // Act
        config.AdapterConfigurations.Add(adapterConfig);

        // Assert
        Assert.Single(config.AdapterConfigurations);
        Assert.Equal("Ethernet", config.AdapterConfigurations[0].AdapterName);
    }

    [Fact]
    public void AdapterConfiguration_AddIpAddress()
    {
        // Arrange
        var adapterConfig = new Models.AdapterConfiguration { AdapterName = "Ethernet" };
        var ipConfig = new IpAddressConfig { IpAddress = "192.168.1.1", SubnetMask = "255.255.255.0" };

        // Act
        adapterConfig.IpAddresses.Add(ipConfig);

        // Assert
        Assert.Single(adapterConfig.IpAddresses);
        Assert.Equal("192.168.1.1", adapterConfig.IpAddresses[0].IpAddress);
    }

    [Fact]
    public void AdapterConfiguration_AddDnsServer()
    {
        // Arrange
        var adapterConfig = new Models.AdapterConfiguration { AdapterName = "Ethernet" };

        // Act
        adapterConfig.DnsServers.Add("8.8.8.8");
        adapterConfig.DnsServers.Add("1.1.1.1");

        // Assert
        Assert.Equal(2, adapterConfig.DnsServers.Count);
        Assert.Contains("8.8.8.8", adapterConfig.DnsServers);
    }

    [Fact]
    public void NetworkConfiguration_ToString_FormatsCorrectly()
    {
        // Arrange & Act
        var config = new NetworkConfiguration("MyConfig");

        // Assert
        var str = config.ToString();
        Assert.Contains("MyConfig", str);
        Assert.Contains(DateTime.Now.Year.ToString(), str);
    }
}

public class MainViewModelTests
{
    [Fact]
    public void MainViewModel_AddIpAddress_AddsToCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act
        viewModel.AddIpAddress("192.168.1.1", "255.255.255.0");

        // Assert
        Assert.Single(viewModel.IpAddresses);
        Assert.Equal("192.168.1.1", viewModel.IpAddresses[0].IpAddress);
        Assert.Equal("255.255.255.0", viewModel.IpAddresses[0].SubnetMask);
    }

    [Fact]
    public void MainViewModel_RemoveIpAddress_RemovesFromCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddIpAddress("192.168.1.1", "255.255.255.0");
        viewModel.AddIpAddress("192.168.1.2", "255.255.255.0");

        // Act
        viewModel.RemoveIpAddress(0);

        // Assert
        Assert.Single(viewModel.IpAddresses);
        Assert.Equal("192.168.1.2", viewModel.IpAddresses[0].IpAddress);
        Assert.Equal("255.255.255.0", viewModel.IpAddresses[0].SubnetMask);
    }

    [Fact]
    public void MainViewModel_AddGateway_AddsToCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act
        viewModel.AddGateway("192.168.1.254");

        // Assert
        Assert.Single(viewModel.Gateways);
        Assert.Equal("192.168.1.254", viewModel.Gateways[0]);
    }

    [Fact]
    public void MainViewModel_RemoveGateway_RemovesFromCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddGateway("192.168.1.254");
        viewModel.AddGateway("10.0.0.1");

        // Act
        viewModel.RemoveGateway(0);

        // Assert
        Assert.Single(viewModel.Gateways);
        Assert.Equal("10.0.0.1", viewModel.Gateways[0]);
    }

    [Fact]
    public void MainViewModel_AddDnsServer_AddsToCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();

        // Act
        viewModel.AddDnsServer("8.8.8.8");

        // Assert
        Assert.Single(viewModel.DnsServersList);
        Assert.Equal("8.8.8.8", viewModel.DnsServersList[0]);
    }

    [Fact]
    public void MainViewModel_RemoveDnsServer_RemovesFromCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddDnsServer("8.8.8.8");
        viewModel.AddDnsServer("1.1.1.1");

        // Act
        viewModel.RemoveDnsServer(0);

        // Assert
        Assert.Single(viewModel.DnsServersList);
        Assert.Equal("1.1.1.1", viewModel.DnsServersList[0]);
    }

    [Fact]
    public void MainViewModel_SetAvailableAdapters_PopulatesCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        var adapters = new List<string> { "Ethernet", "WiFi", "VPN" };

        // Act
        viewModel.SetAvailableAdapters(adapters);

        // Assert
        Assert.Equal(3, viewModel.AvailableAdapters.Count);
        Assert.Contains("Ethernet", viewModel.AvailableAdapters);
        Assert.Contains("WiFi", viewModel.AvailableAdapters);
    }

    [Fact]
    public void MainViewModel_ClearConfigurationData_ClearsAllCollections()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddIpAddress("192.168.1.1", "255.255.255.0");
        viewModel.AddGateway("192.168.1.254");
        viewModel.AddDnsServer("8.8.8.8");

        // Act
        viewModel.ClearConfigurationData();

        // Assert
        Assert.Empty(viewModel.IpAddresses);
        Assert.Empty(viewModel.Gateways);
        Assert.Empty(viewModel.DnsServersList);
        Assert.Empty(viewModel.ConfigurationName);
    }

    [Fact]
    public void MainViewModel_UpdateIpAddress_UpdatesInCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddIpAddress("192.168.1.1", "255.255.255.0");

        // Act
        viewModel.UpdateIpAddress(0, "10.0.0.1", "255.0.0.0");

        // Assert
        Assert.Equal("10.0.0.1", viewModel.IpAddresses[0].IpAddress);
        Assert.Equal("255.0.0.0", viewModel.IpAddresses[0].SubnetMask);
    }

    [Fact]
    public void MainViewModel_UpdateGateway_UpdatesInCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddGateway("192.168.1.254");

        // Act
        viewModel.UpdateGateway(0, "10.0.0.1");

        // Assert
        Assert.Equal("10.0.0.1", viewModel.Gateways[0]);
    }

    [Fact]
    public void MainViewModel_UpdateDnsServer_UpdatesInCollection()
    {
        // Arrange
        var viewModel = new MainViewModel();
        viewModel.AddDnsServer("8.8.8.8");

        // Act
        viewModel.UpdateDnsServer(0, "1.1.1.1");

        // Assert
        Assert.Equal("1.1.1.1", viewModel.DnsServersList[0]);
    }
}
