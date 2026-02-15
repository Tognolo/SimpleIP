using SimpleIP.Models;
using SimpleIP.Services;
using System.Net.NetworkInformation;
using System.Text;

namespace SimpleIP.Forms
{
    public partial class MainForm : Form
    {
        private readonly ConfigurationManager _configManager;
        private List<NetworkInterface> _networkAdapters = new();
        private NetworkInterface? _selectedAdapter;
        private NetworkConfiguration? _currentConfiguration;
        private NotifyIcon? _trayIcon;
        private ContextMenuStrip? _trayMenu;

        public MainForm()
        {
            InitializeComponent();
            _configManager = new ConfigurationManager();
            AttachEventHandlers();
            SetupTrayIcon();
            LoadNetworkAdapters();
            RefreshConfigurations();
        }

        private void AttachEventHandlers()
        {
            lstAdapters.SelectedIndexChanged += LstAdapters_SelectedIndexChanged;
            rbDhcp.CheckedChanged += RbDhcp_CheckedChanged;
            rbStatic.CheckedChanged += RbStatic_CheckedChanged;
            btnApplySettings.Click += BtnApplySettings_Click;
            btnAddDns.Click += BtnAddDns_Click;
            btnRemoveDns.Click += BtnRemoveDns_Click;
            btnNewConfig.Click += BtnNewConfig_Click;
            btnSaveConfig.Click += BtnSaveConfig_Click;
            btnLoadConfig.Click += BtnLoadConfig_Click;
            btnDeleteConfig.Click += BtnDeleteConfig_Click;
            cmbConfigurations.SelectedIndexChanged += CmbConfigurations_SelectedIndexChanged;
            lstSavedConfigurations.SelectedIndexChanged += LstSavedConfigurations_SelectedIndexChanged;
            btnApplyConfiguration.Click += BtnApplyConfiguration_Click;
            btnViewConfiguration.Click += BtnViewConfiguration_Click;
        }

        private void SetupTrayIcon()
        {
            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = SystemIcons.Application;
            _trayIcon.Text = "SimpleIP - Network Configuration Manager";
            _trayIcon.Visible = true;

            _trayMenu = new ContextMenuStrip();
            var menuShowForm = new ToolStripMenuItem("Mostra", null, (s, e) => ShowMainWindow());
            var menuSeparator1 = new ToolStripSeparator();
            var menuLoadConfig = new ToolStripMenuItem("Carica Configurazione", null, CreateConfigurationMenuItems());
            var menuSeparator2 = new ToolStripSeparator();
            var menuExit = new ToolStripMenuItem("Esci", null, (s, e) => Application.Exit());

            _trayMenu.Items.AddRange(new ToolStripItem[] { menuShowForm, menuSeparator1, menuLoadConfig, menuSeparator2, menuExit });
            _trayIcon.ContextMenuStrip = _trayMenu;
            _trayIcon.DoubleClick += (s, e) => ShowMainWindow();
        }

        private ToolStripItem[] CreateConfigurationMenuItems()
        {
            var configurations = _configManager.GetAllConfigurations();
            var items = new List<ToolStripItem>();

            if (configurations.Count == 0)
            {
                items.Add(new ToolStripMenuItem("(Nessuna configurazione disponibile)", null, (s, e) => { }));
            }
            else
            {
                foreach (var config in configurations.Take(10)) // Limit to 10 recent
                {
                    var item = new ToolStripMenuItem(config.Name, null, (s, e) => ApplyConfigurationQuick(config));
                    items.Add(item);
                }

                if (configurations.Count > 10)
                {
                    items.Add(new ToolStripSeparator());
                    items.Add(new ToolStripMenuItem("Altre configurazioni...", null, (s, e) => ShowMainWindow()));
                }
            }

            return items.ToArray();
        }

        private void ShowMainWindow()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
        }

        private void ApplyConfigurationQuick(NetworkConfiguration config)
        {
            var result = MessageBox.Show(
                $"Applicare la configurazione '{config.Name}'? Questa operazione richiede privilegi amministrativi.",
                "Conferma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ApplyConfiguration(config);
                _trayIcon?.ShowBalloonTip(3000, "SimpleIP", $"Configurazione '{config.Name}' applicata", ToolTipIcon.Info);
            }
        }

        private void LoadNetworkAdapters()
        {
            lstAdapters.Items.Clear();
            _networkAdapters = NetworkAdapterService.GetNetworkAdapters();

            foreach (var adapter in _networkAdapters)
            {
                lstAdapters.Items.Add(adapter.Name);
            }

            if (lstAdapters.Items.Count > 0)
            {
                lstAdapters.SelectedIndex = 0;
            }
        }

        private void LstAdapters_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstAdapters.SelectedIndex >= 0)
            {
                _selectedAdapter = _networkAdapters[lstAdapters.SelectedIndex];
                LoadAdapterConfiguration();
            }
        }

        private void LoadAdapterConfiguration()
        {
            if (_selectedAdapter == null) return;

            var ipProperties = _selectedAdapter.GetIPProperties();
            var ipv4Config = ipProperties.GetIPv4Properties();

            // Check if DHCP or Static
            bool isDhcp = ipProperties.GetIPv4Properties().IsDhcpEnabled;
            rbDhcp.Checked = isDhcp;
            rbStatic.Checked = !isDhcp;

            UpdateUIForNetworkMode(isDhcp);

            // Load IP addresses
            if (ipProperties.UnicastAddresses.Count > 0)
            {
                var address = ipProperties.UnicastAddresses[0];
                txtIpAddress.Text = address.Address.ToString();
                txtSubnetMask.Text = address.IPv4Mask?.ToString() ?? "";
            }
            else
            {
                txtIpAddress.Clear();
                txtSubnetMask.Clear();
            }

            // Load Gateway
            if (ipProperties.GatewayAddresses.Count > 0)
            {
                txtGateway.Text = ipProperties.GatewayAddresses[0].Address.ToString();
            }
            else
            {
                txtGateway.Clear();
            }

            // Load DNS
            lstDns.Items.Clear();
            cbDhcpDns.Checked = ipProperties.GetIPv4Properties().IsDhcpEnabled;
            foreach (var dns in ipProperties.DnsAddresses)
            {
                lstDns.Items.Add(dns.ToString());
            }

            lblStatus.Text = $"Adapter selezionato: {_selectedAdapter.Name}";
        }

        private void UpdateUIForNetworkMode(bool isDhcp)
        {
            txtIpAddress.Enabled = !isDhcp;
            txtSubnetMask.Enabled = !isDhcp;
            txtGateway.Enabled = !isDhcp;
        }

        private void RbDhcp_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbDhcp.Checked)
            {
                UpdateUIForNetworkMode(true);
            }
        }

        private void RbStatic_CheckedChanged(object? sender, EventArgs e)
        {
            if (rbStatic.Checked)
            {
                UpdateUIForNetworkMode(false);
            }
        }

        private void BtnApplySettings_Click(object? sender, EventArgs e)
        {
            if (_selectedAdapter == null)
            {
                MessageBox.Show("Selezionare una scheda di rete", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (rbStatic.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtIpAddress.Text) || string.IsNullOrWhiteSpace(txtSubnetMask.Text))
                {
                    MessageBox.Show("Inserire indirizzo IP e Subnet Mask", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show(
                    "Questa operazione richiede privilegi amministrativi. Continuare?",
                    "Conferma",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (NetworkAdapterService.SetIpAddressStatic(
                        _selectedAdapter.Name,
                        txtIpAddress.Text,
                        txtSubnetMask.Text,
                        txtGateway.Text))
                    {
                        lblStatus.Text = "Configurazione IP statica applicata con successo";
                        LoadAdapterConfiguration();
                    }
                }
            }
            else if (rbDhcp.Checked)
            {
                var result = MessageBox.Show(
                    "Passare a DHCP? Questa operazione richiede privilegi amministrativi.",
                    "Conferma",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    if (NetworkAdapterService.SetIpAddressDhcp(_selectedAdapter.Name))
                    {
                        lblStatus.Text = "Configurazione DHCP applicata con successo";
                        LoadAdapterConfiguration();
                    }
                }
            }
        }

        private void BtnAddDns_Click(object? sender, EventArgs e)
        {
            using (var form = new InputDialog("Inserisci indirizzo DNS", "Nuovo DNS:"))
            {
                if (form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(form.InputValue))
                {
                    lstDns.Items.Add(form.InputValue);
                }
            }
        }

        private void BtnRemoveDns_Click(object? sender, EventArgs e)
        {
            if (lstDns.SelectedIndex >= 0)
            {
                lstDns.Items.RemoveAt(lstDns.SelectedIndex);
            }
        }

        private void BtnNewConfig_Click(object? sender, EventArgs e)
        {
            _currentConfiguration = new NetworkConfiguration();
            using (var form = new InputDialog("Nuova Configurazione", "Nome configurazione:"))
            {
                if (form.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(form.InputValue))
                {
                    _currentConfiguration.Name = form.InputValue;
                    cmbConfigurations.Text = _currentConfiguration.Name;
                }
            }
        }

        private void BtnSaveConfig_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbConfigurations.Text))
            {
                MessageBox.Show("Inserire il nome della configurazione", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentConfiguration == null)
            {
                _currentConfiguration = new NetworkConfiguration(cmbConfigurations.Text);
            }

            _currentConfiguration.Name = cmbConfigurations.Text;
            _currentConfiguration.AdapterConfigurations.Clear();

            foreach (var adapter in _networkAdapters)
            {
                var adapterConfig = new AdapterConfiguration
                {
                    AdapterName = adapter.Name,
                    InterfaceIndex = adapter.GetIPProperties().GetIPv4Properties().Index.ToString()
                };

                if (_selectedAdapter?.Name == adapter.Name && rbStatic.Checked)
                {
                    adapterConfig.IsDhcp = false;
                    if (!string.IsNullOrWhiteSpace(txtIpAddress.Text) && !string.IsNullOrWhiteSpace(txtSubnetMask.Text))
                    {
                        adapterConfig.IpAddresses.Add(new IpAddressConfig
                        {
                            IpAddress = txtIpAddress.Text,
                            SubnetMask = txtSubnetMask.Text
                        });
                    }
                    if (!string.IsNullOrWhiteSpace(txtGateway.Text))
                    {
                        adapterConfig.Gateway = txtGateway.Text;
                    }
                }
                else
                {
                    adapterConfig.IsDhcp = true;
                }

                adapterConfig.DhcpDns = cbDhcpDns.Checked;
                foreach (var dns in lstDns.Items)
                {
                    adapterConfig.DnsServers.Add(dns.ToString() ?? "");
                }

                _currentConfiguration.AdapterConfigurations.Add(adapterConfig);
            }

            if (_configManager.SaveConfiguration(_currentConfiguration))
            {
                lblStatus.Text = "Configurazione salvata con successo";
                RefreshConfigurations();
            }
        }

        private void BtnLoadConfig_Click(object? sender, EventArgs e)
        {
            if (cmbConfigurations.SelectedIndex < 0)
            {
                MessageBox.Show("Selezionare una configurazione da caricare", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var configName = cmbConfigurations.Text;
            _currentConfiguration = _configManager.LoadConfiguration(configName);

            if (_currentConfiguration != null)
            {
                lblStatus.Text = $"Configurazione caricata: {configName}";
                DisplayConfigurationDetails(_currentConfiguration);
            }
        }

        private void BtnDeleteConfig_Click(object? sender, EventArgs e)
        {
            if (cmbConfigurations.SelectedIndex < 0)
            {
                MessageBox.Show("Selezionare una configurazione da eliminare", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Eliminare la configurazione '{cmbConfigurations.Text}'?",
                "Conferma eliminazione",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (_configManager.DeleteConfiguration(cmbConfigurations.Text))
                {
                    lblStatus.Text = "Configurazione eliminata";
                    RefreshConfigurations();
                }
            }
        }

        private void CmbConfigurations_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbConfigurations.SelectedIndex >= 0)
            {
                var configName = cmbConfigurations.Text;
                _currentConfiguration = _configManager.LoadConfiguration(configName);
            }
        }

        private void RefreshConfigurations()
        {
            var configurations = _configManager.GetAllConfigurations();
            cmbConfigurations.Items.Clear();
            lstSavedConfigurations.Items.Clear();

            foreach (var config in configurations)
            {
                cmbConfigurations.Items.Add(config.Name);
                lstSavedConfigurations.Items.Add($"{config.Name} ({config.CreatedDate:dd/MM/yyyy HH:mm})");
            }
        }

        private void LstSavedConfigurations_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstSavedConfigurations.SelectedIndex >= 0)
            {
                var configurations = _configManager.GetAllConfigurations();
                if (lstSavedConfigurations.SelectedIndex < configurations.Count)
                {
                    _currentConfiguration = configurations[lstSavedConfigurations.SelectedIndex];
                }
            }
        }

        private void BtnApplyConfiguration_Click(object? sender, EventArgs e)
        {
            if (_currentConfiguration == null)
            {
                MessageBox.Show("Selezionare una configurazione da applicare", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Applicare la configurazione '{_currentConfiguration.Name}'? Questa operazione richiede privilegi amministrativi.",
                "Conferma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                ApplyConfiguration(_currentConfiguration);
            }
        }

        private void BtnViewConfiguration_Click(object? sender, EventArgs e)
        {
            if (_currentConfiguration == null)
            {
                MessageBox.Show("Selezionare una configurazione da visualizzare", "Avviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DisplayConfigurationDetails(_currentConfiguration);
        }

        private void DisplayConfigurationDetails(NetworkConfiguration config)
        {
            var details = new StringBuilder();
            details.AppendLine($"Configurazione: {config.Name}");
            details.AppendLine($"Creata: {config.CreatedDate:dd/MM/yyyy HH:mm:ss}");
            details.AppendLine();

            foreach (var adapter in config.AdapterConfigurations)
            {
                details.AppendLine($"Adapter: {adapter.AdapterName}");
                details.AppendLine($"Modalità: {(adapter.IsDhcp ? "DHCP" : "Statico")}");

                if (adapter.IpAddresses.Count > 0)
                {
                    foreach (var ip in adapter.IpAddresses)
                    {
                        details.AppendLine($"  IP: {ip.IpAddress}/{ip.SubnetMask}");
                    }
                }

                if (!string.IsNullOrEmpty(adapter.Gateway))
                {
                    details.AppendLine($"  Gateway: {adapter.Gateway}");
                }

                if (adapter.DnsServers.Count > 0)
                {
                    details.AppendLine($"  DNS: {string.Join(", ", adapter.DnsServers)}");
                }

                details.AppendLine();
            }

            MessageBox.Show(details.ToString(), "Dettagli Configurazione", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ApplyConfiguration(NetworkConfiguration config)
        {
            foreach (var adapterConfig in config.AdapterConfigurations)
            {
                try
                {
                    if (adapterConfig.IsDhcp)
                    {
                        NetworkAdapterService.SetIpAddressDhcp(adapterConfig.AdapterName);
                    }
                    else if (adapterConfig.IpAddresses.Count > 0)
                    {
                        var ipConfig = adapterConfig.IpAddresses[0];
                        NetworkAdapterService.SetIpAddressStatic(
                            adapterConfig.AdapterName,
                            ipConfig.IpAddress,
                            ipConfig.SubnetMask,
                            adapterConfig.Gateway);
                    }

                    if (adapterConfig.DnsServers.Count > 0)
                    {
                        NetworkAdapterService.SetDnsServers(adapterConfig.AdapterName, adapterConfig.DnsServers, adapterConfig.DhcpDns);
                    }
                }
                catch (Exception ex)
                {
                    lblStatus.Text = $"Errore nell'applicazione: {ex.Message}";
                }
            }

            lblStatus.Text = $"Configurazione '{config.Name}' applicata con successo";
            LoadNetworkAdapters();
        }
    }
}
