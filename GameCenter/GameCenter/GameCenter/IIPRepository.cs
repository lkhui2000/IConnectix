using IConnectix.GameCenter.DataModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IConnectix.GameCenter
{
    public interface IIPRepository
    {
        Result AddIPRecord(IPRecord record);

        //bool IPExists(string ipAddress);

        bool IPNotExistsOrExpiring(string ipAddress, TimeSpan timeSpan);

        bool IPActionExists(string code);

        Result AddIP(IP ip);

        Result AddIPAction(IPAction action);
    }
}
