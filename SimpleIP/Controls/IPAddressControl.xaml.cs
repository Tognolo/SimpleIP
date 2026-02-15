using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SimpleIP.Controls;

public partial class IPAddressControl : UserControl
{
    private bool _isChanging = false;

    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register("Value", typeof(string), typeof(IPAddressControl),
            new PropertyMetadata("", ValueChanged));

    public event EventHandler? ValuePropertyChanged;

    public string Value
    {
        get => (string)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    public bool IsValid
    {
        get
        {
            return int.TryParse(TB0.Text, out var n0) && n0 >= 0 && n0 <= 255 &&
                   int.TryParse(TB1.Text, out var n1) && n1 >= 0 && n1 <= 255 &&
                   int.TryParse(TB2.Text, out var n2) && n2 >= 0 && n2 <= 255 &&
                   int.TryParse(TB3.Text, out var n3) && n3 >= 0 && n3 <= 255;
        }
    }

    public IPAddressControl()
    {
        InitializeComponent();
        AttachEventHandlers();
    }

    private void AttachEventHandlers()
    {
        TB0.TextChanged += TextBox_TextChanged;
        TB0.KeyDown += (s, e) => TextBox_KeyDown(TB0, 0, e);
        TB0.PreviewTextInput += TextBox_PreviewTextInput;

        TB1.TextChanged += TextBox_TextChanged;
        TB1.KeyDown += (s, e) => TextBox_KeyDown(TB1, 1, e);
        TB1.PreviewTextInput += TextBox_PreviewTextInput;

        TB2.TextChanged += TextBox_TextChanged;
        TB2.KeyDown += (s, e) => TextBox_KeyDown(TB2, 2, e);
        TB2.PreviewTextInput += TextBox_PreviewTextInput;

        TB3.TextChanged += TextBox_TextChanged;
        TB3.KeyDown += (s, e) => TextBox_KeyDown(TB3, 3, e);
        TB3.PreviewTextInput += TextBox_PreviewTextInput;
    }

    private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
    {
        e.Handled = !int.TryParse(e.Text, out _);
    }

    private void TextBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_isChanging || sender is not TextBox tb) return;

        if (string.IsNullOrEmpty(tb.Text)) return;

        if (int.TryParse(tb.Text, out int value))
        {
            if (value > 255)
            {
                _isChanging = true;
                tb.Text = "255";
                _isChanging = false;
            }
            else if (tb.Text.Length == 3)
            {
                FocusNextTextBox(tb);
            }
        }

        UpdateValue();
    }

    private void TextBox_KeyDown(TextBox currentBox, int index, KeyEventArgs e)
    {
        if (e.Key == Key.Right && currentBox.SelectionStart == currentBox.Text.Length)
        {
            FocusNextTextBox(currentBox);
            e.Handled = true;
        }
        else if (e.Key == Key.Left && currentBox.SelectionStart == 0)
        {
            FocusPreviousTextBox(currentBox);
            e.Handled = true;
        }
    }

    private void FocusNextTextBox(TextBox current)
    {
        if (current == TB0) TB1.Focus();
        else if (current == TB1) TB2.Focus();
        else if (current == TB2) TB3.Focus();
    }

    private void FocusPreviousTextBox(TextBox current)
    {
        if (current == TB1) TB0.Focus();
        else if (current == TB2) TB1.Focus();
        else if (current == TB3) TB2.Focus();
    }

    private void UpdateValue()
    {
        _isChanging = true;
        Value = $"{TB0.Text}.{TB1.Text}.{TB2.Text}.{TB3.Text}";
        _isChanging = false;
        ValuePropertyChanged?.Invoke(this, EventArgs.Empty);
    }

    private static void ValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not IPAddressControl control || control._isChanging) return;

        control._isChanging = true;
        var value = (string)e.NewValue;

        if (string.IsNullOrWhiteSpace(value))
        {
            control.TB0.Clear();
            control.TB1.Clear();
            control.TB2.Clear();
            control.TB3.Clear();
        }
        else
        {
            var parts = value.Split('.');
            control.TB0.Text = (parts.Length > 0 && int.TryParse(parts[0], out var n0) && n0 >= 0 && n0 <= 255) ? n0.ToString() : "";
            control.TB1.Text = (parts.Length > 1 && int.TryParse(parts[1], out var n1) && n1 >= 0 && n1 <= 255) ? n1.ToString() : "";
            control.TB2.Text = (parts.Length > 2 && int.TryParse(parts[2], out var n2) && n2 >= 0 && n2 <= 255) ? n2.ToString() : "";
            control.TB3.Text = (parts.Length > 3 && int.TryParse(parts[3], out var n3) && n3 >= 0 && n3 <= 255) ? n3.ToString() : "";
        }

        control._isChanging = false;
    }
}
