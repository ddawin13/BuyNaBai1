using System;

namespace BuyNaBai
{
    public class CreatorProfile
    {
        private string region;
        private string niche;
        private double followercount;
        private double totalCommissionEarned;
        private AffiliateVideo[] videos;
        private int videoCount;

        public CreatorProfile(string region, string niche, double followercount)
        {
            this.region = region;
            this.niche = niche;
            this.followercount = followercount;
            this.totalCommissionEarned = 0;
            this.videos = new AffiliateVideo[20];
            this.videoCount = 0;
        }

        public string Region => region;
        public string Niche => niche;
        public double Followercount => followercount;
        public double TotalCommissionEarned => totalCommissionEarned;
        public AffiliateVideo[] Videos => videos;
        public int VideoCount => videoCount;

        public void setNiche(string newNiche) => this.niche = newNiche; //METHOD USED FOR SETTING A NEW NICHE (CHANGING NICHE)
        public void AddCommission(double amount) => this.totalCommissionEarned += amount;
        public void SetCommissionEarned(double amount) => this.totalCommissionEarned = amount;

        public void AddOrUpdateVideo(Product product, string videoType, int stock)
        {
            string expectedTitle = $"{product.ProdName} - {videoType}";
            for (int i = 0; i < videoCount; i++)
            {
                if (videos[i].VideoTitle.Equals(expectedTitle, StringComparison.OrdinalIgnoreCase))
                {
                    videos[i].AddStock(stock);
                    return;
                }
            }

            if (videoCount < videos.Length)
            {
                videos[videoCount++] = new AffiliateVideo(product, videoType, stock);
            }
        }

        public void LoadVideo(AffiliateVideo vid)
        {
            if (videoCount < videos.Length)
            {
                videos[videoCount++] = vid;
            }
        }

        public void RemoveVideoAt(int index)
        {
            if (index < 0 || index >= videoCount) return;
            for (int i = index; i < videoCount - 1; i++)
            {
                videos[i] = videos[i + 1];
            }
            videos[--videoCount] = null;
        }

        public void CleanOutOfStockVideos() //METHOD USED FOR REMOVING VIDEOS WHEN STOCK HITS 0
        {
            for (int i = videoCount - 1; i >= 0; i--)
            {
                if (videos[i] != null && videos[i].Stock <= 0)
                {
                    RemoveVideoAt(i);
                }
            }
        }

        public bool validateEligibility() //METHOD USED FOR VERIFYING USER'S ELIGIBILITY FOR THE AFFILIATE PROGRAM BASED ON THEIR REGION
        {
            if (region.Equals("PH", StringComparison.OrdinalIgnoreCase) && followercount >= 600) return true;
            if (region.Equals("US", StringComparison.OrdinalIgnoreCase) && followercount >= 1000) return true;
            if (region.Equals("CHN", StringComparison.OrdinalIgnoreCase) && followercount >= 500) return true;
            if (region.Equals("ID", StringComparison.OrdinalIgnoreCase) && followercount >= 600) return true;
            return followercount >= 2000;
        }
    }
}