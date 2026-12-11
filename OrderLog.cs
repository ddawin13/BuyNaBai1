using System;

namespace BuyNaBai
{
    public class OrderLog
    {
        private string customerName;
        private DateTime timestamp;
        private string productSummary;
        private int totalUnits;
        private double totalAmount;

        public OrderLog(string customerName, DateTime timestamp, string productSummary, int totalUnits, double totalAmount)
        {
            this.customerName = customerName;
            this.timestamp = timestamp;
            this.productSummary = productSummary;
            this.totalUnits = totalUnits;
            this.totalAmount = totalAmount;
        }

        public string CustomerName => customerName;
        public DateTime Timestamp => timestamp;
        public string ProductSummary => productSummary;
        public int TotalUnits => totalUnits;
        public double TotalAmount => totalAmount;
    }
}