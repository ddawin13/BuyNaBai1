using System;

namespace BuyNaBai
{
    public class AffiliateVideo
    {
        private Product product;
        private string videoTitle;
        private int stock;

        public AffiliateVideo(Product product, string videoType, int stock) //an object AffiliateVideo is created in memory and inside DataPersistence.SaveAffiliateVideo(), the video is then saved
            //inside a .txt file following the format below
        {
            this.product = product;
            this.videoTitle = $"{product.ProdName} - {videoType}";
            this.stock = stock;
        }

        public AffiliateVideo(Product product, string fullTitle, int stock, bool isLoaded) //Reads Datapersistence.LoadAffiliateVideos() from the .txt file and shows you the list of videos
        {
            this.product = product;
            this.videoTitle = fullTitle;
            this.stock = stock;
        }

        public Product Product => product;
        public string VideoTitle => videoTitle;
        public int Stock => stock;

        public void AddStock(int amount) => stock += amount; //When the affiliate exports an order from the cart with an existing video, this method prevents another duplicate video from being created
        // and Adds the stock to the original video instead

        public bool DeductStock(int qty) //Deducts the quantity from your stock when someone orders
        {
            if (qty > stock) return false; //This prevents people from ordering items that exceed the stock
            stock -= qty;
            return true;
        }
    }
}