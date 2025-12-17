using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CustomOTP
{
    class IniFile
    {
        private string path;

        public IniFile(string iniPath)
        {
            path = iniPath;
        }

        public void WriteValue(string section, string key, string value)
        {
            Dictionary<string, Dictionary<string, string>> iniData = ParseIni();
            if (!iniData.ContainsKey(section))
            {
                iniData[section] = new Dictionary<string, string>();
            }
            iniData[section][key] = value;

            SaveIni(iniData);
        }

        public string ReadValue(string section, string key)
        {
            Dictionary<string, Dictionary<string, string>> iniData = ParseIni();
            if (iniData.ContainsKey(section) && iniData[section].ContainsKey(key))
            {
                return iniData[section][key];
            }
            return null; // or throw an exception if key/section not found
        }

        private Dictionary<string, Dictionary<string, string>> ParseIni()
        {
            var result = new Dictionary<string, Dictionary<string, string>>();
            string currentSection = null;

            if (File.Exists(path))
            {
                foreach (var line in File.ReadAllLines(path))
                {
                    if (line.StartsWith("[") && line.EndsWith("]"))
                    {
                        currentSection = line.Trim(new char[] { '[', ']' });
                        result[currentSection] = new Dictionary<string, string>();
                    }
                    else if (currentSection != null)
                    {
                        var kvp = line.Split(new char[] { '=' }, 2);
                        if (kvp.Length == 2)
                        {
                            result[currentSection][kvp[0]] = kvp[1];
                        }
                    }
                }
            }
            return result;
        }

        private void SaveIni(Dictionary<string, Dictionary<string, string>> data)
        {
            using (StreamWriter sw = new StreamWriter(path))
            {
                foreach (var section in data)
                {
                    sw.WriteLine($"[{section.Key}]");
                    foreach (var key in section.Value)
                    {
                        sw.WriteLine($"{key.Key}={key.Value}");
                    }
                }
            }
        }
    }
}
