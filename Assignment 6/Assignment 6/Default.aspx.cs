using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml;
using System.Xml.Linq;
using SecurityLib;
using TaskNotes.PartC;

namespace Assignment_6
{
    public partial class _Default : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            ShowLoginStatus();
            ShowXmlStatus();

            if (!IsPostBack)
            {
                txtPlanDue.Text = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");
                txtDateTime.Text = DateTime.Now.ToString("yyyy-MM-ddTHH:mm");
                txtRememberName.Text = RememberedProfile.Read(Context);
                chkRemember.Checked = txtRememberName.Text.Length > 0;
            }
        }

        //Shows the session and cookie values after any button on this request has changed them
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
            ShowSession();
            string remembered = RememberedProfile.Read(Context);
            lblProfileState.Text = HttpUtility.HtmlEncode(
                "Session profile username: " + (Session[RememberedProfile.SessionKey] as string ?? "(none)") +
                " | Remembered username cookie: " + (remembered == "" ? "(none)" : remembered) +
                ". Cookie changes show after the next request.");
        }

        //Shows who is logged in and their roles from Users.xml
        private void ShowLoginStatus()
        {
            if (Request.IsAuthenticated)
            {
                string name = User.Identity.Name;
                string[] roles = new[] { "Administrator", "Staff", "User" }
                    .Where(r => UserStore.IsInRole(name, r)).ToArray();
                lblLoginStatus.Text = "Signed in as <strong>" + HttpUtility.HtmlEncode(name) + "</strong>" +
                    (roles.Length > 0 ? " (" + string.Join(", ", roles) + ")" : "");
            }
            else
            {
                lblLoginStatus.Text = "You are not signed in. Login or sign up to use the Member page.";
            }
        }

        //Plan a Task button: gets the category, priority and due dates from the three services
        protected void btnPlan_Click(object sender, EventArgs e)
        {
            string title = txtPlanTitle.Text.Trim();
            DateTime due;
            int hours;
            int importance = int.Parse(ddlPlanImportance.SelectedValue);

            if (title.Length == 0)
            {
                lblPlanResult.Text = "Enter a task title.";
                return;
            }
            if (!DateTime.TryParse(txtPlanDue.Text, out due))
            {
                lblPlanResult.Text = "Enter a due date.";
                return;
            }
            if (!int.TryParse(txtPlanHours.Text, out hours) || hours < 1 || hours > 100)
            {
                lblPlanResult.Text = "Estimated hours must be a whole number from 1 to 100.";
                return;
            }
            int daysUntilDue = (due.Date - DateTime.Today).Days;
            if (daysUntilDue < -365 || daysUntilDue > 3650)
            {
                lblPlanResult.Text = "Due date must be within one year in the past and ten years in the future.";
                return;
            }

            var result = new StringBuilder();
            result.Append("<strong>" + HttpUtility.HtmlEncode(title) + "</strong><br />");

            //Task Categorizer (Brian)
            TaskCategorizerService.TaskCategorizerClient categorizer = new TaskCategorizerService.TaskCategorizerClient();
            try
            {
                result.Append("Category: " + HttpUtility.HtmlEncode(categorizer.CategorizeTask(title)) + "<br />");
                categorizer.Close();
            }
            catch (Exception ex)
            {
                categorizer.Abort();
                result.Append("Category: service unavailable (" + HttpUtility.HtmlEncode(ex.Message) + ")<br />");
            }

            //Task Priority Calculator (Farzad)
            try
            {
                string[] priority = CallPriorityService(importance, daysUntilDue, hours);
                result.Append("Priority: " + HttpUtility.HtmlEncode(priority[0] + " / 100, " + priority[1]) + "<br />");
            }
            catch (Exception ex)
            {
                result.Append("Priority: service unavailable (" + HttpUtility.HtmlEncode(ex.Message) + ")<br />");
            }

            //Recurring Task Scheduler (Steven)
            string repeat = rblPlanRepeat.SelectedValue;
            if (repeat == "none")
            {
                result.Append("Due: " + due.ToString("ddd, MMM d, yyyy") + " (does not repeat)");
            }
            else
            {
                TaskScheduler.ServiceClient scheduler = new TaskScheduler.ServiceClient();
                try
                {
                    DateTime[] dates = scheduler.GetOccurrences(due, repeat, 3);
                    result.Append("Repeats " + repeat + ". Next due dates: " +
                        string.Join(", ", dates.Select(d => d.ToString("ddd, MMM d, yyyy"))));
                    scheduler.Close();
                }
                catch (Exception ex)
                {
                    scheduler.Abort();
                    result.Append("Due dates: service unavailable (" + HttpUtility.HtmlEncode(ex.Message) + ")");
                }
            }

            lblPlanResult.Text = result.ToString();
        }

        //TryIt - Brian Kimari Mwangi

        //Encrypt button for the DLL
        protected void btnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                txtCipher.Text = Crypto.Encrypt(txtPlain.Text);
                lblCrypto.Text = "Encrypted with AES-256. Encrypt the same text again and the result changes (random IV).";
            }
            catch (Exception ex)
            {
                lblCrypto.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Decrypt button for the DLL
        protected void btnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                lblCrypto.Text = "Decrypted text: " + HttpUtility.HtmlEncode(Crypto.Decrypt(txtCipher.Text));
            }
            catch (CryptographicException)
            {
                lblCrypto.Text = "!Could not decrypt - text is not valid encrypted data!";
            }
            catch (ArgumentException ex)
            {
                lblCrypto.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Reload button for the Global.asax XML loader
        protected void btnReloadXml_Click(object sender, EventArgs e)
        {
            Global.LoadXmlFiles(Application);
            ShowXmlStatus();
        }

        //Shows the tasks in Tasks.xml that Global.asax loaded into Application state
        protected void btnShowTasks_Click(object sender, EventArgs e)
        {
            XmlDocument doc = Application["Tasks.xml"] as XmlDocument;
            if (doc == null)
            {
                lblXmlContent.Text = "Tasks.xml is not loaded.";
                return;
            }

            lblXmlContent.Text = "Tasks.xml:";
            foreach (XmlNode task in doc.SelectNodes("/Tasks/Task"))
            {
                string title = task.SelectSingleNode("Title")?.InnerText ?? "";
                string due = task.SelectSingleNode("DueDate")?.InnerText ?? "";
                string owner = task.SelectSingleNode("Owner")?.InnerText ?? "";
                lblXmlContent.Text += "<br />" + HttpUtility.HtmlEncode(title + " - due " + due + " (" + owner + ")");
            }
        }

        //Task Categorizer button: categorizes the text the user typed
        protected void btnCategorize_Click(object sender, EventArgs e)
        {
            TaskCategorizerService.TaskCategorizerClient client = new TaskCategorizerService.TaskCategorizerClient();

            try
            {
                lblCategory.Text = "Category: " + HttpUtility.HtmlEncode(client.CategorizeTask(txtTask.Text));
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCategory.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Categorizes every task title in Tasks.xml (loaded by Global.asax) in one service call
        protected void btnCategorizeAll_Click(object sender, EventArgs e)
        {
            XmlDocument doc = Application["Tasks.xml"] as XmlDocument;
            if (doc == null)
            {
                lblCategory.Text = "Tasks.xml is not loaded.";
                return;
            }

            string[] titles = doc.SelectNodes("/Tasks/Task/Title")
                                 .Cast<XmlNode>()
                                 .Select(n => n.InnerText)
                                 .ToArray();

            TaskCategorizerService.TaskCategorizerClient client = new TaskCategorizerService.TaskCategorizerClient();

            try
            {
                string[] categories = client.CategorizeTasks(titles);
                lblCategory.Text = "Tasks from Tasks.xml:";
                for (int i = 0; i < titles.Length && i < categories.Length; i++)
                {
                    lblCategory.Text += "<br />" + HttpUtility.HtmlEncode(titles[i]) + " &rarr; " + HttpUtility.HtmlEncode(categories[i]);
                }
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCategory.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Lists every category the service can return
        protected void btnCategories_Click(object sender, EventArgs e)
        {
            TaskCategorizerService.TaskCategorizerClient client = new TaskCategorizerService.TaskCategorizerClient();

            try
            {
                lblCategory.Text = "Categories: " + HttpUtility.HtmlEncode(string.Join(", ", client.GetCategories()));
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblCategory.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Writes the load result of each XML file that Global.asax stored in Application state
        private void ShowXmlStatus()
        {
            var status = Application["XmlLoadStatus"] as List<string>;
            if (status == null)
            {
                lblXmlStatus.Text = "XML files have not been loaded.";
                return;
            }
            lblXmlStatus.Text = "Loaded at: " + Application["XmlLoadedAt"] + "<br />" +
                                string.Join("<br />", status.Select(HttpUtility.HtmlEncode));
        }

        //TryIt - Steven Orozco

        //Submit function for the captcha
        protected void btnCaptcha_Click(object sender, EventArgs e)
        {
            lblCaptcha.Text = CaptchaTryIt.IsValidCode() ? "Captcha correct" : "Captcha incorrect";
        }

        //Shows the values the session handler in Global.asax set up
        private void ShowSession()
        {
            lblSession.Text =
                "Session ID: " + Session.SessionID + "<br />" +
                "Username: " + HttpUtility.HtmlEncode(Session["Username"] as string ?? "(not logged in)") + "<br />" +
                "IsLoggedIn: " + Session["IsLoggedIn"] + "<br />" +
                "SessionStarted: " + Session["SessionStarted"] + "<br />" +
                "Active sessions: " + Application["ActiveSessions"];
        }

        //Task Scheduler Button given the date and frequency returns the next 3 dates
        protected void btnSchedule_Click(object sender, EventArgs e)
        {
            DateTime userDate;
            if (!DateTime.TryParse(txtDateTime.Text, out userDate))
            {
                lblScheduledDates.Text = "Enter a date and time.";
                return;
            }

            TaskScheduler.ServiceClient client = new TaskScheduler.ServiceClient();

            try
            {
                DateTime[] result = client.GetOccurrences(userDate, rblOptions.SelectedValue, 3);
                lblScheduledDates.Text = "Next three scheduled dates:";
                for (int i = 0; i < result.Length; i++)
                {
                    lblScheduledDates.Text += "<br />" + result[i].ToString();
                }
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblScheduledDates.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Gets the next occurence of a scheduled task given a date and frequency
        //DATE MUST BE BEFORE TODAY
        protected void btnNextDate_Click(object sender, EventArgs e)
        {
            DateTime userDate;
            if (!DateTime.TryParse(txtDateTime.Text, out userDate))
            {
                lblScheduledDates.Text = "Enter a date and time.";
                return;
            }
            if (userDate >= DateTime.Today)
            {
                lblScheduledDates.Text = "!Date must be before today!";
                return;
            }

            TaskScheduler.ServiceClient client = new TaskScheduler.ServiceClient();

            try
            {
                DateTime result = client.GetNextOccurrence(userDate, rblOptions.SelectedValue);
                lblScheduledDates.Text = "Next occurrence: " + result.ToString();
                client.Close();
            }
            catch (Exception ex)
            {
                client.Abort();
                lblScheduledDates.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //TryIt - Farzad

        //Saves the username in session and, if checked, in the 30-day cookie
        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                RememberedProfile.Save(Context, txtRememberName.Text.Trim(), chkRemember.Checked);
                lblProfile.Text = "Profile saved. Refresh to see the new cookie. No login was performed.";
            }
            catch (ArgumentException ex)
            {
                lblProfile.Text = HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Removes the session profile and expires the cookie
        protected void btnClearProfile_Click(object sender, EventArgs e)
        {
            RememberedProfile.Clear(Context);
            txtRememberName.Text = "";
            chkRemember.Checked = false;
            lblProfile.Text = "Profile cleared and cookie expired. Refresh to check.";
        }

        //Deliberate unhandled error for the Application_Error handler in Global.asax
        protected void btnTestError_Click(object sender, EventArgs e)
        {
            throw new InvalidOperationException("Controlled test of the Global.asax error handler.");
        }

        //Task Priority Calculator button
        protected void btnPriority_Click(object sender, EventArgs e)
        {
            int importance, days, hours;
            if (!int.TryParse(txtImportance.Text, out importance) || !int.TryParse(txtDays.Text, out days) || !int.TryParse(txtHours.Text, out hours))
            {
                lblPriority.Text = "Enter whole numbers in every field.";
                return;
            }
            if (importance < 1 || importance > 5 || days < -365 || days > 3650 || hours < 1 || hours > 100)
            {
                lblPriority.Text = "Use importance 1-5, days -365 to 3650, and hours 1-100.";
                return;
            }

            try
            {
                string[] result = CallPriorityService(importance, days, hours);
                lblPriority.Text = HttpUtility.HtmlEncode(result[0] + " / 100 - " + result[1] + ". " + result[2]);
            }
            catch (Exception ex)
            {
                lblPriority.Text = "Service call failed: " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        //Calls PriorityService.asmx over HTTP POST and returns the score, level and explanation
        private string[] CallPriorityService(int importance, int daysUntilDue, int estimatedHours)
        {
            //Builds the address from the current page so it works on localhost and on WebStrar
            Uri endpoint = new Uri(Request.Url, ResolveUrl("~/PriorityService.asmx/CalculatePriority"));
            byte[] body = Encoding.UTF8.GetBytes("importance=" + importance + "&daysUntilDue=" + daysUntilDue + "&estimatedHours=" + estimatedHours);

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(endpoint);
            request.Method = "POST";
            request.ContentType = "application/x-www-form-urlencoded";
            request.ContentLength = body.Length;
            request.Timeout = 10000;
            using (var stream = request.GetRequestStream())
            {
                stream.Write(body, 0, body.Length);
            }

            using (var response = request.GetResponse())
            using (var stream = response.GetResponseStream())
            {
                XDocument doc = XDocument.Load(stream);
                Func<string, string> value = name => doc.Root.Elements().First(x => x.Name.LocalName == name).Value;
                return new[] { value("Score"), value("Level"), value("Explanation") };
            }
        }
    }
}
