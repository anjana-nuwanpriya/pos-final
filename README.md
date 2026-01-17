# Hardware Shop POS - Management System
## .NET 8 WinForms + SQL Server

A comprehensive Point of Sale system for hardware shops with multi-store support, designed for LAN connectivity.

---

## 📋 Features

- **Dashboard** - Business overview with sales, receivables, payables, low stock alerts
- **Masters** - Suppliers, Customers, Items, Stores, Categories, Employees
- **Sales** - Retail Sales (POS), Wholesale Sales, Quotations, Sales Returns
- **Purchase** - Purchase Orders, Goods Received (GRN), Purchase Returns
- **Stock Management** - Opening Stock, Current Stock, Adjustments, Store Dispatch
- **Payments** - Customer Payments, Supplier Payments with allocation
- **Reports** - Daily Sales, Stock Report, Receivables Aging, Payables Aging
- **Keyboard Shortcuts** - F8 Save, F9 Delete, F12 Cancel, F2 Print, Esc Exit

---

## 🖥️ System Requirements

- **OS**: Windows 10/11
- **Visual Studio**: 2022 (version 17.8+)
- **.NET SDK**: 8.0 (download: https://dotnet.microsoft.com/download/dotnet/8.0)
- **SQL Server**: 2019 or later (Express edition is free)

---

## 🚀 SETUP GUIDE (Step by Step)

### STEP 1: Install SQL Server (on Server PC)

1. Download **SQL Server 2022 Express** from:
   https://www.microsoft.com/en-us/sql-server/sql-server-downloads

2. Run installer and choose **Basic** installation

3. After installation, note down the **Server Name** (usually `YOURPC\SQLEXPRESS`)

4. Install **SQL Server Management Studio (SSMS)**:
   https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms

### STEP 2: Create the Database

1. Open **SQL Server Management Studio (SSMS)**

2. Connect to your SQL Server instance

3. Click **New Query**

4. Open the file `Database/CreateDatabase.sql` from this project

5. Copy all contents and paste into SSMS

6. Click **Execute** (F5)

7. You should see "Database schema created successfully!"

### STEP 3: Configure SQL Server for LAN Access

**On the Server PC:**

1. Open **SQL Server Configuration Manager**

2. Expand **SQL Server Network Configuration**

3. Click **Protocols for SQLEXPRESS** (or your instance name)

4. Enable **TCP/IP**:
   - Right-click TCP/IP → Enable
   - Double-click TCP/IP → IP Addresses tab
   - Scroll to **IPAll** section
   - Set **TCP Port** = `1433`
   - Clear **TCP Dynamic Ports** (leave empty)

5. Restart SQL Server service:
   - Go to SQL Server Services
   - Right-click SQL Server (SQLEXPRESS) → Restart

6. **Open Firewall Port**:
   - Open Windows Firewall
   - Advanced Settings → Inbound Rules → New Rule
   - Port → TCP → 1433 → Allow → Name: "SQL Server"

### STEP 4: Find Your Server IP Address

1. On Server PC, open Command Prompt

2. Type: `ipconfig`

3. Note the **IPv4 Address** (e.g., `192.168.1.100`)

### STEP 5: Open Project in Visual Studio

1. Extract the downloaded ZIP file

2. Double-click `HardwareShopPOS.sln`

3. Visual Studio will restore NuGet packages automatically

4. Wait for package restore to complete

### STEP 6: Configure Connection String

1. Open `appsettings.json` in the project

2. Update the connection string:

**For Server PC (local):**
```json
"DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=HardwareShopDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

**For Client PC (over LAN):**
```json
"DefaultConnection": "Server=192.168.1.100;Database=HardwareShopDB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;"
```

Replace `192.168.1.100` with your server's actual IP address.

### STEP 7: Create SQL Server Login (for LAN access)

If using SQL Server Authentication (for client PCs):

1. In SSMS, expand **Security** → **Logins**

2. Right-click → **New Login**

3. Login name: `posuser` (or any name)

4. Select **SQL Server authentication**

5. Enter a password

6. Uncheck "Enforce password policy" (optional)

7. Default database: `HardwareShopDB`

8. Go to **User Mapping**:
   - Check `HardwareShopDB`
   - Check `db_owner` role

9. Click OK

### STEP 8: Run the Application

1. Press **F5** in Visual Studio to run

2. At login screen:
   - Click **Connection Settings** if needed
   - Test the connection

3. Login credentials (default):
   - Username: `admin`
   - Password: `admin123`

---

## 📁 Project Structure

```
HardwareShopPOS/
├── Database/
│   └── CreateDatabase.sql      # SQL Server schema
├── Forms/
│   ├── LoginForm.cs            # Login screen
│   ├── MainForm.cs             # Main window with sidebar
│   ├── DashboardControl.cs     # Dashboard panel
│   ├── ConnectionSettingsForm.cs
│   ├── PlaceholderForms.cs     # Stub forms for expansion
│   ├── Masters/                # Master forms
│   ├── Sales/
│   │   └── RetailSalesForm.cs  # Main POS screen
│   ├── Purchase/
│   ├── Stock/
│   ├── Payments/
│   └── Reports/
├── Models/
│   └── Models.cs               # All data models
├── Services/
│   ├── DatabaseService.cs      # Database operations
│   └── AppSettings.cs          # Configuration
├── Program.cs                  # Entry point
├── appsettings.json           # Configuration file
└── HardwareShopPOS.sln        # Solution file
```

---

## ✏️ Editing Designer Files in Visual Studio

### To Edit Form Design:

1. In **Solution Explorer**, find the form (e.g., `RetailSalesForm.cs`)

2. Double-click to open code OR

3. Right-click → **View Designer** (Shift+F7) to open visual designer

4. Use **Toolbox** (View → Toolbox) to drag controls

5. Use **Properties** window (F4) to modify properties

### Designer Files Explained:

- `FormName.cs` - Your code (event handlers, logic)
- `FormName.Designer.cs` - Auto-generated designer code

⚠️ **Don't manually edit Designer.cs** - use the visual designer instead!

---

## ⌨️ Keyboard Shortcuts

| Key | Action |
|-----|--------|
| Esc | Exit current form |
| F2 | Print invoice |
| F8 | Save invoice |
| F9 | Delete selected item |
| F12 | Cancel / New invoice |
| F1 | Open Retail Sales (global) |
| F5 | Return to Dashboard (global) |

---

## 🔧 Customization

### Change Company Name:
Edit `appsettings.json`:
```json
"CompanyName": "Your Hardware Shop",
"CompanyAddress": "Your Address",
"CompanyPhone": "+94 XX XXX XXXX"
```

### Change Invoice Prefixes:
```json
"RetailInvoicePrefix": "RET",
"WholesaleInvoicePrefix": "WHS"
```

### Change Currency:
```json
"CurrencySymbol": "Rs."
```

---

## 🔌 LAN Setup Summary

| PC | Role | Connection String |
|----|------|-------------------|
| PC 1 | Server (SQL Server installed) | `Server=localhost\SQLEXPRESS;...Trusted_Connection=True` |
| PC 2 | Client | `Server=192.168.1.100;...User Id=posuser;Password=xxx` |

Both PCs must be on the **same network** (same router/switch).

---

## ❓ Troubleshooting

### "Cannot connect to database"
- Check SQL Server is running
- Verify firewall allows port 1433
- Check connection string IP address
- Ensure SQL Server allows remote connections

### "Login failed for user"
- Verify username/password
- Check SQL Server authentication mode is "Mixed"
- Ensure user has access to HardwareShopDB

### "Designer won't load"
- Build project first (Ctrl+Shift+B)
- Check Error List for issues
- Close and reopen the form

### "Network path not found"
- Ping server IP from client PC
- Check both PCs are on same network
- Verify firewall settings

---

## 📝 Default Login

- **Username:** `admin`
- **Password:** `admin123`

---

## 📜 License

Free for personal and commercial use.

---

## 📞 Support

This is a starter template. Expand the placeholder forms as needed for your business requirements.
