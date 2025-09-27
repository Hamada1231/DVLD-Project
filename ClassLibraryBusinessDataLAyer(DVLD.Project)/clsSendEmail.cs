using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClassLibraryBusinessDataLAyer_DVLD.Project_
{
    public class clsSendEmail
    {


        static public async Task SendEmailAsync(clsLicense license,string Message)
        {


            try
            {
                
                // بيانات المستلم (صاحب الشهادة)
                string toEmail =  license.DriverInfo.Person.Email; // بريد المستلم
                string studentName = license.DriverInfo.Person.FirstName;           // اسم المستلم

                // بيانات المرسل
                string fromEmail =license.UserInfo.person.Email ;  // بريدك
                string password = license.UserInfo.Password;          // كلمة مرور بريدك (يفضل استخدام App Password)

                // إعداد الرسالة
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress(fromEmail, "Driving Licenses Section");
                mail.To.Add(toEmail);
                mail.Subject = "About Your Licenses";
                mail.Body = Message;
                mail.IsBodyHtml = false;


                using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                {
                    smtp.Credentials = new NetworkCredential(fromEmail, password);
                    smtp.EnableSsl = true;

                    // هنا نستخدم النسخة غير المتزامنة
                    await smtp.SendMailAsync(mail);
                 
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء الإرسال: " + ex.Message);
      
            }

        }
    }
}
