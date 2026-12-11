using System;

namespace BuyNaBai
{

    //======================================================
    // "ELEMENTS" OF A PRODUCT REVIEW ( WHAT IT CONTAINS )
    //======================================================
    public class ProductReview
    {
        private string productName;
        private string username;
        private int rating;
        private string comment;
        private DateTime timestamp;

        public ProductReview(string productName, string username, int rating, string comment, DateTime timestamp)
        {
            this.productName = productName;
            this.username = username;
            this.rating = rating;
            this.comment = comment;
            this.timestamp = timestamp;
        }

        public string ProductName => productName;
        public string Username => username;
        public int Rating => rating;
        public string Comment => comment;
        public DateTime Timestamp => timestamp;
    }
}