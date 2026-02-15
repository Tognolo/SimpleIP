using System.Windows;
using System.Windows.Controls;

namespace SimpleIP.Controls;

public partial class IPAddressEntryControl : UserControl
{
    public event EventHandler? RemoveRequested;

    public string IpAddress
    {
        get => IPControl.Value;
        set => IPControl.Value = value;
    }

    public string SubnetMask
    {
        get => SubnetControl.Value;
        set => SubnetControl.Value = value;
    }

    public bool IsValid => IPControl.IsValid && SubnetControl.IsValid;

    public IPAddressEntryControl()
    {
        InitializeComponent();
    }

    private void BtnRemove_Click(object sender, RoutedEventArgs e)
    {
        RemoveRequested?.Invoke(this, EventArgs.Empty);
    }
}
