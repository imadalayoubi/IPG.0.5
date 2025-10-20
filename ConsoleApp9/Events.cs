using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    public static class Events
    {
        public class SaleEventArgs : EventArgs
        {
            public SaleRecord Sale { get; }
            public SaleEventArgs(SaleRecord sale) { Sale = sale; }
        }

        public class LowStockEventArgs : EventArgs
        {
            public PharmacyItem Item { get; }
            public LowStockEventArgs(PharmacyItem item) { Item = item; }
        }
    }
}
