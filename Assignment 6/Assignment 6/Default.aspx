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
                    <th>Resources and Methods</th>
                    <th>Location / TryIt</th>
                </tr>
            </thead>
            <tbody>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>ASPX Page (Default)</td>
                    <td>Public home page: task planner that combines all three services, this directory table and a TryIt for every component.</td>
                    <td>Default.aspx, Default.aspx.cs</td>
                    <td><a runat="server" href="~/Default.aspx">~/Default.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>ASPX Page (Login / Sign up)</td>
                    <td>Forms Security login with captcha. New users self-enroll with the Register button and get the User role. Pages that need a login redirect here automatically and return after login.</td>
                    <td>Login.aspx; FormsAuthentication; UserStore.ValidateUser, UserStore.RegisterUser; RememberedProfile.OnAuthenticatedLogin</td>
                    <td><a runat="server" href="~/Login.aspx">~/Login.aspx</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>ASPX Page (Member)</td>
                    <td>Page for self-enrolled users: add tasks (category, priority and repeat dates come from the three services), complete or delete them, and change password. Only the User, Staff and Administrator roles can open it.</td>
                    <td>Member.aspx; TaskStore.GetTasks, AddTask, MarkDone, UpdateDueDate, DeleteTask; UserStore.ChangePassword</td>
                    <td><a runat="server" href="~/Member.aspx">~/Member.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>ASPX Page (Staff)</td>
                    <td>Administrative page: view users, edit roles, delete users and add staff. Only Administrator and Staff roles can open it.</td>
                    <td>Staff.aspx; UserStore.GetAllUsers, UpdateRoles, DeleteUser, RegisterStaff, IsInRole</td>
                    <td><a runat="server" href="~/Staff.aspx">~/Staff.aspx</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>XML Data Store</td>
                    <td>User accounts (username, encrypted password, roles) are read from and written to Users.xml.</td>
                    <td>UserStore.cs (LINQ to XML)</td>
                    <td>~/Users.xml</td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>XML Data Store</td>
                    <td>Each member's tasks (title, due date, category, priority, repeat, done) are read from and written to Tasks.xml.</td>
                    <td>TaskStore.cs (LINQ to XML)</td>
                    <td>~/App_Data/Tasks.xml</td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>DLL Function</td>
                    <td>Encryption and decryption library. Passwords are encrypted with AES-256 before they are saved in Users.xml and checked at login.</td>
                    <td>SecurityLib.dll: Crypto.Encrypt(string), Crypto.Decrypt(string), Crypto.Matches(plain, cipher). Used by UserStore.cs.</td>
                    <td>~/bin/SecurityLib.dll (source: SecurityLib project) - <a href="#tryDll">TryIt</a></td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>Global.asax</td>
                    <td>XML loader: on application start, loads Users.xml, Tasks.xml and ErrorLog.xml into Application state and creates any missing file with default data.</td>
                    <td>Global.asax: Application_Start, LoadXmlFiles()</td>
                    <td>~/Global.asax - <a href="#tryXml">TryIt</a></td>
                </tr>
                <tr>
                    <td>Brian Kimari Mwangi</td>
                    <td>SVC Service</td>
                    <td>Task Categorizer: returns a category (School, Work, Finance, Health, Home, Shopping, Personal or General) for a task description.</td>
                    <td>CategorizeTask(string), CategorizeTasks(string[]), GetCategories()</td>
                    <td><a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website49/Page1/TaskCategorizer.svc">Deployment server</a> - <a href="#tryCategorizer">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>User Control</td>
                    <td>Captcha generator that can be used to verify real human users. Used on the Login page.</td>
                    <td>Captcha.ascx: IsValidCode()</td>
                    <td>~/Controls/Captcha.ascx - <a href="#tryCaptcha">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>Global.asax</td>
                    <td>Session handler: initializes each session and keeps track of the number of active sessions.</td>
                    <td>Global.asax: Session_Start, Session_End</td>
                    <td>~/Global.asax - <a href="#trySession">TryIt</a></td>
                </tr>
                <tr>
                    <td>Steven Orozco</td>
                    <td>SVC Service</td>
                    <td>Recurring Task Scheduler: given a date and frequency (daily, weekly, monthly) returns the upcoming dates, or the next occurrence of a task.</td>
                    <td>GetOccurrences(DateTime, string, int), GetNextOccurrence(DateTime, string)</td>
                    <td><a href="http://webstrarportal-env.eba-uzcvm8rb.us-west-2.elasticbeanstalk.com/sites/website49/Page10/Service.svc">Deployment server</a> - <a href="#tryScheduler">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>Cookie / Session</td>
                    <td>Remembers a username in a 30-day cookie and keeps a profile in session state. Used by the "Remember my username" box on the Login page. A remembered username never grants access.</td>
                    <td>RememberedProfile.Save, Read, Clear, OnAuthenticatedLogin, SignOut</td>
                    <td>~/RememberedProfile.cs - <a href="#tryCookie">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>Global.asax</td>
                    <td>Error handler: logs unhandled errors (UTC time, page, error type, reference ID) to an XML file and shows a friendly error page.</td>
                    <td>Global.asax: Application_Error; ErrorLogger.Log</td>
                    <td>~/App_Data/ErrorLog.xml - <a href="#tryError">TryIt</a></td>
                </tr>
                <tr>
                    <td>Farzad Naseri</td>
                    <td>ASMX Service</td>
                    <td>Task Priority Calculator: scores a task from 0 to 100 (Low, Medium, High, Critical) using importance, days until due and estimated hours.</td>
                    <td>CalculatePriority(int importance, int daysUntilDue, int estimatedHours)</td>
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
