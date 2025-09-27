using System;
using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ClassLibraryBusinessDataLAyer_DVLD.Project_;
using System.Windows.Forms;

namespace WindowsFormsPresentationLayer_DVLD_
{
    static public class clsUserSettings
    {
        static public clsUser CurrentUser;

        public static bool SavedUserInfoInWindowsRegistry(string Name, string Password)
        {
            string Path = @"HKEY_CURRENT_USER\Software\DVLD_Project_Login";
            string ValueName = "UserName";
            string ValueName1 = "Password";
            try
            {
                if (Name == "" || Password == "")
                {
                    Registry.SetValue(Path,ValueName,"",RegistryValueKind.String);
                    Registry.SetValue(Path,ValueName1,"",RegistryValueKind.String);
                    return true;
                }

                Registry.SetValue(Path, ValueName,Name, RegistryValueKind.String);
                Registry.SetValue(Path, ValueName1,Password, RegistryValueKind.String);

            }
            catch(Exception ex) {MessageBox.Show(ex.Message,"Error",MessageBoxButtons.OK,MessageBoxIcon.Error); return false;} 
            return true;
        }
        public static bool RememberPasswordAndUserName(string UserName, string Password)
        {
            try
            {
                string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();
                string FilePath = CurrentDirectory + "\\data.txt";

                if ( UserName == "")
                {
                    File.Delete(FilePath);
                    return true;
                }
                string Data = UserName + "//##//" + Password;
                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    writer.WriteLine(Data);
                    return true;

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred : " + ex.Message);
                return false;
            }
        }

        static public bool GetUserDataFromWindowsRegistry(ref string UserName,ref string Password)
        {
            string Path = @"HKEY_CURRENT_USER\Software\DVLD_Project_Login";

            string valueName1 = "UserName";
            string valueName2 = "Password";

            try
            {
                UserName = Registry.GetValue(Path, valueName1, null) as string;
                Password = Registry.GetValue(Path, valueName2, null) as string;
                if (UserName == "" || Password == "")
                {
                    return false;
                }

            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return false; }
            return true;

        }
        static public bool GetStoredData(ref string UserName, ref string Password)
        {
            try
            {
                string CurrentDirectory = System.IO.Directory.GetCurrentDirectory();
                string FilePath = CurrentDirectory + "\\data.txt";
                if (File.Exists(FilePath))
                {
                    using (StreamReader reader = new StreamReader(FilePath))
                    {

                        string Line = "";

                        while ((Line = reader.ReadLine()) != null)
                        {
                            string[] Result = Line.Split(new string[] { "//##//" }, StringSplitOptions.None);
                            UserName = Result[0];
                            Password = Result[1];

                        }
                        return true;
                    }

                }
                else
                {
                    return false;

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("an error occurred " + ex.Message);
                return false;
            }





        }
    }
}
