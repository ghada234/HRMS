using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Helper
{

    public class SMS
    {
        /// <summary>
        /// Send Free Messages
        /// </summary>
        /// <param name="_Mobile">Mobile Number</param>
        /// <param name="_Message">Message</param>
        /// <param name="_Sender">Sender Name Ex: From Microsoft</param>
        /// <returns></returns>
        public static string Send(string _Mobile, string _Message, string _Sender)
        {
            _Message = HttpUtility.UrlEncode(_Message);
            string senderName = HttpUtility.UrlEncode(_Sender);
            string strParameters = String.Format("UserName={0}&Password={1}&Recipients={2}&MessageText={3}&MessageType={4}&ClientMessageID={5}&ValidityPeriod={6}&SenderName={7}",
            "Usolutions2", "Usolutions2", _Mobile, _Message, "Text", 1, 2280, senderName);
            string path = "http://mps.egyptsms.com/HTTPInterface/Send.aspx" + "?" + strParameters;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(path);
            WebResponse responce = request.GetResponse();
            Stream smsvalue = responce.GetResponseStream();
            StreamReader sr = new StreamReader(smsvalue);
            string responsevalue = sr.ReadToEnd();
            return responsevalue;
        }
    }
}
