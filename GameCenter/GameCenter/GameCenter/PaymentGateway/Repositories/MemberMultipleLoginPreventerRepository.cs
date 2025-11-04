using IConnectix.GameCenter.DataModels;
using System.Linq;

namespace IConnectix.GameCenter.Repositories
{
    public class MemberMultipleLoginPreventerRepository : IMemberMultipleLoginPreventerRepository
    {
        public MemberSessionObject GetMemberSession(int memberId)
        {
            using (var db = new GameCenterDBContext())
            {
                //return db.MemberLogins.Where(x => x.MemberCode == memberCode).Select(a => new MemberSessionObject() { SessionId = a.SessionId, MemberId = a.MemberId, MemberCode = a.MemberCode }).FirstOrDefault();

                var s = from a in db.MemberSessions
                        where a.MemberId == memberId
                        select new MemberSessionObject() { SessionId = a.SessionId, MemberId = a.MemberId, MemberCode = a.MemberCode, SiteName = a.SiteName };
                return s.FirstOrDefault();
            }
        }

        public void InsertMemberSession(MemberSessionObject obj)
        {
            using (var db = new GameCenterDBContext())
            {
                var s = db.MemberSessions.Find(obj.MemberId, obj.SiteName);
                if (s == null)
                {
                    db.MemberSessions.Add(new MemberSession()
                    {
                        MemberCode = obj.MemberCode,
                        MemberId = obj.MemberId,
                        SessionId = obj.SessionId,
                        SiteName = obj.SiteName
                    });
                }
                else
                {
                    s.SessionId = obj.SessionId;
                }

                db.SaveChanges();
            }
        }
    }
}