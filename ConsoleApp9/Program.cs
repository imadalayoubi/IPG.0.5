using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public static class Program
    {
        public static void Main()
        {
            Console.Title = "Pharmacy Management System (Refactored v0.9)";
            var io = new Utilities.ConsoleInteractor();
            var logger = new Utilities.ConsoleLogger();
            var services = new ServiceRegistry(io, logger);

            // Subscribe to system-wide events
            services.SalesService.SaleAdded += (s, e) => logger.Info($"Sale added for {e.Sale.MedicineName}, total {e.Sale.TotalPrice:C}");
            services.SalesService.LowStock += (s, e) => logger.Warn($"Low stock alert: {e.Item.MedicineName} (Qty: {e.Item.Quantity})");

            // Create an owner
            var owner = new Owner { Name = "Default Owner", Phone = "000-0000" };

            // Add initial data (for testing)
            var emp1 = new Employee { Name = "Alice", Age = 30, Phone = "555-1234", Salary = 1000m };
            var emp2 = new Employee { Name = "Bob", Age = 28, Phone = "555-5678", Salary = 950m };
            owner.AddEmployee(emp1);
            owner.AddEmployee(emp2);

            var med1 = new PharmacyItem { MedicineName = "Paracetamol", Price = 1.5m, ExpiryDate = DateTime.Now.AddYears(1), Location = "A1", EmployeeID = emp1.Id };
            med1.AdjustQuantity(50);
            owner.AddPharmacyItem(med1);

            var med2 = new PharmacyItem { MedicineName = "Aspirin", Price = 2.0m, ExpiryDate = DateTime.Now.AddMonths(18), Location = "B2", EmployeeID = emp2.Id };
            med2.AdjustQuantity(30);
            owner.AddPharmacyItem(med2);

            var witem = new WarehouseItem { MedicineName = "Amoxicillin", Company = "PharmaCo", ShippingPrice = 0.8m, ExpiryDate = DateTime.Now.AddYears(2) };
            witem.AdjustQuantity(100);
            owner.AddWarehouseItem(witem);

            // Example purchase
            var purchase = new Purchase { MedicineName = "Vitamin C", QuantityPurchased = 200, PurchasePrice = 0.5m, OwnerID = owner.Id };
            owner.AddPurchase(purchase);

            // Example sale
            var sale = new SaleRecord { MedicineName = "Paracetamol", QuantitySold = 5, UnitPrice = 1.5m, EmployeeID = emp1.Id };
            owner.AddSale(sale);

            // Start main UI
            ConsoleUI.ShowMainMenu(owner, services, io);

            ConsoleUI.PrintSuccess("Program terminated successfully.");
        }
    }
}
