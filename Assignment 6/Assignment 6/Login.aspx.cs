using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.Security;
using TaskNotes.PartC;

namespace Assignment_6
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                //Fills in the username saved by the remember me cookie
                txtUsername.Text = RememberedProfile.Read(Context);
                chkRemember.Checked = txtUsername.Text.Length > 0;

                //Logged in but sent back here means the account does not have the role for that page
                if (Request.IsAuthenticated && !string.IsNullOrEmpty(Request.QueryString["ReturnUrl"]))
                {
                    lblMessage.Text = "Your account does not have access to that page. Log in with a staff account to open it.";
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            if (!CaptchaLogin.IsValidCode())
            {
                lblMessage.Text = "Invalid captcha code.";
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (UserStore.ValidateUser(username, password))
            {
                SignIn(username);
                //Goes back to the page that asked for login, or Default.aspx
                Response.Redirect(FormsAuthentication.GetRedirectUrl(username, false), false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Invalid username or password.";
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            if (!CaptchaLogin.IsValidCode())
            {
                lblMessage.Text = "Invalid captcha code.";
                return;
            }

            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_.-]{3,50}$"))
            {
                lblMessage.Text = "Username must be 3-50 letters, digits, dots, dashes or underscores.";
                return;
            }
            if (password.Length < 6)
            {
                lblMessage.Text = "Password must be at least 6 characters.";
                return;
            }

            if (UserStore.RegisterUser(username, password))
            {
                SignIn(username);
                Response.Redirect("~/Member.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
            else
            {
                lblMessage.Text = "Registration failed. Username may already exist.";
            }
        }

        //Sets the login cookie, the session values and the remember me cookie
        private void SignIn(string username)
        {
            try
            {
                RememberedProfile.OnAuthenticatedLogin(Context, username, chkRemember.Checked);
            }
            catch (ArgumentException)
            {
                //Older usernames that do not fit the remember me rules still log in
                FormsAuthentication.SetAuthCookie(username, false);
            }
            Session["Username"] = username;
            Session["IsLoggedIn"] = true;
        }
    }
}
