using System;

namespace BuyNaBai
{
    public class AppFeedback
    {
        private string username;
        private string role;
        private int rating;
        private string comment;
        private DateTime timestamp;

        public AppFeedback(string username, string role, int rating, string comment, DateTime timestamp) //The "elements" that a feedback contains
        {
            this.username = username;
            this.role = role;
            this.rating = rating;
            this.comment = comment;
            this.timestamp = timestamp;
        }

        public string Username => username;
        public string Role => role;
        public int Rating => rating;
        public string Comment => comment;
        public DateTime Timestamp => timestamp;
    }
}