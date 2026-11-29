using System;
using System.Linq;
using System.Net;
using System.Text;
using System.Web;
using System.Xml.Linq;

// PriorityClient class: Calls the Task Priority Calculator (PriorityService.asmx) for the Default and Member pages.

namespace Assignment_6
{
    public static class PriorityClient
    {
        //Calls PriorityService.asmx over HTTP POST and returns the score, level and explanation
        public static string[] Calculate(HttpRequest request, int importance, int daysUntilDue, int estimatedHours)
        {
            //Builds the address from the current page so it works on localhost and on WebStrar
            Uri endpoint = new Uri(request.Url, VirtualPathUtility.ToAbsolute("~/PriorityService.asmx/CalculatePriority"));
            byte[] body = Encoding.UTF8.GetBytes("importance=" + importance + "&daysUntilDue=" + daysUntilDue + "&estimatedHours=" + estimatedHours);

            HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create(endpoint);
            webRequest.Method = "POST";
            webRequest.ContentType = "application/x-www-form-urlencoded";
            webRequest.ContentLength = body.Length;
            webRequest.Timeout = 10000;
            using (var stream = webRequest.GetRequestStream())
            {
                stream.Write(body, 0, body.Length);
            }

            using (var response = webRequest.GetResponse())
            using (var stream = response.GetResponseStream())
            {
                XDocument doc = XDocument.Load(stream);
                Func<string, string> value = name => doc.Root.Elements().First(x => x.Name.LocalName == name).Value;
                return new[] { value("Score"), value("Level"), value("Explanation") };
            }
        }
    }
}
