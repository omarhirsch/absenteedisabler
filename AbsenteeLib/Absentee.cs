using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using VelocityAdapter;
using VelocityAdapter.Credential;


namespace AbsenteeLib
{
    public class Absentee
    {
        public static NLog.Logger MyLogger
        {
            get
            {
                if (myLogger == null)
                {
                    IdentivLogManager.LogManager.pathFileName = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\Hirsch\AbsenteeDisabler-" + Environment.UserName + ".txt";
                    IdentivLogManager.LogManager.maxSize = 10000000;
                    myLogger = IdentivLogManager.LogManager.Instance.GetCurrentClassLogger();
                }
                return myLogger;
            }
        }




        public static NLog.Logger myLogger = null;

        DateTime checkTime = DateTime.Now;

        private string sql = @"SELECT credentialid
FROM userCredentials
WHERE LimitingRule = 3 and fDeactivated = 0 AND isTemplate = 0 
AND DATEDIFF(DAY, LastAccess, GETDATE()) > Count AND LastAccess <> '1900-01-01 00:00:00.000'";

        public Absentee(DateTime timeToCheck)
        {
            if (myLogger == null)
            {
                IdentivLogManager.LogManager.pathFileName = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData) + @"\Hirsch\AbsenteeDisabler-" + Environment.UserName + ".txt";
                IdentivLogManager.LogManager.maxSize = 10000000;
                myLogger = IdentivLogManager.LogManager.Instance.GetCurrentClassLogger();
            }

            checkTime = timeToCheck;


            Assembly assm = typeof(Absentee).Assembly;
            AssemblyName name = assm.GetName();
            myLogger.Info("AbsenteeDisabler Lib Version: " + name.Version.ToString());
        }
        public bool keepGoing = true;
        private List<int> credentialsToDisable = new List<int>();

        public void Run()
        {

            int credentialId = -1;
            DateTime lastRun = DateTime.Now.AddDays(-30);
            bool firstPass = true;

            while (keepGoing)
            {
                try
                {
                    TimeSpan ts = DateTime.Now - lastRun;

                    if ((DateTime.Now.Hour == checkTime.Hour && DateTime.Now.Minute == checkTime.Minute && ts.TotalMinutes > 30)
                        || firstPass)
                    {
                        lastRun = DateTime.Now;
                        if (firstPass)
                        {
                            myLogger.Info("Checking absentees for the first time");
                            firstPass = false;
                        }
                        myLogger.Info("Checking for absentees");
                        credentialsToDisable.Clear();
                        EnsureConnection();
                        ISQLConnect conn = null;
                        try
                        {
                            conn = _velServer.getConn();
                            SqlCommand cmd = conn.Connection.CreateCommand();
                            cmd.CommandText = sql;
                            using (SqlDataReader rdr = cmd.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    credentialId = Convert.ToInt32(rdr[0]);
                                    credentialsToDisable.Add(credentialId);

                                }
                            }
                            foreach (int cred in credentialsToDisable)
                            {
                                try
                                {

                                    myLogger.Info("Disabling credential: " + cred);
                                    ICredential c = _velServer.GetCredentialByID(cred);
                                    c.fDeactivated = true;
                                    c.Update();
                                }
                                catch(Exception ex2)
                                {
                                    myLogger.Info(ex2.ToString());
                                    continue;
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            myLogger.Info(ex.Message);
                            continue;
                        }



                    }
                }
                catch (Exception ex)
                {
                    myLogger.Error(ex.ToString());
                }
                System.Threading.Thread.Sleep(60000);
            }
        }

        public void logSomething(string message)
        {
            myLogger.Info(message);
        }

        private VelocityServer _velServer = new VelocityServer();
        public void EnsureConnection()
        {
            // try for 5 minutes 
            DateTime dtStart = DateTime.Now;
            TimeSpan ts = DateTime.Now - dtStart;
            try
            {
                while (_velServer.IsConnected == false && ts.TotalMinutes < 3)
                {
                    _velServer.AssemblyVersion = $"i1h2t{DateTime.Now.Hour}3f4u5";
                    try
                    {
                        _velServer.Connect();
                    }
                    catch (Exception ex)
                    {
                        ts = DateTime.Now - dtStart;
                        if (ts.TotalMinutes >= 5)
                        {
                            throw new Exception("Can't connect to Velocity: " + ex.Message);
                        }
                    }
                }
                if (_velServer.IsConnected)
                {
                    myLogger.Info("Connected to Velocity");
                }
                else
                {
                    throw new Exception("Can't connect to Velocity");
                }
            }
            catch (Exception ex)
            {
                myLogger.Info(ex.ToString());
                throw new Exception("Error connecting to velocity. see logs");
            }
        }
    }

}
