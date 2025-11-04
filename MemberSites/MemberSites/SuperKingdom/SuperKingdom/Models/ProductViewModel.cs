namespace SuperKingdom.Models
{
    public class GameViewModel
    {
        public string VendorCode { get; set; }

        public string GameImagePath { get; set; }

        public string GameName { get; set; }

        public string GameCode { get; set; }

        public string GameUrl { get; set; }

        public string GameType { get; set; }

        public string JackpotValue { get; set; }
    }

    public class GP3DJackpotViewModel
    {
        public string VendorCode { get; set; }

        public decimal? Amount { get; set; }

        public decimal? Contribution { get; set; }

        public long GroupID { get; set; }

        public string GroupName { get; set; }

        public string SubGroupName { get; set; }
    }

    public class RandomJackpotDisplayViewModel
    {
        public string GameName { get; set; }

        public string Amount { get; set; }
    }
}