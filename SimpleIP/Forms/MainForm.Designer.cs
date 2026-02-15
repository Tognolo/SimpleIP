namespace SimpleIP.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Main Layout
            var mainLayoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(10)
            };
            mainLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            mainLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Top Panel - Configuration Selection
            var topPanel = new Panel { Height = 60, Dock = DockStyle.Top };
            var topLayout = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = false };

            var lblConfig = new Label { Text = "Configurazione:", AutoSize = true, Margin = new Padding(5) };
            cmbConfigurations = new ComboBox { Width = 250, Margin = new Padding(5), DropDownStyle = ComboBoxStyle.DropDownList };
            btnLoadConfig = new Button { Text = "Carica", Width = 80, Margin = new Padding(5) };
            btnSaveConfig = new Button { Text = "Salva", Width = 80, Margin = new Padding(5) };
            btnDeleteConfig = new Button { Text = "Elimina", Width = 80, Margin = new Padding(5) };
            btnNewConfig = new Button { Text = "Nuova", Width = 80, Margin = new Padding(5) };

            topLayout.Controls.AddRange(new Control[] { lblConfig, cmbConfigurations, btnLoadConfig, btnSaveConfig, btnDeleteConfig, btnNewConfig });
            topPanel.Controls.Add(topLayout);
            mainLayoutPanel.Controls.Add(topPanel, 0, 0);

            // Main Content Panel
            var contentPanel = new TabControl { Dock = DockStyle.Fill, Margin = new Padding(5) };

            // Tab: Manage Adapters
            tabAdapters = new TabPage { Text = "Gestione Schede di Rete" };
            var adapterLayout = new SplitContainer
            {
                Dock = DockStyle.Fill,
                SplitterDistance = 200,
                Orientation = Orientation.Vertical
            };

            // Left: Adapter List
            lstAdapters = new ListBox { Dock = DockStyle.Fill };
            adapterLayout.Panel1.Controls.Add(lstAdapters);

            // Right: Adapter Details
            var detailsLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                Padding = new Padding(10)
            };

            detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // DHCP / Static Selection
            var dhcpLayout = new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink };
            rbDhcp = new RadioButton { Text = "DHCP", Checked = true, Margin = new Padding(5) };
            rbStatic = new RadioButton { Text = "IP Statico", Margin = new Padding(5) };
            dhcpLayout.Controls.AddRange(new Control[] { rbDhcp, rbStatic });
            detailsLayout.Controls.Add(dhcpLayout, 0, 0);

            // IP Configuration
            var ipLayout = new TableLayoutPanel { ColumnCount = 2, RowCount = 3, AutoSize = true };
            ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            ipLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            ipLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ipLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            ipLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            ipLayout.Controls.Add(new Label { Text = "Indirizzo IP:", AutoSize = true }, 0, 0);
            txtIpAddress = new TextBox { Width = 200 };
            ipLayout.Controls.Add(txtIpAddress, 1, 0);

            ipLayout.Controls.Add(new Label { Text = "Subnet Mask:", AutoSize = true }, 0, 1);
            txtSubnetMask = new TextBox { Width = 200 };
            ipLayout.Controls.Add(txtSubnetMask, 1, 1);

            ipLayout.Controls.Add(new Label { Text = "Gateway:", AutoSize = true }, 0, 2);
            txtGateway = new TextBox { Width = 200 };
            ipLayout.Controls.Add(txtGateway, 1, 2);

            detailsLayout.Controls.Add(ipLayout, 0, 1);

            // DNS Configuration
            var dnsLayout = new TableLayoutPanel { ColumnCount = 2, RowCount = 3, AutoSize = true, Dock = DockStyle.Fill };
            dnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            dnsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            dnsLayout.Controls.Add(new Label { Text = "DNS Servers:", AutoSize = true }, 0, 0);
            lstDns = new ListBox { Height = 80, Width = 300, Dock = DockStyle.Fill };
            dnsLayout.Controls.Add(lstDns, 1, 0);

            var dnsButtonLayout = new FlowLayoutPanel { AutoSize = true };
            btnAddDns = new Button { Text = "Aggiungi DNS", Width = 100 };
            btnRemoveDns = new Button { Text = "Rimuovi DNS", Width = 100 };
            cbDhcpDns = new CheckBox { Text = "Utilizza DHCP per DNS", AutoSize = true };
            dnsButtonLayout.Controls.AddRange(new Control[] { btnAddDns, btnRemoveDns, cbDhcpDns });
            dnsLayout.Controls.Add(dnsButtonLayout, 0, 1);
            dnsLayout.SetColumnSpan(dnsButtonLayout, 2);

            detailsLayout.Controls.Add(dnsLayout, 0, 2);

            // Apply Button
            btnApplySettings = new Button { Text = "Applica Configurazione", Height = 40, Dock = DockStyle.Fill };
            detailsLayout.Controls.Add(btnApplySettings, 0, 5);

            adapterLayout.Panel2.Controls.Add(detailsLayout);

            tabAdapters.Controls.Add(adapterLayout);
            contentPanel.TabPages.Add(tabAdapters);

            // Tab: Configurations
            var tabConfigs = new TabPage { Text = "Configurazioni Salvate" };
            var configLayout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(10) };
            configLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            configLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            configLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lstSavedConfigurations = new ListBox { Dock = DockStyle.Fill, SelectionMode = SelectionMode.MultiExtended };
            configLayout.Controls.Add(lstSavedConfigurations, 0, 0);

            var configButtonLayout = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Bottom };
            btnApplyConfiguration = new Button { Text = "Applica", Width = 100, Margin = new Padding(5) };
            btnViewConfiguration = new Button { Text = "Visualizza", Width = 100, Margin = new Padding(5) };
            configButtonLayout.Controls.AddRange(new Control[] { btnApplyConfiguration, btnViewConfiguration });
            configLayout.Controls.Add(configButtonLayout, 0, 1);

            tabConfigs.Controls.Add(configLayout);
            contentPanel.TabPages.Add(tabConfigs);

            mainLayoutPanel.Controls.Add(contentPanel, 0, 1);

            // Status Bar
            var statusPanel = new Panel { Height = 30, Dock = DockStyle.Bottom, BorderStyle = BorderStyle.FixedSingle };
            lblStatus = new Label { Text = "Pronto", Dock = DockStyle.Fill, Padding = new Padding(5) };
            statusPanel.Controls.Add(lblStatus);
            mainLayoutPanel.Controls.Add(statusPanel, 0, 2);

            this.Controls.Add(mainLayoutPanel);

            // Form Settings
            this.Text = "SimpleIP - Network Configuration Manager";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private ComboBox cmbConfigurations = null!;
        private Button btnLoadConfig = null!;
        private Button btnSaveConfig = null!;
        private Button btnDeleteConfig = null!;
        private Button btnNewConfig = null!;
        private TabPage tabAdapters = null!;
        private ListBox lstAdapters = null!;
        private RadioButton rbDhcp = null!;
        private RadioButton rbStatic = null!;
        private TextBox txtIpAddress = null!;
        private TextBox txtSubnetMask = null!;
        private TextBox txtGateway = null!;
        private ListBox lstDns = null!;
        private Button btnAddDns = null!;
        private Button btnRemoveDns = null!;
        private CheckBox cbDhcpDns = null!;
        private Button btnApplySettings = null!;
        private ListBox lstSavedConfigurations = null!;
        private Button btnApplyConfiguration = null!;
        private Button btnViewConfiguration = null!;
        private Label lblStatus = null!;
    }
}
