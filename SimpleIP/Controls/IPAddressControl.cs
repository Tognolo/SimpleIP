namespace SimpleIP.Controls
{
    /// <summary>
    /// Controllo personalizzato per l'editing di indirizzi IP (4 byte)
    /// Similmente all'editor di Windows per indirizzi IP
    /// </summary>
    public partial class IPAddressControl : UserControl
    {
        private TextBox[] _textBoxes = new TextBox[4];
        private bool _isChanging = false;

        public event EventHandler? ValueChanged;

        public IPAddressControl()
        {
            InitializeComponent();
            SetupTextBoxes();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Size = new Size(160, 24);
            this.AutoSize = false;

            var mainPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false
            };

            for (int i = 0; i < 4; i++)
            {
                if (i > 0)
                {
                    var separator = new Label
                    {
                        Text = ".",
                        AutoSize = true,
                        Width = 10,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    mainPanel.Controls.Add(separator);
                }

                _textBoxes[i] = new TextBox
                {
                    Width = 35,
                    Height = 20,
                    TextAlign = HorizontalAlignment.Center,
                    MaxLength = 3,
                    Tag = i
                };
                _textBoxes[i].TextChanged += TextBox_TextChanged;
                _textBoxes[i].KeyDown += TextBox_KeyDown;
                _textBoxes[i].KeyPress += TextBox_KeyPress;

                mainPanel.Controls.Add(_textBoxes[i]);
            }

            this.Controls.Add(mainPanel);
            this.ResumeLayout(false);
        }

        private void SetupTextBoxes()
        {
            foreach (var tb in _textBoxes)
            {
                if (tb != null)
                {
                    tb.TextChanged += TextBox_TextChanged;
                    tb.KeyDown += TextBox_KeyDown;
                    tb.KeyPress += TextBox_KeyPress;
                }
            }
        }

        private void TextBox_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '\b' && e.KeyChar != '\t')
            {
                e.Handled = true;
            }
        }

        private void TextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (sender is not TextBox tb || tb.Tag is not int index)
                return;

            if (e.KeyCode == Keys.Right && index < 3 && tb.SelectionStart == tb.Text.Length)
            {
                _textBoxes[index + 1].Focus();
                e.Handled = true;
            }
            else if (e.KeyCode == Keys.Left && index > 0 && tb.SelectionStart == 0)
            {
                _textBoxes[index - 1].Focus();
                e.Handled = true;
            }
        }

        private void TextBox_TextChanged(object? sender, EventArgs e)
        {
            if (_isChanging) return;

            if (sender is not TextBox tb || tb.Tag is not int index)
                return;

            if (string.IsNullOrEmpty(tb.Text))
                return;

            // Valida e limita il valore a 0-255
            if (int.TryParse(tb.Text, out int value))
            {
                if (value > 255)
                {
                    _isChanging = true;
                    tb.Text = "255";
                    _isChanging = false;
                }
                else if (value >= 0)
                {
                    // Auto-move to next field if user enters 3 digits or valid complete number
                    if (tb.Text.Length == 3 && index < 3)
                    {
                        _textBoxes[index + 1].Focus();
                    }
                }
            }

            ValueChanged?.Invoke(this, EventArgs.Empty);
        }

        public string Value
        {
            get
            {
                var parts = new List<string>();
                foreach (var tb in _textBoxes)
                {
                    if (string.IsNullOrWhiteSpace(tb.Text))
                    {
                        return string.Empty;
                    }
                    parts.Add(tb.Text);
                }
                return string.Join(".", parts);
            }
            set
            {
                _isChanging = true;
                try
                {
                    if (string.IsNullOrWhiteSpace(value))
                    {
                        foreach (var tb in _textBoxes)
                        {
                            tb.Clear();
                        }
                    }
                    else
                    {
                        var parts = value.Split('.');
                        for (int i = 0; i < 4 && i < parts.Length; i++)
                        {
                            if (int.TryParse(parts[i], out int num) && num >= 0 && num <= 255)
                            {
                                _textBoxes[i].Text = num.ToString();
                            }
                            else
                            {
                                _textBoxes[i].Clear();
                            }
                        }
                    }
                }
                finally
                {
                    _isChanging = false;
                }
            }
        }

        public bool IsValid
        {
            get
            {
                return _textBoxes.All(tb => !string.IsNullOrWhiteSpace(tb.Text) && int.TryParse(tb.Text, out int num) && num >= 0 && num <= 255);
            }
        }

        public override string ToString()
        {
            return Value;
        }
    }
}
