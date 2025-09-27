using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WindowsFormsPresentationLayer_DVLD_
{
    public  class clsValidation
    {

      public  static bool ValidateEmail(string Email)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(Email);


        }
        private static bool ValidateInteger(string Number) {


            var pattern = @"^[0-9]*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(Number);

        }
        static private bool ValidateFloat(string Number) {

            var pattern = @"^[0-9]*(?:\.[0-9]*)?$";

            var regex = new Regex(pattern);

            return regex.IsMatch(Number);


        }
        static public bool IsString (string text){

            var pattern = @"^[A-Za-z]+$";

            var regex = new Regex(pattern);

            return regex.IsMatch(text);
        }

        static public bool IsNumber(string num)
        {

            return (ValidateInteger(num) || ValidateFloat(num));
        }

    }
}
