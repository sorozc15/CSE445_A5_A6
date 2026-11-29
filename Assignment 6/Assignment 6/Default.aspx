<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="Assignment_6._Default" %>
<%@ Register Src="~/Controls/Captcha.ascx" TagPrefix="uc" TagName="Captcha" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row" aria-labelledby="aspnetTitle">
            <h1 id="aspnetTitle">TaskNotes - Team Task Manager</h1>
            <p class="lead">Plan your tasks: get a category, a priority score and the next due dates for repeating tasks.
                Sign up to keep your own task list on the Member page. Staff manage accounts on the Staff page.</p>
            <p>
                <asp:Label ID="lblLoginStatus" runat="server" />
            </p>
            <p>
                <a class="btn btn-primary" runat="server" href="~/Login.aspx">Login / Sign up</a>
                <a class="btn btn-outline-primary" runat="server" href="~/Member.aspx">Member Page</a>
                <a class="btn btn-outline-primary" runat="server" href="~/Staff.aspx">Staff Page</a>
            </p>
            <p>You are currently on this page:
                <a href="<%= Request.Url.AbsoluteUri %>"><%= Request.Url.AbsoluteUri %></a>
            </p>
        </section>

    <div>
        <h1>Plan a Task</h1>
        <p>Uses all three team services together: Task Categorizer (SVC), Task Priority Calculator (ASMX) and Recurring Task Scheduler (SVC).</p>
        Task title:<br />
        <asp:TextBox ID="txtPlanTitle" runat="server" Width="400" Text="Finish CSE 445 assignment 6" /><br />
        Due date:<br />
        <asp:TextBox ID="txtPlanDue" runat="server" TextMode="Date" /><br />
        Importance (1 = low, 5 = high):<br />
        <asp:DropDownList ID="ddlPlanImportance" runat="server">
            <asp:ListItem Text="1" Value="1" />
            <asp:ListItem Text="2" Value="2" />
            <asp:ListItem Text="3" Value="3" Selected="True" />
            <asp:ListItem Text="4" Value="4" />
            <asp:ListItem Text="5" Value="5" />
        </asp:DropDownList><br />
        Estimated hours:<br />
        <asp:TextBox ID="txtPlanHours" runat="server" Text="4" Width="80" /><br />
        Repeats:<br />
        <asp:RadioButtonList ID="rblPlanRepeat" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Does not repeat" Value="none" Selected="True" />
            <asp:ListItem Text="Daily" Value="daily" />
            <asp:ListItem Text="Weekly" Value="weekly" />
            <asp:ListItem Text="Monthly" Value="monthly" />
        </asp:RadioButtonList>
        <asp:Button ID="btnPlan" runat="server" Text="Plan Task" OnClick="btnPlan_Click" /><br />
        <asp:Label ID="lblPlanResult" runat="server" />
    </div>

    <div>
        <h1>Application and Components Summary Table</h1>
        <table class="table table-striped">
            <thead>
                <tr>
                    <th>Provider Name</th>
                    <th>Page and Component Type</th>
                    <th>Component Description</th>
                    <th>Methods (Input &rarr; Output)</th>
                    <th>Example Input &rarr; Expected Result</th>
                    <th>Location / TryIt</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>ASPX Page (Default)</td>
                    <td>Public home page: task planner that combines all three services, this directory table and a TryIt for every component.</td>
                    <td>Plan Task: title (string), due date, importance (1-5), hours (1-100), repeat (none / daily / weekly / monthly) &rarr; category, priority score and level, next due dates</td>
                    <td>"Pay electricity bill", due tomorrow, importance 4, 2 hours, Monthly &rarr; Category: Finance; Priority: 72 / 100, High; three monthly due dates starting tomorrow</td>
                    <td><a runat="server" href="~/Default.aspx">~/Default.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>ASPX Page (Login / Sign up)</td>
                    <td>Forms Security login with captcha. New users self-enroll with the Register button and get the User role. Pages that need a login redirect here automatically and return after login.</td>
                    <td>Username, password, captcha &rarr; login cookie and redirect<br /><code>bool UserStore.ValidateUser(string username, string password)</code><br /><code>bool UserStore.RegisterUser(string username, string password)</code><br /><code>void RememberedProfile.OnAuthenticatedLogin(HttpContext context, string username, bool rememberUsername)</code></td>
                    <td>TA / Cse445! with the correct captcha &rarr; logged in and sent to Default.aspx (or back to the page that asked for login)<br />Wrong password &rarr; "Invalid username or password."<br />Register "ab" &rarr; "Username must be 3-50 letters, digits, dots, dashes or underscores."</td>
                    <td><a runat="server" href="~/Login.aspx">~/Login.aspx</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>ASPX Page (Member)</td>
                    <td>Page for self-enrolled users: add tasks (category, priority and repeat dates come from the three services), complete or delete them, and change password. Only the User, Staff and Administrator roles can open it.</td>
                    <td><code>List&lt;TaskRecord&gt; TaskStore.GetTasks(string owner)</code><br /><code>int TaskStore.AddTask(TaskRecord task)</code><br /><code>bool TaskStore.MarkDone(string owner, int id)</code><br /><code>bool TaskStore.UpdateDueDate(string owner, int id, DateTime dueDate)</code><br /><code>bool TaskStore.DeleteTask(string owner, int id)</code><br /><code>bool UserStore.ChangePassword(string username, string currentPassword, string newPassword)</code></td>
                    <td>Add "Buy groceries", due in 30 days, importance 1, 1 hour &rarr; new row: Shopping, 8 (Low), Open<br />Complete a monthly task due Dec 1, 2026 &rarr; next due Jan 1, 2027<br />Wrong current password &rarr; "Current password is incorrect."</td>
                    <td><a runat="server" href="~/Member.aspx">~/Member.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>ASPX Page (Staff)</td>
                    <td>Administrative page: view users, edit roles, delete users and add staff. Only Administrator and Staff roles can open it.</td>
                    <td><code>List&lt;UserRecord&gt; UserStore.GetAllUsers()</code><br /><code>void UserStore.UpdateRoles(string username, string[] roles)</code><br /><code>void UserStore.DeleteUser(string username)</code><br /><code>bool UserStore.RegisterStaff(string username, string password)</code><br /><code>bool UserStore.IsInRole(string username, string role)</code></td>
                    <td>TA opens Staff.aspx &rarr; table of all users and roles<br />UpdateRoles("brian_test", { "User", "Staff" }) &rarr; brian_test can open Staff.aspx<br />A User-role account opens Staff.aspx &rarr; Login page with "Your account does not have access to that page."</td>
                    <td><a runat="server" href="~/Staff.aspx">~/Staff.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>XML Data Store</td>
                    <td>User accounts (username, encrypted password, roles) are read from and written to Users.xml.</td>
                    <td><code>&lt;User&gt;&lt;Username/&gt;&lt;PasswordHash/&gt;&lt;Roles&gt;&lt;Role/&gt;&lt;/Roles&gt;&lt;/User&gt;</code><br /><code>string[] UserStore.GetRoles(string username)</code></td>
                    <td>RegisterUser("brian_test", "pass123") &rarr; new &lt;User&gt; with an encrypted PasswordHash and Role User<br />IsInRole("TA", "Administrator") &rarr; true</td>
                    <td>~/Users.xml</td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>XML Data Store</td>
                    <td>Each member's tasks (title, due date, category, priority, repeat, done) are read from and written to Tasks.xml.</td>
                    <td><code>&lt;Task id=&quot;&quot;&gt;&lt;Owner/&gt;&lt;Title/&gt;&lt;DueDate/&gt;&lt;Category/&gt;&lt;Importance/&gt;&lt;Hours/&gt;&lt;Priority/&gt;&lt;Level/&gt;&lt;Repeat/&gt;&lt;Done/&gt;&lt;/Task&gt;</code></td>
                    <td>AddTask(...) for brian_test &rarr; new &lt;Task&gt; with the next free id and Owner brian_test<br />GetTasks("TA") &rarr; only TA's 3 sample tasks</td>
                    <td>~/App_Data/Tasks.xml</td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>DLL Function</td>
                    <td>Encryption and decryption library. Passwords are encrypted with AES-256 before they are saved in Users.xml and checked at login.</td>
                    <td><code>string Crypto.Encrypt(string plainText)</code><br /><code>string Crypto.Decrypt(string cipherText)</code><br /><code>bool Crypto.Matches(string plainText, string cipherText)</code></td>
                    <td>Encrypt("hello") &rarr; 44-character Base64 string, different every time, e.g. gxIlFNdXbevtgWoUeN03LYDjqoUjXTASuS9gdgpL1N0=<br />Decrypt(that string) &rarr; "hello"<br />Decrypt("abc123") &rarr; "!Could not decrypt - text is not valid encrypted data!"<br />Matches("Cse445!", TA's stored password) &rarr; true</td>
                    <td>~/bin/SecurityLib.dll (source: SecurityLib project) - <a href="#tryDll">TryIt</a></td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>Global.asax</td>
                    <td>XML loader: on application start, loads Users.xml, Tasks.xml and ErrorLog.xml into Application state and creates any missing file with default data.</td>
                    <td>No input (runs in Application_Start) &rarr; Application["Users.xml"], Application["Tasks.xml"], Application["ErrorLog.xml"] as XmlDocument, Application["XmlLoadStatus"] as List&lt;string&gt;<br /><code>void Global.LoadXmlFiles(HttpApplicationState app)</code></td>
                    <td>Fresh deploy &rarr; "Users.xml: loaded 3 record(s)", "Tasks.xml: loaded 3 record(s)", "ErrorLog.xml: loaded 0 record(s)"<br />Missing file &rarr; created with default data and marked "(created with defaults)"</td>
                    <td>~/Global.asax - <a href="#tryXml">TryIt</a></td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>SVC Service</td>
                    <td>Task Categorizer: returns a category (School, Work, Finance, Health, Home, Shopping, Personal or General) for a task description.</td>
                    <td><code>string CategorizeTask(string taskText)</code><br /><code>string[] CategorizeTasks(string[] tasks)</code><br /><code>string[] GetCategories()</code></td>
                    <td>CategorizeTask("Pay electricity bill") &rarr; "Finance"<br />CategorizeTask("Walk the dog") &rarr; "General"<br />CategorizeTasks({ "Buy groceries", "Dentist appointment" }) &rarr; { "Shopping", "Health" }<br />GetCategories() &rarr; School, Work, Finance, Health, Home, Shopping, Personal, General</td>
                    <td><a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website49/Page1/TaskCategorizer.svc">Deployment server</a> - <a href="#tryCategorizer">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>User Control</td>
                    <td>Captcha generator that can be used to verify real human users. Used on the Login page.</td>
                    <td>Text typed in the captcha box &rarr; true / false<br /><code>bool Captcha.IsValidCode()</code></td>
                    <td>Type the code shown in the image (any case) &rarr; true, "Captcha correct"<br />Any other text &rarr; false, "Captcha incorrect" and a new code</td>
                    <td>~/Controls/Captcha.ascx - <a href="#tryCaptcha">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>Global.asax</td>
                    <td>Session handler: initializes each session and keeps track of the number of active sessions.</td>
                    <td>New session &rarr; Session["Username"], Session["IsLoggedIn"], Session["SessionStarted"], Session["TaskCount"], Application["ActiveSessions"]<br /><code>void Session_Start(object sender, EventArgs e)</code><br /><code>void Session_End(object sender, EventArgs e)</code></td>
                    <td>Open the site in a new browser &rarr; IsLoggedIn: False, SessionStarted: current time, Active sessions goes up by 1</td>
                    <td>~/Global.asax - <a href="#trySession">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>SVC Service</td>
                    <td>Recurring Task Scheduler: given a date and frequency (daily, weekly, monthly) returns the upcoming dates, or the next occurrence of a task.</td>
                    <td><code>DateTime[] GetOccurrences(DateTime startDate, string pattern, int count)</code><br /><code>DateTime GetNextOccurrence(DateTime startDate, string pattern)</code></td>
                    <td>GetOccurrences(Dec 1, 2026 9:00 AM, "weekly", 3) &rarr; Dec 1, Dec 8, Dec 15, 2026 at 9:00 AM<br />GetOccurrences(Jan 31, 2026, "monthly", 3) &rarr; Jan 31, Feb 28, Mar 31, 2026<br />GetNextOccurrence(Nov 1, 2026, "weekly") &rarr; first weekly date on or after today (Nov 29, 2026 when run on Nov 29, 2026)</td>
                    <td><a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website49/Page10/Service.svc">Deployment server</a> - <a href="#tryScheduler">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>Cookie / Session</td>
                    <td>Remembers a username in a 30-day cookie and keeps a profile in session state. Used by the "Remember my username" box on the Login page. A remembered username never grants access.</td>
                    <td><code>void RememberedProfile.Save(HttpContext context, string username, bool remember)</code><br /><code>string RememberedProfile.Read(HttpContext context)</code><br /><code>void RememberedProfile.Clear(HttpContext context)</code></td>
                    <td>Save(context, "brian_test", true) &rarr; 30-day cookie; Read(context) &rarr; "brian_test"<br />Clear(context) &rarr; Read(context) returns ""</td>
                    <td>~/RememberedProfile.cs - <a href="#tryCookie">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>Global.asax</td>
                    <td>Error handler: logs unhandled errors (UTC time, page, error type, reference ID) to an XML file and shows a friendly error page.</td>
                    <td><code>void Application_Error(object sender, EventArgs e)</code><br /><code>string ErrorLogger.Log(HttpContext context, Exception error)</code></td>
                    <td>Trigger test error &rarr; error page with a 32-character reference id, and &lt;error id="..."&gt; with utc, path ~/Default.aspx and type System.InvalidOperationException added to ErrorLog.xml</td>
                    <td>~/App_Data/ErrorLog.xml - <a href="#tryError">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>ASMX Service</td>
                    <td>Task Priority Calculator: scores a task from 0 to 100 (Low, Medium, High, Critical) using importance, days until due and estimated hours.</td>
                    <td><code>PriorityResult CalculatePriority(int importance, int daysUntilDue, int estimatedHours)</code><br />PriorityResult = { int Score (0-100), string Level, string Explanation }</td>
                    <td>CalculatePriority(5, 0, 8) &rarr; 95, Critical<br />CalculatePriority(4, 1, 2) &rarr; 72, High<br />CalculatePriority(1, 30, 1) &rarr; 8, Low<br />Importance 6 &rarr; rejected (1-5 only)</td>
                    <td><a runat="server" href="~/PriorityService.asmx">~/PriorityService.asmx</a> - <a href="#tryPriority">TryIt</a></td>
                </tr>
            </tbody>
        </table>
    </div>

    <h1>TryIt - Brian Kimari Mwangi</h1>
    <div id="tryDll">
        <h2>Encryption / Decryption - DLL</h2>
        Text to encrypt:<br />
        <asp:TextBox ID="txtPlain" runat="server" Width="400" />
        <asp:Button ID="btnEncrypt" runat="server" Text="Encrypt" OnClick="btnEncrypt_Click" /><br />
        Encrypted text (paste encrypted text here to decrypt):<br />
        <asp:TextBox ID="txtCipher" runat="server" Width="400" />
        <asp:Button ID="btnDecrypt" runat="server" Text="Decrypt" OnClick="btnDecrypt_Click" /><br />
        <asp:Label ID="lblCrypto" runat="server" />
    </div>
    <div id="tryXml">
        <h2>XML File Loader - Global.asax</h2>
        <asp:Label ID="lblXmlStatus" runat="server" /><br />
        <asp:Button ID="btnReloadXml" runat="server" Text="Reload XML files" OnClick="btnReloadXml_Click" />
        <asp:Button ID="btnShowTasks" runat="server" Text="Show sample tasks in Tasks.xml" OnClick="btnShowTasks_Click" /><br />
        <asp:Label ID="lblXmlContent" runat="server" />
    </div>
    <div id="tryCategorizer">
        <h2>Task Categorizer - SVC</h2>
        Task description:<br />
        <asp:TextBox ID="txtTask" runat="server" Width="400" />
        <asp:Button ID="btnCategorize" runat="server" Text="Categorize Task" OnClick="btnCategorize_Click" /><br />
        <asp:Button ID="btnCategorizeAll" runat="server" Text="Categorize sample tasks in Tasks.xml" OnClick="btnCategorizeAll_Click" />
        <asp:Button ID="btnCategories" runat="server" Text="List Categories" OnClick="btnCategories_Click" /><br />
        <asp:Label ID="lblCategory" runat="server" />
    </div>

    <h1>TryIt - Steven Orozco</h1>
    <div id="tryCaptcha">
        <h2>Captcha - User Control</h2>
        <uc:Captcha ID="CaptchaTryIt" runat="server" />
        <asp:Button ID="btnCaptcha" runat="server" Text="Submit" OnClick="btnCaptcha_Click" />
        <asp:Label ID="lblCaptcha" runat="server" />
    </div>
    <div id="trySession">
        <h2>Session Handler - Global.asax</h2>
        <asp:Label ID="lblSession" runat="server" />
    </div>
    <div id="tryScheduler">
        <h2>Recurring Task Scheduler - SVC</h2>
        Schedule Task: <br />
        <asp:TextBox ID="txtDateTime" runat="server" TextMode="DateTimeLocal" />
        <asp:RadioButtonList ID="rblOptions" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Daily" Value="daily" Selected="True" />
            <asp:ListItem Text="Weekly" Value="weekly" />
            <asp:ListItem Text="Monthly" Value="monthly" />
        </asp:RadioButtonList>
        <asp:Button ID="btnSchedule" runat="server" Text="Schedule Task" OnClick="btnSchedule_Click" />
        <asp:Button ID="btnNextDate" runat="server" Text="Get Next Occurence" OnClick="btnNextDate_Click" /> <br />
        <asp:Label ID="lblScheduledDates" runat="server" />
    </div>

    <h1>TryIt - Farzad Naseri</h1>
    <div id="tryCookie">
        <h2>Remember Username - Cookie / Session</h2>
        Username:<br />
        <asp:TextBox ID="txtRememberName" runat="server" MaxLength="50" />
        <asp:CheckBox ID="chkRemember" runat="server" Text=" Remember username for 30 days" /><br />
        <asp:Button ID="btnSaveProfile" runat="server" Text="Save demo profile" OnClick="btnSaveProfile_Click" />
        <asp:Button ID="btnClearProfile" runat="server" Text="Clear profile" OnClick="btnClearProfile_Click" /><br />
        <asp:Label ID="lblProfile" runat="server" /><br />
        <asp:Label ID="lblProfileState" runat="server" />
    </div>
    <div id="tryError">
        <h2>Error Handler - Global.asax</h2>
        <p>Raises a deliberate unhandled error. Expect an error page with a reference ID that is also written to App_Data/ErrorLog.xml.</p>
        <asp:Button ID="btnTestError" runat="server" Text="Trigger test error" OnClick="btnTestError_Click" />
    </div>
    <div id="tryPriority">
        <h2>Task Priority Calculator - ASMX</h2>
        Importance (1-5): <asp:TextBox ID="txtImportance" runat="server" Text="5" Width="60" />
        Days until due: <asp:TextBox ID="txtDays" runat="server" Text="0" Width="60" />
        Estimated hours: <asp:TextBox ID="txtHours" runat="server" Text="8" Width="60" />
        <asp:Button ID="btnPriority" runat="server" Text="Calculate priority" OnClick="btnPriority_Click" /><br />
        <asp:Label ID="lblPriority" runat="server" />
    </div>
    </main>

</asp:Content>
