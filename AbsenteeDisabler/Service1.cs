using AbsenteeLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceProcess;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace AbsenteeDisabler
{
    public partial class Service1: ServiceBase
    {
        public Service1()
        {
            InitializeComponent();
        }


        public static Absentee abs;

        Config _config = null;
        
        protected override void OnStart(string[] args)
        {


            try
            {

                Absentee.MyLogger.Info("Service started");
                string configFileName = "absenteeconfig.json";

                // Get the directory of the executing assembly (the .exe file)
                string exeDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

                // Combine to get the full config file path
                string configFilePath = Path.Combine(exeDirectory, configFileName);

                // Config config = new Config() { checkTime = "20:00" };

                //Config.WriteConfig(configFilePath, config);


                _config = Config.ReadConfig(configFilePath);

                Absentee.MyLogger.Info("Config checkTime: " + _config.checkTime);
                DateTime dateTime = DateTime.Today.Add(TimeSpan.Parse(_config.checkTime));

                abs = new Absentee(dateTime);
                var thread = new Thread(abs.Run);
                thread.Start();


            }
            catch (Exception ex)
            {
                Absentee.myLogger.Info(ex.ToString());
            }


        }

        protected override void OnStop()
        {
            abs.keepGoing = false;
            Absentee.MyLogger.Info("Service stopped");
        }
    }
}
