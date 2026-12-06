using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Helper
{
    public class Mails
    {
        public static void Send(string Host, int Port, string From, string To, string Subject, string Content, string _User, string _Password)
        {
            System.Net.ServicePointManager.SecurityProtocol = System.Net.SecurityProtocolType.Tls12;
            //create the mail message 
            MailMessage mail = new MailMessage();

            //set the addresses 
            mail.From = new MailAddress(From); //IMPORTANT: This must be same as your smtp authentication address.
            mail.To.Add(To);

            //set the content 
            mail.Subject = Subject;
            mail.Body = Content;
            mail.IsBodyHtml = true;
            //send the message 
            SmtpClient smtp = new SmtpClient(Host);

            //IMPORANT:  Your smtp login email MUST be same as your FROM address. 
            NetworkCredential Credentials = new NetworkCredential(_User, _Password);
            smtp.UseDefaultCredentials = false;
            smtp.Credentials = Credentials;
            smtp.Port = Port;    //alternative port number is 8889
            smtp.EnableSsl = false;
            smtp.Send(mail);
        }
    }

}
