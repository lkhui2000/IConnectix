using IConnectix.CommonLibrary.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter.GameListing
{
    public interface IGameListingProvider
    {
        IGameLisingAccount GetGameAccount(string name);
    }

    public interface IGameLisingAccount
    {
        GameCategory GetGameCategory(string categoryName);
    }

    public class GameCategory : ICultureNamable
    { 
        public string Name { get; set; }

        public string Names { get; set; }

        public List<Game> Games { get; set; }

    }

    public class Game : ICultureNamable
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Names { get; set; }

        public string URL { get; set; }

        public string ImageURL { get; set; }
    }
}
