using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using IniParser;
using IniParser.Model;

namespace DatabaseContext.IniHelper
{
    public class IniConfigHelper
    {
        public static string iniPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data", "config.ini");
        public static string GetValue(string section, string key)
        {
            var Parser = new FileIniDataParser();
            IniData iniData = Parser.ReadFile(iniPath);
            return iniData[section][key];
        }
    }
}