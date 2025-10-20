using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public class ServiceRegistry
    {
        public CustomerServiceImpl CustomerService { get; }
        public EmployeeServiceImpl EmployeeService { get; }
        public SalesServiceImpl SalesService { get; }
        public InventoryServiceImpl InventoryService { get; }
        public PurchaseServiceImpl PurchaseService { get; }
        public PharmacyShelvesServiceImpl PharmacyShelvesService { get; }

        public ServiceRegistry(Utilities.IUserInteractor interactor, Utilities.ILogger logger = null)
        {
            if (logger == null) logger = Utilities.Logger;
            CustomerService = new CustomerServiceImpl(interactor, logger);
            EmployeeService = new EmployeeServiceImpl(interactor, logger);
            SalesService = new SalesServiceImpl(interactor, logger);
            InventoryService = new InventoryServiceImpl(interactor, logger);
            PurchaseService = new PurchaseServiceImpl(interactor, logger);
            PharmacyShelvesService = new PharmacyShelvesServiceImpl(interactor, logger);
        }

        // --- Customer service ---
        public class CustomerServiceImpl
        {
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;
            public CustomerServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            public void AddCustomerInteractive(Owner owner, Employee emp)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Customer ---");
                    string name = _io.ReadString("Customer Name (or 'back' to cancel)");
                    if (string.Equals(name, "back", StringComparison.OrdinalIgnoreCase)) return;
                    string phone = _io.ReadString("Phone");
                    var c = new Customer { Name = name, Phone = phone, EmployeeID = emp?.Id ?? 0 };
                    _io.WriteLine("Save? (y/n): ");
                    var ans = _io.ReadString("", true);
                    if (ans?.Trim().ToLower() == "y") { owner.AddCustomer(c); _log.Info("Customer saved."); }
                    else _log.Warn("Cancelled.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListCustomers(Owner owner) { _io.WriteLine("--- Customer List ---"); if (owner.Customers.Count == 0) _io.WriteLine("No customers."); else foreach (var c in owner.Customers) c.ShowInfo(); }

            public void EditCustomer(Owner owner)
            {
                _io.WriteLine("--- Edit Customer ---");
                int id = _io.ReadInt("Enter Customer ID");
                var c = owner.GetCustomerById(id);
                if (c == null) { _io.WriteLine("Customer not found."); return; }
                string n = _io.ReadString("Edit Name (blank=keep)", true); if (!string.IsNullOrWhiteSpace(n)) c.Name = n;
                string p = _io.ReadString("Edit Phone (blank=keep)", true); if (!string.IsNullOrWhiteSpace(p)) c.Phone = p;
                _log.Info("Customer updated.");
            }

            public void DeleteCustomer(Owner owner)
            {
                _io.WriteLine("--- Delete Customer ---");
                int id = _io.ReadInt("Enter Customer ID");
                var c = owner.GetCustomerById(id);
                if (c == null) { _io.WriteLine("Customer not found."); return; }
                c.ShowInfo();
                if (_io.ReadOption("Confirm deletion?", new[] { "y", "n" }) == "y") { owner.RemoveCustomer(id); _log.Info("Deleted."); } else _log.Warn("Cancelled.");
            }
        }

        // --- Employee service ---
        public class EmployeeServiceImpl
        {
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;
            public EmployeeServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            public void AddEmployeeInteractive(Owner owner)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Employee ---");
                    string name = _io.ReadString("Name (or 'back' to cancel)"); if (string.Equals(name, "back", StringComparison.OrdinalIgnoreCase)) return;
                    DateTime grad = _io.ReadDate("Graduation Date");
                    string phone = _io.ReadString("Phone");
                    int age = _io.ReadInt("Age");
                    DateTime hire = _io.ReadDate("Hire Date");
                    decimal salary = _io.ReadDecimal("Salary");
                    var e = new Employee { Name = name, GraduationDate = grad, Phone = phone, Age = age, HireDate = hire, Salary = salary };
                    _io.WriteLine("Save? (y/n): "); var ans = _io.ReadString("", true);
                    if (ans?.Trim().ToLower() == "y") { owner.AddEmployee(e); _log.Info("Employee saved."); } else _log.Warn("Cancelled.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListEmployees(Owner owner) { _io.WriteLine("--- Employee List ---"); if (owner.Employees.Count == 0) _io.WriteLine("No employees."); else foreach (var x in owner.Employees) x.ShowInfo(); }

            public void EditEmployee(Owner owner)
            {
                _io.WriteLine("--- Edit Employee ---");
                int id = _io.ReadInt("Enter Employee ID");
                var emp = owner.GetEmployeeById(id);
                if (emp == null) { _io.WriteLine("Employee not found."); return; }
                string n = _io.ReadString("Edit Name (blank=keep)", true); if (!string.IsNullOrWhiteSpace(n)) emp.Name = n;
                string p = _io.ReadString("Edit Phone (blank=keep)", true); if (!string.IsNullOrWhiteSpace(p)) emp.Phone = p;
                string a = _io.ReadString("Edit Age (blank=keep)", true); if (int.TryParse(a, out int ai)) emp.Age = ai;
                string sVal = _io.ReadString("Edit Salary (blank=keep)", true); if (decimal.TryParse(sVal, out decimal sd)) emp.Salary = sd;
                _log.Info("Employee updated.");
            }

            public void DeleteEmployee(Owner owner)
            {
                _io.WriteLine("--- Delete Employee ---");
                int id = _io.ReadInt("Enter Employee ID");
                var emp = owner.GetEmployeeById(id);
                if (emp == null) { _io.WriteLine("Employee not found."); return; }
                emp.ShowInfo();
                if (_io.ReadOption("Confirm deletion?", new[] { "y", "n" }) == "y") { owner.RemoveEmployee(id); _log.Info("Deleted."); } else _log.Warn("Cancelled.");
            }
        }

        // --- Sales service ---
        public class SalesServiceImpl
        {
            public event EventHandler<Events.SaleEventArgs> SaleAdded;
            public event EventHandler<Events.LowStockEventArgs> LowStock;

            private const int LowThreshold = 5;
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;

            public SalesServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            protected virtual void OnSaleAdded(SaleRecord s) => SaleAdded?.Invoke(this, new Events.SaleEventArgs(s));
            protected virtual void OnLowStock(PharmacyItem i) => LowStock?.Invoke(this, new Events.LowStockEventArgs(i));

            public void AddSaleInteractive(Owner owner, Employee emp)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Sale ---");
                    string med = _io.ReadString("Medicine Name (or 'back' to cancel)"); if (string.Equals(med, "back", StringComparison.OrdinalIgnoreCase)) return;
                    var item = owner.PharmacyItems.FirstOrDefault(p => string.Equals(p.MedicineName, med, StringComparison.OrdinalIgnoreCase));
                    if (item == null) { _io.WriteLine("Not found on shelves."); continue; }
                    int qty = _io.ReadInt("Quantity Sold");
                    if (qty > item.Quantity) { _io.WriteLine("Not enough stock."); continue; }
                    decimal price = _io.ReadDecimal("Unit Price");
                    var sale = new SaleRecord { MedicineName = item.MedicineName, QuantitySold = qty, UnitPrice = price, EmployeeID = emp.Id };
                    _io.WriteLine("Save? (y/n): "); var ans = _io.ReadString("", true);
                    if (ans?.Trim().ToLower() == "y")
                    {
                        owner.AddSale(sale);
                        item.AdjustQuantity(-qty);
                        OnSaleAdded(sale);
                        if (item.Quantity <= LowThreshold) OnLowStock(item);
                        _log.Info("Sale saved.");
                    }
                    else _log.Warn("Cancelled.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListSales(Owner owner) { _io.WriteLine("--- Sales ---"); if (owner.SalesRecords.Count == 0) _io.WriteLine("No sales."); else foreach (var s in owner.SalesRecords) s.ShowInfo(); }

            public void EditSale(Owner owner)
            {
                _io.WriteLine("--- Edit Sale ---");
                int id = _io.ReadInt("Enter Sale ID");
                var s = owner.GetSaleById(id);
                if (s == null) { _io.WriteLine("Not found."); return; }
                string m = _io.ReadString("Edit Medicine (blank=keep)", true); if (!string.IsNullOrWhiteSpace(m)) s.MedicineName = m;
                string q = _io.ReadString("Edit Qty (blank=keep)", true); if (int.TryParse(q, out int qq)) s.QuantitySold = qq;
                string p = _io.ReadString("Edit Price (blank=keep)", true); if (decimal.TryParse(p, out decimal dp)) s.UnitPrice = dp;
                _log.Info("Sale updated.");
            }

            public void DeleteSale(Owner owner)
            {
                _io.WriteLine("--- Delete Sale ---");
                int id = _io.ReadInt("Enter Sale ID");
                var s = owner.GetSaleById(id);
                if (s == null) { _io.WriteLine("Not found."); return; }
                s.ShowInfo();
                if (_io.ReadOption("Confirm deletion?", new[] { "y", "n" }) == "y") { owner.RemoveSale(id, restoreStock: true); _log.Info("Deleted."); } else _log.Warn("Cancelled.");
            }
        }

        // --- Inventory service ---
        public class InventoryServiceImpl
        {
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;
            public InventoryServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            public void AddWarehouseItemInteractive(Owner owner)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Warehouse Item ---");
                    string name = _io.ReadString("Medicine Name (or 'back' to cancel)"); if (string.Equals(name, "back", StringComparison.OrdinalIgnoreCase)) return;
                    string company = _io.ReadString("Company");
                    decimal ship = _io.ReadDecimal("Shipping Price");
                    DateTime exp = _io.ReadDate("Expiry Date");
                    int qty = _io.ReadInt("Quantity");
                    var it = new WarehouseItem { MedicineName = name, Company = company, ShippingPrice = ship, ExpiryDate = exp };
                    for (int i = 0; i < qty; i++) { /* nothing */ }
                    it.AdjustQuantity(qty);
                    owner.AddWarehouseItem(it);
                    _log.Info("Warehouse item saved.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListWarehouse(Owner owner) { _io.WriteLine("--- Warehouse ---"); if (owner.Warehouse.Count == 0) _io.WriteLine("No items."); else foreach (var w in owner.Warehouse) w.ShowInfo(); }

            public void AdjustQuantity(Owner owner)
            {
                _io.WriteLine("--- Adjust Quantity ---");
                int id = _io.ReadInt("Enter Item ID");
                var it = owner.GetWarehouseItemById(id);
                if (it == null) { _io.WriteLine("Item not found."); return; }
                _io.WriteLine("Current:"); it.ShowInfo();
                int delta = _io.ReadInt("Delta (negative to subtract)", allowNegative: true);
                it.AdjustQuantity(delta);
                _log.Info("Quantity updated.");
            }

            public void DeleteWarehouseItem(Owner owner)
            {
                _io.WriteLine("--- Delete Warehouse Item ---");
                int id = _io.ReadInt("Enter Item ID");
                var it = owner.GetWarehouseItemById(id);
                if (it == null) { _io.WriteLine("Item not found."); return; }
                it.ShowInfo();
                if (_io.ReadOption("Confirm deletion?", new[] { "y", "n" }) == "y") { owner.RemoveWarehouseItem(id); _log.Info("Deleted."); } else _log.Warn("Cancelled.");
            }
        }

        // --- Purchase service ---
        public class PurchaseServiceImpl
        {
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;
            public PurchaseServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            public void AddPurchaseInteractive(Owner owner)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Purchase ---");
                    string med = _io.ReadString("Medicine Name (or 'back' to cancel)"); if (string.Equals(med, "back", StringComparison.OrdinalIgnoreCase)) return;
                    int qty = _io.ReadInt("Quantity Purchased");
                    decimal price = _io.ReadDecimal("Purchase Price");
                    var p = new Purchase { MedicineName = med, QuantityPurchased = qty, PurchasePrice = price, OwnerID = owner.Id };
                    owner.AddPurchase(p);
                    _log.Info("Purchase saved.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListPurchases(Owner owner) { _io.WriteLine("--- Purchases ---"); if (owner.Purchases.Count == 0) _io.WriteLine("No purchases."); else foreach (var x in owner.Purchases) x.ShowInfo(); }

            public void DeletePurchase(Owner owner)
            {
                _io.WriteLine("--- Delete Purchase ---");
                int id = _io.ReadInt("Enter Invoice ID");
                if (owner.RemovePurchase(id)) _log.Info("Deleted."); else _io.WriteLine("Not found.");
            }
        }

        // --- Pharmacy shelves service ---
        public class PharmacyShelvesServiceImpl
        {
            private readonly Utilities.IUserInteractor _io;
            private readonly Utilities.ILogger _log;
            public PharmacyShelvesServiceImpl(Utilities.IUserInteractor io, Utilities.ILogger log) { _io = io; _log = log; }

            public void AddMedicineInteractive(Owner owner, Employee emp)
            {
                bool keep = true;
                while (keep)
                {
                    _io.WriteLine("--- Add Medicine to Shelves ---");
                    string name = _io.ReadString("Medicine Name (or 'back' to cancel)"); if (string.Equals(name, "back", StringComparison.OrdinalIgnoreCase)) return;
                    decimal price = _io.ReadDecimal("Price");
                    DateTime exp = _io.ReadDate("Expiry Date");
                    int qty = _io.ReadInt("Quantity");
                    string loc = _io.ReadString("Location");
                    var it = new PharmacyItem { MedicineName = name, Price = price, ExpiryDate = exp, Location = loc, EmployeeID = emp?.Id ?? 0 };
                    it.AdjustQuantity(qty);
                    owner.AddPharmacyItem(it);
                    _log.Info("Pharmacy item saved.");
                    keep = _io.ReadOption("Add another?", new[] { "y", "n" }) == "y";
                }
            }

            public void ListMedicines(Owner owner) { _io.WriteLine("--- Pharmacy Items ---"); if (owner.PharmacyItems.Count == 0) _io.WriteLine("No items."); else foreach (var x in owner.PharmacyItems) x.ShowInfo(); }

            public void EditMedicine(Owner owner)
            {
                _io.WriteLine("--- Edit Medicine ---");
                int id = _io.ReadInt("Enter Pharmacy Item ID");
                var it = owner.GetPharmacyItemById(id);
                if (it == null) { _io.WriteLine("Item not found."); return; }
                string n = _io.ReadString("Edit Name (blank=keep)", true); if (!string.IsNullOrWhiteSpace(n)) it.MedicineName = n;
                string pr = _io.ReadString("Edit Price (blank=keep)", true); if (decimal.TryParse(pr, out decimal dp)) it.Price = dp;
                string ex = _io.ReadString("Edit Expiry (yyyy-MM-dd) (blank=keep)", true); if (!string.IsNullOrWhiteSpace(ex) && DateTime.TryParse(ex, out DateTime dt)) it.ExpiryDate = dt;
                string q = _io.ReadString("Edit Qty (blank=keep)", true); if (int.TryParse(q, out int qq)) it.AdjustQuantity(qq - it.Quantity);
                string loc = _io.ReadString("Edit Location (blank=keep)", true); if (!string.IsNullOrWhiteSpace(loc)) it.Location = loc;
                _log.Info("Medicine updated.");
            }

            public void DeleteMedicine(Owner owner)
            {
                _io.WriteLine("--- Delete Medicine ---");
                int id = _io.ReadInt("Enter Pharmacy Item ID");
                if (owner.RemovePharmacyItem(id)) _log.Info("Deleted."); else _io.WriteLine("Item not found.");
            }
        }
    }
}
