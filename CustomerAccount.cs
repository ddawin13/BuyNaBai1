using System;
using static BuyNaBai.Program;

namespace BuyNaBai
{
    public class CustomerAccount
    {
        private string username;
        private string password;
        private bool isGuest;
        private bool isAffiliate;
        private CreatorProfile affiliateProfile;
        private Cart activeCart;

        public CustomerAccount(string username, string password) // When registering
        {
            this.username = username;
            this.password = password;
            this.isGuest = false;
            this.isAffiliate = false;
            this.affiliateProfile = null;
            this.activeCart = new Cart();
        }
        
        //====================================================
        //  REGISTERED CUSTOMER ACCOUNT ( POST-REGISTRATION )
        //====================================================

        public CustomerAccount(string guestname) // When the user is just a guest
        {
            this.username = guestname;
            this.password = "";
            this.isGuest = true;
            this.isAffiliate = false;
            this.affiliateProfile = null;
            this.activeCart = new Cart();
        }

        public string Username => username;
        public string Password => password;
        public bool IsGuest => isGuest;
        public bool IsAffiliate => isAffiliate;
        public CreatorProfile AffiliateProfile => affiliateProfile;
        public Cart ActiveCart => activeCart;

        public bool ApplyForAffiliate(string region, string niche, double followers) //METHOD FOR APPLYING FOR AFFILIATE PROGRAM
        {
            CreatorProfile affiliate = new CreatorProfile(region, niche, followers);
            if (affiliate.validateEligibility()) //CHECKS FOR AFFILIATE PROGRAM ELIGIBILITY
            {
                this.affiliateProfile = affiliate;
                this.isAffiliate = true; //CHANGES THE STATUS TO AFFILIATE
                return true;
            }
            return false;
        }

        public void RestoreAffiliateState(string region, string niche, double followers)
        {
            this.affiliateProfile = new CreatorProfile(region, niche, followers);
            this.isAffiliate = true;
        }
    }
}