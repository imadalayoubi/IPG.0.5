using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public static class ConsoleUI
    {
        public static void PrintTitle(string t) { Console.Clear(); Console.ForegroundColor = ConsoleColor.Cyan; Console.WriteLine($"\n--- {t} ---\n"); Console.ResetColor(); }
        public static void PrintSuccess(string m) { Console.ForegroundColor = ConsoleColor.Green; Console.WriteLine($"   {m}"); Console.ResetColor(); }
        public static void PrintError(string m) { Console.ForegroundColor = ConsoleColor.Red; Console.WriteLine($"  {m}"); Console.ResetColor(); }
        public static void PrintWarning(string m) { Console.ForegroundColor = ConsoleColor.Yellow; Console.WriteLine($"    {m}"); Console.ResetColor(); }
        public static void Pause(string msg = "Press Enter to continue...") { Console.ForegroundColor = ConsoleColor.DarkGray; Console.WriteLine($"\n{msg}"); Console.ResetColor(); Console.ReadLine(); }
        public static bool Confirm(string msg, Utilities.IUserInteractor io) { io.WriteLine($"{msg} (y/n): "); var r = io.ReadString("", true)?.Trim().ToLower(); return r == "y" || r == "yes"; }
        public static bool IsBack(string s) => string.Equals(s?.Trim(), "back", StringComparison.OrdinalIgnoreCase);

        public static void ShowMainMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool run = true;
            while (run)
            {
                PrintTitle("Main Menu");
                Console.WriteLine("1. Owner");
                Console.WriteLine("2. Employee (Login)");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option (1-3): ");
                var choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ShowOwnerMenu(owner, services, io); break;
                    case "2":
                        if (owner.Employees.Count == 0) { PrintWarning("No employees."); Pause(); }
                        else
                        {
                            Console.Clear(); Console.WriteLine("--- Employee Login ---"); owner.Employees.ToList().ForEach(e => Console.WriteLine($"{e.Id}. {e.Name}"));
                            int empId = io.ReadInt("Enter your Employee ID"); var emp = owner.GetEmployeeById(empId);
                            if (emp != null) ShowEmployeeMainMenu(owner, emp, services, io); else { PrintError("Employee not found."); Pause(); }
                        }
                        break;
                    case "3": PrintSuccess("Exiting..."); run = false; break;
                    default: PrintError("Invalid choice."); Pause(); break;
                }
            }
        }

        // owner menu and other menus simplified to call services (omitted for brevity - keep same pattern as original but pass services/io)
        public static void ShowOwnerMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle($"Owner Menu ({owner.Name})");
                Console.WriteLine("1. Employee Ops");
                Console.WriteLine("2. Warehouse");
                Console.WriteLine("3. Pharmacy Shelves");
                Console.WriteLine("4. Sales (Owner)");
                Console.WriteLine("5. Purchases");
                Console.WriteLine("6. Customers");
                Console.WriteLine("7. Reports");
                Console.WriteLine("8. Back");
                Console.Write("Choose (1-8): ");
                switch (Console.ReadLine())
                {
                    case "1": ShowOwnerEmployeeMenu(owner, services, io); break;
                    case "2": ShowOwnerWarehouseMenu(owner, services, io); break;
                    case "3": services.PharmacyShelvesService.ListMedicines(owner); break;
                    case "4": ShowSalesOwnerMenu(owner, services, io); break;
                    case "5": ShowPurchaseMenu(owner, services, io); break;
                    case "6": services.CustomerService.ListCustomers(owner); break;
                    case "7": OwnerReportService(owner); break;
                    case "8": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowOwnerEmployeeMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Employee Management (Owner)");
                Console.WriteLine("1. Add Employee");
                Console.WriteLine("2. List Employees");
                Console.WriteLine("3. Edit Employee");
                Console.WriteLine("4. Delete Employee");
                Console.WriteLine("5. Back");
                Console.Write("Choose (1-5): ");
                switch (Console.ReadLine())
                {
                    case "1": services.EmployeeService.AddEmployeeInteractive(owner); break;
                    case "2": services.EmployeeService.ListEmployees(owner); break;
                    case "3": services.EmployeeService.EditEmployee(owner); break;
                    case "4": services.EmployeeService.DeleteEmployee(owner); break;
                    case "5": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowOwnerWarehouseMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Warehouse Management (Owner)");
                Console.WriteLine("1. Add Warehouse Item");
                Console.WriteLine("2. List Warehouse Items");
                Console.WriteLine("3. Adjust Quantity");
                Console.WriteLine("4. Delete Warehouse Item");
                Console.WriteLine("5. Back");
                Console.Write("Choose (1-5): ");
                switch (Console.ReadLine())
                {
                    case "1": services.InventoryService.AddWarehouseItemInteractive(owner); break;
                    case "2": services.InventoryService.ListWarehouse(owner); break;
                    case "3": services.InventoryService.AdjustQuantity(owner); break;
                    case "4": services.InventoryService.DeleteWarehouseItem(owner); break;
                    case "5": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowPharmacyShelvesMenu(Owner owner, Employee emp, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Pharmacy Shelves");
                Console.WriteLine("1. Add Medicine");
                Console.WriteLine("2. List Medicines");
                Console.WriteLine("3. Edit Medicine");
                Console.WriteLine("4. Delete Medicine");
                Console.WriteLine("5. Back");
                Console.Write("Choose (1-5): ");
                switch (Console.ReadLine())
                {
                    case "1": services.PharmacyShelvesService.AddMedicineInteractive(owner, emp); break;
                    case "2": services.PharmacyShelvesService.ListMedicines(owner); break;
                    case "3": services.PharmacyShelvesService.EditMedicine(owner); break;
                    case "4": services.PharmacyShelvesService.DeleteMedicine(owner); break;
                    case "5": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowEmployeeMainMenu(Owner owner, Employee emp, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle($"Employee Menu ({emp.Name})");
                Console.WriteLine("1. Customer Management");
                Console.WriteLine("2. Pharmacy Shelves");
                Console.WriteLine("3. Sales");
                Console.WriteLine("4. Back");
                Console.Write("Choose (1-4): ");
                switch (Console.ReadLine())
                {
                    case "1": /* omitted for brevity */ services.CustomerService.ListCustomers(owner); break;
                    case "2": ShowPharmacyShelvesMenu(owner, emp, services, io); break;
                    case "3": ShowEmployeeSalesMenu(owner, emp, services, io); break;
                    case "4": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowEmployeeSalesMenu(Owner owner, Employee emp, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Sales (Employee)");
                Console.WriteLine("1. Add Sale");
                Console.WriteLine("2. View My Sales");
                Console.WriteLine("3. Back");
                Console.Write("Choose (1-3): ");
                switch (Console.ReadLine())
                {
                    case "1": services.SalesService.AddSaleInteractive(owner, emp); break;
                    case "2": var my = owner.SalesRecords.Where(s => s.EmployeeID == emp.Id).ToList(); PrintTitle("My Sales"); if (my.Count == 0) PrintWarning("No sales recorded by you."); else my.ForEach(s => s.ShowInfo()); Pause(); break;
                    case "3": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowSalesOwnerMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Sales (Owner)");
                Console.WriteLine("1. Add Sale");
                Console.WriteLine("2. List Sales");
                Console.WriteLine("3. Edit Sale");
                Console.WriteLine("4. Delete Sale");
                Console.WriteLine("5. Back");
                Console.Write("Choose (1-5): ");
                switch (Console.ReadLine())
                {
                    case "1": if (owner.Employees.Count == 0) { PrintWarning("No employees."); Pause(); break; } owner.Employees.ToList().ForEach(e => Console.WriteLine($"{e.Id}. {e.Name}")); int empId = io.ReadInt("Enter Employee ID who made the sale"); var emp = owner.GetEmployeeById(empId); if (emp == null) { PrintError("Employee not found."); Pause(); break; } services.SalesService.AddSaleInteractive(owner, emp); break;
                    case "2": services.SalesService.ListSales(owner); break;
                    case "3": services.SalesService.EditSale(owner); break;
                    case "4": services.SalesService.DeleteSale(owner); break;
                    case "5": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void ShowPurchaseMenu(Owner owner, ServiceRegistry services, Utilities.IUserInteractor io)
        {
            bool back = false;
            while (!back)
            {
                PrintTitle("Purchase Menu");
                Console.WriteLine("1. Add Purchase");
                Console.WriteLine("2. List Purchases");
                Console.WriteLine("3. Delete Purchase");
                Console.WriteLine("4. Back");
                Console.Write("Choose (1-4): ");
                switch (Console.ReadLine())
                {
                    case "1": services.PurchaseService.AddPurchaseInteractive(owner); break;
                    case "2": services.PurchaseService.ListPurchases(owner); break;
                    case "3": services.PurchaseService.DeletePurchase(owner); break;
                    case "4": back = true; break;
                    default: PrintError("Invalid"); Pause(); break;
                }
            }
        }

        public static void OwnerReportService(Owner owner)
        {
            PrintTitle($"Owner Report ({owner.Name})");
            Console.WriteLine($"Employees: {owner.Employees.Count}");
            Console.WriteLine($"Pharmacy Items: {owner.PharmacyItems.Count}");
            Console.WriteLine($"Warehouse Items: {owner.Warehouse.Count}");
            Console.WriteLine($"Total Sales: {owner.SalesRecords.Sum(s => (decimal)s.TotalPrice):C}");
            Console.WriteLine($"Total Purchases: {owner.Purchases.Sum(p => p.PurchasePrice * p.QuantityPurchased):C}");
            Pause();
        }
    }
}
