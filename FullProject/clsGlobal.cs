using DVLDBussinessLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace FullProject
{
    internal  class clsGlobal
    {
        public static clsUsers CurrentUser;

        public static void RememberInfo(string username,string password)
        {
            string path = "loginInfo.txt";

            string[] lines =
            {
                username,
                password
            };

            File.WriteAllLines(path, lines);
        }

        public static bool GetStoredInfo(ref string username, ref string password)
        {
            string path = "loginInfo.txt";

            if (File.Exists(path))
            {
                string[] lines = File.ReadAllLines(path);

                if (lines[0] != "")
                {
                    username = lines[0];
                    password = lines[1];
                    return true;
                }
                else { return false; }


            }
            return false;
        }
    }
}
