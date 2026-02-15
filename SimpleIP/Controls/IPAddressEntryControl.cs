namespace SimpleIP.Controls
{
    public partial class IPAddressEntryControl : UserControl
    {
        public event EventHandler? RemoveRequested;

        public IPAddressEntryControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Height = 30;
            this.Margin = new Padding(0, 5, 0, 5);
            this.AutoSize = false;

            var mainLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                Padding = new Padding(0)
            };

            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            // IP Address
            var lblIp = new Label { Text = "IP:", AutoSize = true, Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 0, 5, 0) };
            ipControl = new IPAddressControl { Margin = new Padding(0, 0, 10, 0) };
            mainLayout.Controls.Add(lblIp, 0, 0);
            mainLayout.Controls.Add(ipControl, 1, 0);

            // Subnet Mask
            var lblSubnet = new Label { Text = "Subnet:", AutoSize = true, Dock = DockStyle.Left, TextAlign = ContentAlignment.MiddleCenter, Margin = new Padding(0, 0, 5, 0) };
            subnetControl = new IPAddressControl { Margin = new Padding(0, 0, 10, 0) };
            mainLayout.Controls.Add(lblSubnet, 2, 0);
            mainLayout.Controls.Add(subnetControl, 3, 0);

            // Remove Button
            btnRemove = new Button
            {
                Text = "Rimuovi",
                Width = 70,
                Height = 24,
                Margin = new Padding(5, 0, 0, 0)
            };
            btnRemove.Click += (s, e) => RemoveRequested?.Invoke(this, EventArgs.Empty);
            mainLayout.Controls.Add(btnRemove, 4, 0);

            this.Controls.Add(mainLayout);
            this.ResumeLayout(false);
        }

        private IPAddressControl ipControl = null!;
        private IPAddressControl subnetControl = null!;
        private Button btnRemove = null!;

        public string IpAddress
        {
            get => ipControl.Value;
            set => ipControl.Value = value;
        }

        public string SubnetMask
        {
            get => subnetControl.Value;
            set => subnetControl.Value = value;
        }

        public bool IsValid => ipControl.IsValid && subnetControl.IsValid;
    }
}
