using System;
using System.IO;
using static BuyNaBai.Program;

namespace BuyNaBai
{
    public static class DataPersistence
    {
        private const string ProductSalesFile = "ProductSalesData.txt";
        public const string AccFiles = "GuestAccounts.txt";
        public const string VideosFile = "AffiliateVideos.txt";
        public const string FeedbackFile = "AppFeedbacks.txt";
        public const string CatalogFile = "MasterCatalog.txt";
        public const string ProductReviewsFile = "ProductReviews.txt";


        //========================================
        // USED FOR ADDING ITEMS TO CATALOG
        //========================================

        public static void SaveCatalog(Product[] catalog, int catalogCount)
        {
            using (StreamWriter writer = new StreamWriter(CatalogFile, false))
            {
                for (int i = 0; i < catalogCount; i++)
                {
                    Product p = catalog[i];
                    if (p == null) continue;

                    if (p is PhysProduct phys)
                    {
                        writer.WriteLine($"Physical|{phys.ProdName}|{phys.Category}|{phys.ProdPrice}|{phys.CommRate}|{phys.Rating}|{phys.SampleAvailability}|{phys.ProductLink}|{phys.RatingCount}");
                    }
                    else if (p is DigitalProduct dig)
                    {
                        writer.WriteLine($"Digital|{dig.ProdName}|{dig.Category}|{dig.ProdPrice}|{dig.CommRate}|{dig.Rating}|true|{dig.ProductLink}|{dig.RatingCount}");
                    }
                }
            }
        }

        public static bool LoadCatalog(Product[] catalog, ref int catalogCount)
        {
            if (!File.Exists(CatalogFile)) return false;

            catalogCount = 0;
            foreach (string line in File.ReadAllLines(CatalogFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length >= 8 && catalogCount < catalog.Length)
                {
                    string type = parts[0];
                    string name = parts[1];
                    string category = parts[2];
                    double price = double.Parse(parts[3]);
                    double commRate = double.Parse(parts[4]);
                    double rating = double.Parse(parts[5]);
                    bool sampleAvail = bool.Parse(parts[6]);
                    string link = parts[7];
                    int rCount = parts.Length >= 9 ? int.Parse(parts[8]) : 1;

                    if (type.Equals("Physical", StringComparison.OrdinalIgnoreCase))
                    {
                        catalog[catalogCount++] = new PhysProduct(name, category, price, commRate, rating, sampleAvail, link, rCount);
                    }
                    else
                    {
                        catalog[catalogCount++] = new DigitalProduct(name, category, price, commRate, rating, link, rCount);
                    }
                }
            }
            return catalogCount > 0;
        }


        //=========================================
        //SAVES THE PRODUCT REVIEWS TO A .TXT FILE
        //=========================================
        public static void SaveProductReviews(ProductReview[] reviews, int reviewCount)
        {
            using (StreamWriter writer = new StreamWriter(ProductReviewsFile, false))
            {
                for (int i = 0; i < reviewCount; i++)
                {
                    ProductReview rev = reviews[i];
                    if (rev != null)
                    {
                        string safeComment = rev.Comment.Replace("|", "/");
                        writer.WriteLine($"{rev.ProductName}|{rev.Username}|{rev.Rating}|{safeComment}|{rev.Timestamp:yyyy-MM-dd HH:mm:ss}");
                    }
                }
            }
        }

        //=============================================
        //  LOADS ALL PRODUCT REVIEWS BY READING THE FILE
        //=============================================

        public static void LoadProductReviews(ProductReview[] reviews, ref int reviewCount)
        {
            if (!File.Exists(ProductReviewsFile)) return;

            foreach (string line in File.ReadAllLines(ProductReviewsFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 5 && reviewCount < reviews.Length)
                {
                    reviews[reviewCount++] = new ProductReview(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        parts[3],
                        DateTime.Parse(parts[4])
                    );
                }
            }
        }

        public static void SaveProductSalesData(Product[] catalog, int catalogCount)
        {
            using (StreamWriter writer = new StreamWriter(ProductSalesFile, false))
            {
                for (int i = 0; i < catalogCount; i++)
                {
                    if (catalog[i] != null && catalog[i].TotalSalesUnits > 0)
                        writer.WriteLine($"{catalog[i].ProdName}|{catalog[i].TotalSalesUnits}");
                }
            }
        }

        public static void LoadProductSalesData(Product[] catalog, int catalogCount)
        {
            if (!File.Exists(ProductSalesFile)) return;

            foreach (string line in File.ReadAllLines(ProductSalesFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    string pName = parts[0];
                    int units = int.Parse(parts[1]);
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && catalog[i].ProdName.Equals(pName, StringComparison.OrdinalIgnoreCase))
                        {
                            catalog[i].setTotalSalesUnits(units);
                            break;
                        }
                    }
                }
            }
        }

        // =====================================================================
        // LOADS CUSTOMERS CART FROM PREVIOUS SESSION IF CART CONTIANS AN ITEM
        // =====================================================================

        public static void LoadCustomerCart(string customerName, Cart cart, Product[] catalog, int catalogCount)
        {
            cart.clearCart();
            string cartFile = $"CartState_{customerName}.txt";
            if (!File.Exists(cartFile)) return;

            foreach (string line in File.ReadAllLines(cartFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    string prodName = parts[0];
                    int qty = int.Parse(parts[1]);
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && catalog[i].ProdName.Equals(prodName, StringComparison.OrdinalIgnoreCase))
                        {
                            cart.addItem(new CartItem(catalog[i], qty));
                            break;
                        }
                    }
                }
            }
        }

        public static void LoadOrderLogs(string filePath, OrderLog[] logs, ref int logCount)
        {
            if (!File.Exists(filePath)) return;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 5 && logCount < logs.Length)
                {
                    logs[logCount++] = new OrderLog(
                        parts[0],
                        DateTime.Parse(parts[1]),
                        parts[2],
                        int.Parse(parts[3]),
                        double.Parse(parts[4])
                    );
                }
            }
        }

        // =============================================
        // SAVES ACCOUNT DETAILS IN ACCFILES
        // =============================================

        public static void SaveCustomerAccs(CustomerAccount[] accounts, int accountnums)
        {
            using (StreamWriter writer = new StreamWriter(AccFiles, false))
            {
                for (int i = 0; i < accountnums; i++)
                {
                    CustomerAccount accs = accounts[i];
                    if (accs != null && !accs.IsGuest)
                    {
                        string reg = accs.IsAffiliate ? accs.AffiliateProfile.Region : "NONE";
                        string niche = accs.IsAffiliate ? accs.AffiliateProfile.Niche : "NONE";
                        double fol = accs.IsAffiliate ? accs.AffiliateProfile.Followercount : 0;
                        double comm = accs.IsAffiliate ? accs.AffiliateProfile.TotalCommissionEarned : 0;

                        writer.WriteLine($"{accs.Username}|{accs.Password}|{accs.IsAffiliate}|{reg}|{niche}|{fol}|{comm}");
                    }
                }
            }
        }

        // ====================================================
        // populates accounts[] array with exisitng accounts
        // ====================================================

        public static void LoadCustomerAccounts(CustomerAccount[] accounts, ref int accountnums)
        {
            if (!File.Exists(AccFiles)) return;

            foreach (string line in File.ReadAllLines(AccFiles))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length >= 6 && accountnums < accounts.Length)
                {
                    CustomerAccount accs = new CustomerAccount(parts[0], parts[1]);
                    bool isAff = bool.Parse(parts[2]);
                    if (isAff)
                    {
                        accs.RestoreAffiliateState(parts[3], parts[4], double.Parse(parts[5]));
                        if (parts.Length == 7)
                        {
                            accs.AffiliateProfile.SetCommissionEarned(double.Parse(parts[6]));
                        }
                    }
                    accounts[accountnums++] = accs;
                }
            }
        }

        public static void SaveAffiliateVideos(CustomerAccount[] accounts, int accountnums)
        {
            using (StreamWriter writer = new StreamWriter(VideosFile, false))
            {
                for (int i = 0; i < accountnums; i++)
                {
                    CustomerAccount acc = accounts[i];
                    if (acc != null && !acc.IsGuest && acc.IsAffiliate)
                    {
                        CreatorProfile prof = acc.AffiliateProfile;
                        for (int v = 0; v < prof.VideoCount; v++)
                        {
                            AffiliateVideo vid = prof.Videos[v];
                            if (vid != null && vid.Stock > 0)
                            {
                                writer.WriteLine($"{acc.Username}|{vid.Product.ProdName}|{vid.VideoTitle}|{vid.Stock}");
                            }
                        }
                    }
                }
            }
        }

        public static void LoadAffiliateVideos(CustomerAccount[] accounts, int accountnums, Product[] catalog, int catalogCount)
        {
            if (!File.Exists(VideosFile)) return;

            foreach (string line in File.ReadAllLines(VideosFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 4)
                {
                    string username = parts[0];
                    string prodName = parts[1];
                    string fullTitle = parts[2];
                    int stock = int.Parse(parts[3]);

                    CustomerAccount targetAcc = null;
                    for (int i = 0; i < accountnums; i++)
                    {
                        if (accounts[i] != null && accounts[i].Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                        {
                            targetAcc = accounts[i];
                            break;
                        }
                    }

                    Product targetProd = null;
                    for (int i = 0; i < catalogCount; i++)
                    {
                        if (catalog[i] != null && catalog[i].ProdName.Equals(prodName, StringComparison.OrdinalIgnoreCase))
                        {
                            targetProd = catalog[i];
                            break;
                        }
                    }

                    if (targetAcc != null && targetAcc.IsAffiliate && targetProd != null && stock > 0)
                    {
                        targetAcc.AffiliateProfile.LoadVideo(new AffiliateVideo(targetProd, fullTitle, stock, true));
                    }
                }
            }
        }
        //=============================================
        //SAVES APP FEEDBACKS TO THE FEEDBACKS TXT FILE
        //=============================================


        public static void SaveAppFeedback(AppFeedback[] feedbacks, int feedbackCount)
        {
            using (StreamWriter writer = new StreamWriter(FeedbackFile, false))
            {
                for (int i = 0; i < feedbackCount; i++)
                {
                    AppFeedback fb = feedbacks[i];
                    if (fb != null)
                    {
                        string safeComment = fb.Comment.Replace("|", "/");
                        writer.WriteLine($"{fb.Username}|{fb.Role}|{fb.Rating}|{safeComment}|{fb.Timestamp:yyyy-MM-dd HH:mm:ss}");
                    }
                }
            }
        }

        //======================================================
        //LOADS APP FEEDBACK BY READING THE FILE (ADMIN ACCESS)
        //======================================================

        public static void LoadAppFeedback(AppFeedback[] feedbacks, ref int feedbackCount)
        {
            if (!File.Exists(FeedbackFile)) return;

            foreach (string line in File.ReadAllLines(FeedbackFile))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                string[] parts = line.Split('|');
                if (parts.Length == 5 && feedbackCount < feedbacks.Length)
                {
                    feedbacks[feedbackCount++] = new AppFeedback(
                        parts[0],
                        parts[1],
                        int.Parse(parts[2]),
                        parts[3],
                        DateTime.Parse(parts[4])
                    );
                }
            }
        }
    }
}