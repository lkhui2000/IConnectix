using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using IConnectix.CommonLibrary.Extensions;




public class SqlDbChangeNotifier
{
    private string connectionString;
    private string query;
    private string name;
    private Func<string> queryfunc;
    private Func<SqlCommand> cmdfunc;
    private Action<string, string> notify;

    private bool started = false;

    public SqlDbChangeNotifier(string name, string conn, Action<string, string> notify, string query)
    {
        this.connectionString = conn;
        this.query = query;
        this.name = name;
        this.notify = notify;
    }

    public SqlDbChangeNotifier(string name, string conn, Action<string, string> notify, Func<string> queryfunc)
    {
        this.connectionString = conn;
        this.name = name;
        this.queryfunc = queryfunc;
        this.notify = notify;
    }

    public SqlDbChangeNotifier(string name, string conn, Action<string, string> notify, Func<SqlCommand> cmdfunc)
    {
        this.connectionString = conn;
        this.name = name;
        this.cmdfunc = cmdfunc;
        this.notify = notify;
    }

    public bool Started { get { return this.started; } }

    public void Start()
    {
        Action act = () =>
        {
            using (var conn = new SqlConnection(this.connectionString))
            {
                var minDate = DateTime.UtcNow.AddDays(-1);
                var query = this.queryfunc == null ? this.query : queryfunc.Invoke();
                //var cmd = new SqlCommand(query, conn);
                var cmd = this.cmdfunc == null ? new SqlCommand(query, conn) : cmdfunc.Invoke();
                if (this.cmdfunc != null)
                {
                    cmd.Connection = conn;
                }
                cmd.Notification = null;


                var sd = new SqlDependency(cmd);
                sd.OnChange += sd_OnChange;
                if (conn.State == ConnectionState.Closed)
                    conn.Open();

                cmd.ExecuteReader();
            }
            this.started = true;
        };
        act.TryCatchLog("SqlDbChangeNotifier(" + this.name + ") failed to start.");
    }

    public void Stop()
    {
        this.started = false;
    }

    private void sd_OnChange(object sender, SqlNotificationEventArgs e)
    {
        //e.Info == SqlNotificationInfo.Update
        //e.Source == SqlNotificationSource.Unknown
        //e.Type == SqlNotificationType.Change

        if (!this.started) return;

        this.Start();

        if (e.Info.In(SqlNotificationInfo.Invalid, SqlNotificationInfo.Unknown, SqlNotificationInfo.Error))
        {
            Func<Exception> fe = () =>
            {
                var ex = new Exception(String.Format("SqlDbChangeNotifier(name:{0}, query:{1}, info:{2})", this.name, this.queryfunc == null ? this.query : queryfunc.Invoke(), e.Info.ToString()));
                ex.LogIt("SqlDependency Change Error");
                return ex;
            };
            fe.GetCache(this.name + e.Info.ToString(), slidingExpiration: TimeSpan.FromMinutes(3));
            return;
        }

        Action act = () =>
        {
            notify(this.name, e.Info.ToString());
        };
        act.TryCatchLog("SqlDbChangeNotifier(" + this.name + ") notify exception thrown.");

    }
}