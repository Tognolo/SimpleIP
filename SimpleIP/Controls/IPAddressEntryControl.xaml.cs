using System.Windows;
using System.Windows.Controls;

namespace SimpleIP.Controls;

public partial class IPAddressEntryControl : UserControl
{
    public event EventHandler? RemoveRequested;

    public static readonly DependencyProperty IpAddressProperty =
        DependencyProperty.Register("IpAddress", typeof(string), typeof(IPAddressEntryControl),
            new PropertyMetadata("", (d, e) =>
            {
                if (d is IPAddressEntryControl control)
                    control.IPControl.Value = (string)e.NewValue;
            }));

    public static readonly DependencyProperty SubnetMaskProperty =
        DependencyProperty.Register("SubnetMask", typeof(string), typeof(IPAddressEntryControl),
            new PropertyMetadata("", (d, e) =>
            {
                if (d is IPAddressEntryControl control)
                    control.SubnetControl.Value = (string)e.NewValue;
            }));

    public string IpAddress
    {
        get => (string)GetValue(IpAddressProperty);
        set => SetValue(IpAddressProperty, value);
    }

    public string SubnetMask
    {
        get => (string)GetValue(SubnetMaskProperty);
        set => SetValue(SubnetMaskProperty, value);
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
