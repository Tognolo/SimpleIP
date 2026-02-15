# SimpleIP - Network Configuration Manager

A C# .NET WinForms application for easily managing network configurations, allowing you to save and load dynamic (DHCP) or static configurations for one or more network adapters.

## ✨ Main Features

### 1. **Network Adapter Management**
- Display all available network adapters (Ethernet and WiFi) via **ComboBox**
- View the current configuration of each adapter
- Support for both DHCP and static configurations

### 2. **Advanced IP Configuration**
- **Custom IPAddressControl** for editing IP addresses
  - Interface similar to Windows (4 numeric fields with "." separator)
  - Automatic validation (range 0-255)
  - Intuitive navigation between fields
  
- **Multiple IP Addresses per Adapter**
  - Add secondary IP addresses
  - View all addresses in an editable list
  - Each address has IP + Subnet Mask pair
  - Remove unwanted addresses

### 3. **Gateway Configuration**
- Custom editor with byte validation (0-255)
- Support for custom gateway addresses

### 4. **DNS Configuration**
- Add custom DNS servers
- Support for automatic DHCP DNS
- Manage multiple DNS servers

### 5. **Save Configurations**
- Save complete configurations as JSON files
- Load saved configurations anytime
- View configuration history with date/time
- Delete unwanted configurations
- Support for multiple IP addresses per adapter

### 6. **Tray Icon (Quick Access)**
- Quick access to the last 10 configurations from the system tray
- Context menu for quick configuration loading
- Double-click the icon to open the application
- Balloon notifications when loading a configuration

## 📁 Project Structure

```
SimpleIP/
├── Models/
│   └── NetworkConfiguration.cs      # Data models for configurations
├── Services/
│   ├── NetworkAdapterService.cs     # Network adapter management
│   └── ConfigurationManager.cs      # Configuration save/load management
├── Controls/
│   ├── IPAddressControl.cs          # Custom control for IP (4 bytes)
│   └── IPAddressEntryControl.cs     # Control for IP+Subnet pair
├── Forms/
│   ├── MainForm.cs                  # Main form logic
│   ├── MainForm.Designer.cs         # Main form UI design
│   └── InputDialog.cs               # Custom input dialog
├── Program.cs                        # Application entry point
└── SimpleIP.csproj                  # Project configuration
```

## 🎮 How to Use

### View Current Adapter Configuration
1. Open the application
2. Select a network adapter from the **ComboBox**
3. The configuration details will be loaded automatically

### Configure Static IP with Multiple Addresses

#### Add an IP Address
1. Select the network adapter
2. Select the **"Static IP"** radio button
3. Click the **"+ Add IP"** button
4. A new IP Address control will appear
5. Enter the bytes of the IP address (separated by dots)
   - Each field accepts values 0-255
   - Automatic navigation between fields
6. Enter the Subnet Mask in the same way

#### Add Secondary IP Addresses
1. Repeat the "Add an IP Address" process
2. Each new address will be configured as secondary
3. Only the first address is considered primary

#### Edit an IP Address
1. Click on the address fields and modify the values
2. Validation is automatic
3. Click **"Apply Configuration"** to save

#### Remove an IP Address
1. Click the **"Remove"** button next to the address
2. The address will be removed from the list

### Configure Gateway
1. In the Gateway field, enter the gateway address
2. Use the same IP Address control
3. The field is optional

### Apply DHCP Configuration
1. Select the network adapter
2. Select the **"DHCP"** radio button
3. Click **"Apply Configuration"**
4. The application will request confirmation (administrator privileges required)

### Manage DNS
1. In the DNS section, click **"Add DNS"**
2. Enter the DNS server address
3. Repeat to add more DNS servers
4. Select **"Use DHCP for DNS"** for automatic DNS
5. Remove unwanted servers with **"Remove DNS"**

### Save a Configuration
1. Configure the desired adapters
2. Enter the configuration name in the **Configuration** field
3. Click **"New"** to create a new configuration
4. Click **"Save"** to save

### Load a Configuration
1. Select the configuration from the combo box
2. Click **"Load"**
3. Click **"Apply"** in the **Saved Configurations** tab
4. The application will request confirmation

### Use the Tray Icon
1. Right-click the icon in the system tray
2. Select a configuration from the menu
3. Confirm the application of the configuration
4. A bubble notification will indicate completion

## 🛠️ Technical Specifications

- **Language**: C# 14.0
- **Framework**: .NET 10 WinForms
- **Persistence**: JSON (saved in `%APPDATA%\SimpleIP\Configurations`)
- **Network Management**: System.Net.NetworkInformation
- **Configuration**: netsh (Windows)
- **Custom Controls**: IPAddressControl, IPAddressEntryControl

## 📋 Requirements

- Windows 10 or newer
- .NET 10 or newer
- Administrator privileges to modify network configurations

## ⚠️ Important Notes

- The application requires **administrator privileges** to modify network configurations
- Changes to network configurations are applied immediately
- Configuration files are saved in JSON format for easy modification
- It is recommended to backup configurations before modifying critical network settings
- Custom controls automatically validate entered data

## 🚀 Future Enhancements

Planned for future versions:
- Profile synchronization
- Automatic configuration backup
- Startup widget
- Advanced routing management
- IPv6 support
- REST API for automation
- Configuration export/import
- Change history

## 📄 License

This project is based on: https://github.com/Tognolo/SimpleIP

## 📞 Support

For issues and suggestions, please use GitHub Issues.
