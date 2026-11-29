using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Web.Optimization;
using System.Web.Routing;
using System.Web.Security;
using System.Web.SessionState;
using System.Security.Principal;
using System.Xml;
using TaskNotes.PartC;

namespace Assignment_6
{
    public class Global : HttpApplication
    {
        void Application_Start(object sender, EventArgs e)
        {
            // Code that runs on application startup
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);
            Application["ActiveSessions"] = 0;

            //Member A: load the XML data files into application state
            LoadXmlFiles(Application);
        }

        //Following functions are code for the session handler
        //Logs a new session that was started
        protected void Session_Start(object sender, EventArgs e)
        {
            Session["Username"] = null;
            Session["IsLoggedIn"] = false;
            Session["SessionStarted"] = DateTime.Now;
            Session["TaskCount"] = 0;

            Application.Lock();
            Application["ActiveSessions"] = (int)Application["ActiveSessions"] + 1;
            Application.UnLock();
        }

        //Logsout sessions that ended
        protected void Session_End(object sender, EventArgs e)
        {
            Application.Lock();
            Application["ActiveSessions"] = (int)Application["ActiveSessions"] - 1;
            Application.UnLock();
        }

        //Gives the logged in user their roles from Users.xml so Web.config can allow or deny pages by role
        protected void Application_PostAuthenticateRequest(object sender, EventArgs e)
        {
            if (User != null && User.Identity.IsAuthenticated && User.Identity is FormsIdentity)
            {
                Context.User = new GenericPrincipal(User.Identity, UserStore.GetRoles(User.Identity.Name));
            }
        }

        //Keeps the session username in step with the login cookie (the session can expire before the login does)
        protected void Application_PostAcquireRequestState(object sender, EventArgs e)
        {
            if (Context.Session == null || User == null || !User.Identity.IsAuthenticated) return;
            if (Session["Username"] == null)
            {
                Session["Username"] = User.Identity.Name;
                Session["IsLoggedIn"] = true;
            }
        }

        // ------------------------------------------------------------------
        // Member C: Application_Error (logs to App_Data/ErrorLog.xml via ErrorLogger)
        // ------------------------------------------------------------------
        protected void Application_Error(object sender, EventArgs e)
        {
            Exception error = Server.GetLastError();
            if (error == null) return;
            string id = "unavailable";
            try { id = ErrorLogger.Log(Context, error); }
            catch (Exception logError)
            {
                // Do not recursively throw if IIS denies App_Data write access.
                System.Diagnostics.Trace.TraceError("Part C error logging failed: {0}", logError.GetType().Name);
            }
            // Let ASMX return its SOAP fault to service callers. The error is still logged.
            if (Request.Path.EndsWith(".asmx", StringComparison.OrdinalIgnoreCase)) return;
            Server.ClearError();
            Response.Clear();
            Response.StatusCode = 500;
            Response.TrySkipIisCustomErrors = true;
            Response.ContentType = "text/html";
            Response.Write("<!doctype html><html><head><title>TaskNotes error</title></head><body><h1>Request could not be completed</h1><p>Error reference: " + HttpUtility.HtmlEncode(id) + "</p><p>" + (id == "unavailable" ? "Logging failed. Check App_Data write permission." : "The error was recorded in App_Data/ErrorLog.xml.") + "</p><a href='" + HttpUtility.HtmlAttributeEncode(VirtualPathUtility.ToAbsolute("~/Default.aspx")) + "'>Return to home page</a></body></html>");
            CompleteRequest();
        }

        // ------------------------------------------------------------------
        // Member A: XML file loader
        // On startup every XML file the app needs is checked. Missing files are
        // created with default content, then each file is loaded into an
        // XmlDocument and cached in Application state so pages can read it
        // without going back to disk:
        //     Application["Users.xml"], Application["Tasks.xml"], Application["ErrorLog.xml"]
        // Passwords in Users.xml are stored encrypted with SecurityLib.dll.
        // ------------------------------------------------------------------
        public static readonly string[] XmlFiles = { "~/Users.xml", "~/App_Data/Tasks.xml", "~/App_Data/ErrorLog.xml" };

        public static void LoadXmlFiles(HttpApplicationState app)
        {
            var status = new List<string>();

            app.Lock();
            try
            {
                foreach (string virtualPath in XmlFiles)
                {
                    string fileName = VirtualPathUtility.GetFileName(virtualPath);
                    string path = HostingEnvironment.MapPath(virtualPath);
                    try
                    {
                        bool created = false;
                        if (!File.Exists(path))
                        {
                            Directory.CreateDirectory(Path.GetDirectoryName(path));
                            CreateDefaultFile(fileName, path);
                            created = true;
                        }

                        var doc = new XmlDocument();
                        doc.Load(path);
                        app[fileName] = doc;

                        int count = doc.DocumentElement == null ? 0 : doc.DocumentElement.ChildNodes.Count;
                        status.Add(fileName + ": loaded " + count + " record(s)" + (created ? " (created with defaults)" : ""));
                    }
                    catch (Exception ex)
                    {
                        //A broken file should not stop the whole application from starting
                        app[fileName] = null;
                        status.Add(fileName + ": FAILED to load - " + ex.Message);
                    }
                }

                app["XmlLoadStatus"] = status;
                app["XmlLoadedAt"] = DateTime.Now;
            }
            finally
            {
                app.UnLock();
            }
        }

        //Writes the default content for a missing XML file
        private static void CreateDefaultFile(string fileName, string path)
        {
            var settings = new XmlWriterSettings { Indent = true };
            using (XmlWriter w = XmlWriter.Create(path, settings))
            {
                w.WriteStartDocument();
                switch (fileName)
                {
                    case "Users.xml":
                        //Default TA account required for grading; password is encrypted with SecurityLib.dll
                        w.WriteStartElement("Users");
                        w.WriteStartElement("User");
                        w.WriteElementString("Username", "TA");
                        w.WriteElementString("PasswordHash", SecurityLib.Crypto.Encrypt("Cse445!"));
                        w.WriteStartElement("Roles");
                        w.WriteElementString("Role", "Administrator");
                        w.WriteEndElement();
                        w.WriteEndElement();
                        w.WriteEndElement();
                        break;

                    case "Tasks.xml":
                        w.WriteStartElement("Tasks");
                        WriteTask(w, "1", "TA", "Finish CSE 445 assignment 6", "2026-12-04");
                        WriteTask(w, "2", "TA", "Pay electricity bill", "2026-12-01");
                        WriteTask(w, "3", "TA", "Dentist appointment", "2026-12-10");
                        w.WriteEndElement();
                        break;

                    case "ErrorLog.xml":
                        w.WriteStartElement("errors");
                        w.WriteEndElement();
                        break;

                    default:
                        w.WriteStartElement(Path.GetFileNameWithoutExtension(fileName));
                        w.WriteEndElement();
                        break;
                }
                w.WriteEndDocument();
            }
        }

        private static void WriteTask(XmlWriter w, string id, string owner, string title, string due)
        {
            w.WriteStartElement("Task");
            w.WriteAttributeString("id", id);
            w.WriteElementString("Owner", owner);
            w.WriteElementString("Title", title);
            w.WriteElementString("DueDate", due);
            w.WriteEndElement();
        }
    }
}
