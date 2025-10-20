using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    // -------- Models.cs --------
    public abstract class Person
    {
        public int Id { get; protected set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public abstract void ShowInfo();
    }

    public class Employee : Person
    {
        private int _age;
        private decimal _salary;

        public int Age { get => _age; set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(Age)); _age = value; } }
        public DateTime GraduationDate { get; set; }
        public DateTime HireDate { get; set; } = DateTime.Now;
        public decimal Salary { get => _salary; set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(Salary)); _salary = value; } }
        public int OwnerID => Owner?.Id ?? 0;
        public Owner Owner { get; internal set; }

        public Employee() { Id = Utilities.IdGenerator.NextId(); }

        public override void ShowInfo()
            => Console.WriteLine($"ID:{Id}, Name:{Name}, Phone:{Phone}, Age:{Age}, Hire:{HireDate:yyyy-MM-dd}, Salary:{Salary:C}");
    }

    public class Customer : Person
    {
        public decimal TotalPurchases { get; private set; }
        public int EmployeeID { get; set; }
        public Customer() { Id = Utilities.IdGenerator.NextId(); }
        public void AddPurchase(decimal amt) { if (amt < 0) throw new ArgumentException(); TotalPurchases += amt; }
        public override void ShowInfo() => Console.WriteLine($"ID:{Id}, Name:{Name}, Phone:{Phone}, Total:{TotalPurchases:C}, EmpID:{EmployeeID}");
    }

    public class Owner : Person
    {
        private readonly object _lock = new object();
        private readonly List<Employee> _employees = new List<Employee>();
        private readonly List<Customer> _customers = new List<Customer>();
        private readonly List<PharmacyItem> _pharmacyItems = new List<PharmacyItem>();
        private readonly List<WarehouseItem> _warehouse = new List<WarehouseItem>();
        private readonly List<Purchase> _purchases = new List<Purchase>();
        private readonly List<SaleRecord> _salesRecords = new List<SaleRecord>();

        // Expose read-only collections
        public IReadOnlyList<Employee> Employees { get { lock (_lock) { return _employees.AsReadOnly(); } } }
        public IReadOnlyList<Customer> Customers { get { lock (_lock) { return _customers.AsReadOnly(); } } }
        public IReadOnlyList<PharmacyItem> PharmacyItems { get { lock (_lock) { return _pharmacyItems.AsReadOnly(); } } }
        public IReadOnlyList<WarehouseItem> Warehouse { get { lock (_lock) { return _warehouse.AsReadOnly(); } } }
        public IReadOnlyList<Purchase> Purchases { get { lock (_lock) { return _purchases.AsReadOnly(); } } }
        public IReadOnlyList<SaleRecord> SalesRecords { get { lock (_lock) { return _salesRecords.AsReadOnly(); } } }

        public int OwnerID => Id; // unify OwnerID with Id

        public Owner() { Id = Utilities.IdGenerator.NextId(); }

        public override void ShowInfo() => Console.WriteLine($"Owner {Id}: {Name}");

        // controlled add/remove methods
        public void AddEmployee(Employee e) { if (e == null) throw new ArgumentNullException(nameof(e)); lock (_lock) { e.Owner = this; _employees.Add(e); } }
        public bool RemoveEmployee(int id) { lock (_lock) { var emp = _employees.FirstOrDefault(x => x.Id == id); if (emp == null) return false; _employees.Remove(emp); return true; } }

        public void AddCustomer(Customer c) { if (c == null) throw new ArgumentNullException(nameof(c)); lock (_lock) _customers.Add(c); }
        public bool RemoveCustomer(int id) { lock (_lock) { var c = _customers.FirstOrDefault(x => x.Id == id); if (c == null) return false; _customers.Remove(c); return true; } }

        public void AddPharmacyItem(PharmacyItem p) { if (p == null) throw new ArgumentNullException(nameof(p)); lock (_lock) _pharmacyItems.Add(p); }
        public bool RemovePharmacyItem(int id) { lock (_lock) { var it = _pharmacyItems.FirstOrDefault(x => x.ItemID == id); if (it == null) return false; _pharmacyItems.Remove(it); return true; } }

        public void AddWarehouseItem(WarehouseItem w) { if (w == null) throw new ArgumentNullException(nameof(w)); lock (_lock) _warehouse.Add(w); }
        public bool RemoveWarehouseItem(int id) { lock (_lock) { var it = _warehouse.FirstOrDefault(x => x.ItemID == id); if (it == null) return false; _warehouse.Remove(it); return true; } }

        public void AddPurchase(Purchase p) { if (p == null) throw new ArgumentNullException(nameof(p)); lock (_lock) _purchases.Add(p); }
        public bool RemovePurchase(int invoiceId) { lock (_lock) { var p = _purchases.FirstOrDefault(x => x.InvoiceID == invoiceId); if (p == null) return false; _purchases.Remove(p); return true; } }

        public void AddSale(SaleRecord s) { if (s == null) throw new ArgumentNullException(nameof(s)); lock (_lock) _salesRecords.Add(s); }
        public bool RemoveSale(int saleId, bool restoreStock = true)
        {
            lock (_lock)
            {
                var s = _salesRecords.FirstOrDefault(x => x.SaleID == saleId);
                if (s == null) return false;
                if (restoreStock)
                {
                    var item = _pharmacyItems.FirstOrDefault(p => string.Equals(p.MedicineName, s.MedicineName, StringComparison.OrdinalIgnoreCase));
                    if (item != null) item.AdjustQuantity(s.QuantitySold);
                }
                _salesRecords.Remove(s);
                return true;
            }
        }

        // getters
        public Employee GetEmployeeById(int id) => Employees.FirstOrDefault(e => e.Id == id);
        public Customer GetCustomerById(int id) => Customers.FirstOrDefault(c => c.Id == id);
        public PharmacyItem GetPharmacyItemById(int id) => PharmacyItems.FirstOrDefault(p => p.ItemID == id);
        public WarehouseItem GetWarehouseItemById(int id) => Warehouse.FirstOrDefault(w => w.ItemID == id);
        public SaleRecord GetSaleById(int id) => SalesRecords.FirstOrDefault(s => s.SaleID == id);
    }

    public abstract class ItemBase
    {
        public int ItemID { get; protected set; }
        public string MedicineName { get; set; }
        public DateTime ExpiryDate { get; set; }

        protected ItemBase() { ItemID = Utilities.IdGenerator.NextId(); }
    }

    public class PharmacyItem : ItemBase
    {
        private decimal _price;
        private int _quantity;
        public decimal Price { get => _price; set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(Price)); _price = value; } }
        public int Quantity { get => _quantity; private set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(Quantity)); _quantity = value; } }
        public string Location { get; set; }
        public int EmployeeID { get; set; }

        public PharmacyItem() : base() { }
        public void ShowInfo() => Console.WriteLine($"ID:{ItemID}, Name:{MedicineName}, Price:{Price}, Exp:{ExpiryDate:yyyy-MM-dd}, Qty:{Quantity}, Loc:{Location}");
        public void AdjustQuantity(int delta)
        {
            var newQty = Quantity + delta;
            if (newQty < 0) throw new InvalidOperationException("Resulting quantity cannot be negative");
            Quantity = newQty;
        }
    }

    public class WarehouseItem : ItemBase
    {
        public string Company { get; set; }
        private decimal _shippingPrice;
        private int _quantity;
        public decimal ShippingPrice { get => _shippingPrice; set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(ShippingPrice)); _shippingPrice = value; } }
        public DateTime DateOfReceipt { get; set; } = DateTime.Now;
        // removed duplicate ExpiryDate (inherited from ItemBase)
        public int Quantity { get => _quantity; private set { if (value < 0) throw new ArgumentOutOfRangeException(nameof(Quantity)); _quantity = value; } }
        public int OwnerID { get; set; }
        public WarehouseItem() : base() { }
        public void ShowInfo() => Console.WriteLine($"ID:{ItemID}, Name:{MedicineName}, Company:{Company}, ShipPrice:{ShippingPrice:C}, Exp:{ExpiryDate:yyyy-MM-dd}, Qty:{Quantity}");
        public void AdjustQuantity(int delta)
        {
            var newQty = Quantity + delta;
            if (newQty < 0) throw new InvalidOperationException("Resulting quantity cannot be negative");
            Quantity = newQty;
        }
    }

    public class Purchase
    {
        public int InvoiceID { get; private set; }
        public string MedicineName { get; set; }
        public int QuantityPurchased { get; set; }
        public decimal PurchasePrice { get; set; }
        public DateTime PurchaseDate { get; set; } = DateTime.Now;
        public int OwnerID { get; set; }
        public Purchase() { InvoiceID = Utilities.IdGenerator.NextId(); }
        public void ShowInfo() => Console.WriteLine($"Invoice:{InvoiceID}, Med:{MedicineName}, Qty:{QuantityPurchased}, Price:{PurchasePrice:C}, Date:{PurchaseDate:yyyy-MM-dd}");
    }

    public class SaleRecord
    {
        public int SaleID { get; private set; }
        public string MedicineName { get; set; }
        public int QuantitySold { get; set; }
        public decimal UnitPrice { get; set; }
        public DateTime SaleDate { get; set; } = DateTime.Now;
        public int EmployeeID { get; set; }
        public SaleRecord() { SaleID = Utilities.IdGenerator.NextId(); }
        public decimal TotalPrice => QuantitySold * UnitPrice;
        public void ShowInfo() => Console.WriteLine($"SaleID:{SaleID}, Med:{MedicineName}, Qty:{QuantitySold}, Unit:{UnitPrice}, Total:{TotalPrice}, Date:{SaleDate:yyyy-MM-dd HH:mm}, EmpID:{EmployeeID}");
    }
}
