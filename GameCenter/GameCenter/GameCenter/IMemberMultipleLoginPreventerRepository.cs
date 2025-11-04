namespace IConnectix.GameCenter
{
    public interface IMemberMultipleLoginPreventerRepository
    {
        MemberSessionObject GetMemberSession(int memberId);

        void InsertMemberSession(MemberSessionObject obj);
    }

    public class MemberSessionObject
    {
        public int MemberId { get; set; }

        public string MemberCode { get; set; }

        public string SessionId { get; set; }

        public string SiteName { get; set; }
    }
}