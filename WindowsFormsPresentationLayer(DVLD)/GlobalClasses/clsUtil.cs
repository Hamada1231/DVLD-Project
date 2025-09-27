using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public class clsUtil
    {
        static private string GenerateGuid()
        {
            Guid newGuid=Guid.NewGuid();


            return newGuid.ToString();



        }

      static private bool CreateImageFolder(string Path)
        {
            if (!Directory.Exists(Path))
            {
                try
                {
                    Directory.CreateDirectory(Path);
                    return true;

                }
                catch (Exception ex) { 
                return false;
                }
            
            
            }

            return true;   



        }

      static  private string  ReplacePictureNameToGuid(string SourceFile)
        {
            string name = SourceFile;
            FileInfo file=new FileInfo(name);
            string Ext=file.Extension;
            return GenerateGuid() + Ext;
            


        }

        static public bool CopyPictureToProjectFolder(ref string Source )
        {
            string DestinationName = @"C:\My-DVLD-People-Images\";
            if (!CreateImageFolder(DestinationName))
            {

                return false;
            }
            string DestinationFile = DestinationName + ReplacePictureNameToGuid(Source);
            try
            {
                File.Copy(Source, DestinationFile, true);
            }
            catch (Exception ex) {

                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
            Source = DestinationFile;
            return true;

        }





    }
}
