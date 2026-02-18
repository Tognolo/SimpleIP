using System.Net.NetworkInformation;

namespace SimpleIP.Extensions;

public class NetworkInterfaceWrapper(NetworkInterface networkInterface)
{
    public NetworkInterface NetworkInterface { get; } = networkInterface ?? throw new ArgumentNullException(nameof(networkInterface));

    public bool EnabledInterface => NetworkInterface.OperationalStatus == OperationalStatus.Up;

    public string Name => NetworkInterface.Name;

    public string Id => NetworkInterface.Id;

    public override string ToString() => Name;
}