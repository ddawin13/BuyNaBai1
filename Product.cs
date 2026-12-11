using System;
using Spectre.Console;

namespace BuyNaBai
{
    public abstract class Product
    {
        private string prodName;
        private string category;
        private double prodPrice;
        private double commRate;
        private double rating;
        private int ratingCount;
        private int totalSalesUnits;
        private string productLink;

        public Product(string prodName, string category, double prodPrice, double commRate, double rating, string productLink, int ratingCount = 1)
        {
            this.prodName = prodName;
            this.category = category;
            this.prodPrice = prodPrice;
            this.commRate = commRate;
            this.rating = rating;
            this.productLink = productLink;
            this.ratingCount = ratingCount;
            this.totalSalesUnits = 0;
        }

        public string ProdName => prodName;
        public string Category => category;
        public double ProdPrice => prodPrice;
        public double CommRate => commRate;
        public double Rating => rating;
        public int RatingCount => ratingCount;
        public int TotalSalesUnits => totalSalesUnits;
        public string ProductLink => productLink;

        public void recordSale(int units) => totalSalesUnits += units;
        public void setTotalSalesUnits(int units) => totalSalesUnits = units;
        public virtual double commCalculate() => prodPrice * commRate;

        // Recalculates the running average star rating whenever a verified buyer submits a review
        public void AddReview(int newRating)
        {
            double totalStars = (rating * ratingCount) + newRating;
            ratingCount++;
            rating = Math.Round(totalStars / ratingCount, 4);
        }

        // Polymorphic sample check
        public virtual bool CanAffiliateSample => true;

        public abstract string[] getTableRow(int index);
    }
    
    //=======================================
    // PRODUCT TYPES ( PHYSICAL / DIGITAL )
    //=======================================


    public class PhysProduct : Product
    {
        private bool sampleAvailability;

        public PhysProduct(string prodName, string category, double prodPrice, double commRate, double rating, bool sampleAvailability, string productLink, int ratingCount = 1)
            : base(prodName, category, prodPrice, commRate, rating, productLink, ratingCount)
        {
            this.sampleAvailability = sampleAvailability;
        }

        public bool SampleAvailability => sampleAvailability;
        public void setSampleAvailability(bool status) => sampleAvailability = status;

        public override bool CanAffiliateSample => sampleAvailability;

        public override string[] getTableRow(int index)
        {
            string sampleStatus = sampleAvailability
                ? $"[bold #FFA07A]Available[/] ([link={ProductLink}][underline white]Link[/][/])"
                : $"[grey]None[/] ([link={ProductLink}][underline grey70]Link[/][/])";

            return new string[]
            {
                index.ToString(),
                "[bold #E056FD]Physical[/]",
                $"[white]{Markup.Escape(ProdName)}[/]",
                $"[grey70]{Category}[/]",
                $"[bold white]PHP {ProdPrice:N2}[/]",
                $"[bold #FF758C]{CommRate * 100}%[/]",
                $"[bold #FFA07A]★ {Rating:F1}[/]",
                sampleStatus
            };
        }
    }

    public class DigitalProduct : Product
    {
        public DigitalProduct(string prodName, string category, double prodPrice, double commRate, double rating, string accessLink, int ratingCount = 1)
            : base(prodName, category, prodPrice, commRate, rating, accessLink, ratingCount)
        {
        }

        public override bool CanAffiliateSample => true;

        public override string[] getTableRow(int index)
        {
            return new string[]
            {
                index.ToString(),
                "[bold #FF758C]Digital[/]",
                $"[white]{Markup.Escape(ProdName)}[/]",
                $"[grey70]{Category}[/]",
                $"[bold white]PHP {ProdPrice:N2}[/]",
                $"[bold #FF758C]{CommRate * 100}%[/]",
                $"[bold #FFA07A]★ {Rating:F1}[/]",
                $"[link={ProductLink}][underline #FFA07A]Link[/][/]"
            };
        }
    }
}