using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace AbsenteeDisabler
{

    public class Config
    {
        public string checkTime { get; set; }




        public static Config ReadConfig(string filePath)
        {
            if (!File.Exists(filePath))
            {
                // Return default configuration if the file does not exist
                throw new Exception("Missing config file");
            }

            try
            {
                string json = File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<Config>(json) ?? new Config();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error reading config file: " + ex.Message);
                return new Config();
            }
        }

        public static void WriteConfig(string filePath, Config config)
        {
            try
            {
                string json = JsonConvert.SerializeObject(config, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error writing config file: " + ex.Message);
            }
        }

    }
    class Helper
    {
    }
}
