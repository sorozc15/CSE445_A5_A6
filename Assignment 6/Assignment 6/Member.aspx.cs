using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using TaskNotes.PartC;

namespace Assignment_6
{
    public partial class Member : Page
    {
        private string CurrentUsername
        {
            get
            {
                return User.Identity.Name;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                txtDue.Text = DateTime.Today.AddDays(3).ToString("yyyy-MM-dd");
                LoadTasks();
            }
        }

        //Shows the user's tasks from Tasks.xml and keeps the open task count in session
        private void LoadTasks()
        {
            List<TaskRecord> tasks = TaskStore.GetTasks(CurrentUsername);
            gvTasks.DataSource = tasks;
            gvTasks.DataBind();

            int open = tasks.Count(t => !t.Done);
            int overdue = tasks.Count(t => !t.Done && t.DueDate.Date < DateTime.Today);
            Session["TaskCount"] = open;

            string[] roles = new[] { "Administrator", "Staff", "User" }.Where(r => User.IsInRole(r)).ToArray();
            lblWelcome.Text = "Welcome, <strong>" + HttpUtility.HtmlEncode(CurrentUsername) + "</strong>" +
                (roles.Length > 0 ? " (" + string.Join(", ", roles) + ")" : "");
            lblSummary.Text = "Open tasks: " + open + " | Overdue: " + overdue + " | Done: " + (tasks.Count - open);
        }

        //Hides the Complete button for tasks that are already done
        protected void gvTasks_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType != DataControlRowType.DataRow) return;
            TaskRecord task = (TaskRecord)e.Row.DataItem;
            if (task.Done)
            {
                e.Row.Cells[6].Controls[0].Visible = false;
            }
        }

        //Add Task button: gets the category and priority from the services and saves the task to Tasks.xml
        protected void btnAddTask_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            DateTime due;
            int hours;
            int importance = int.Parse(ddlImportance.SelectedValue);

            if (title.Length == 0)
            {
                lblAddMessage.Text = "Enter a task title.";
                return;
            }
            if (!DateTime.TryParse(txtDue.Text, out due))
            {
                lblAddMessage.Text = "Enter a due date.";
                return;
            }
            if (!int.TryParse(txtHours.Text, out hours) || hours < 1 || hours > 100)
            {
                lblAddMessage.Text = "Estimated hours must be a whole number from 1 to 100.";
                return;
            }
            int daysUntilDue = (due.Date - DateTime.Today).Days;
            if (daysUntilDue < -365 || daysUntilDue > 3650)
            {
                lblAddMessage.Text = "Due date must be within one year in the past and ten years in the future.";
                return;
            }

            var task = new TaskRecord
            {
                Owner = CurrentUsername,
                Title = title,
                DueDate = due.Date,
                Importance = importance,
                Hours = hours,
                Repeat = rblRepeat.SelectedValue
            };
            string note = "";

            //Task Categorizer service (Brian)
            TaskCategorizerService.TaskCategorizerClient categorizer = new TaskCategorizerService.TaskCategorizerClient();
            try
            {
                task.Category = categorizer.CategorizeTask(title);
                categorizer.Close();
            }
            catch (Exception)
            {
                categorizer.Abort();
                task.Category = "General";
                note += " The categorizer service was unavailable, so the category was set to General.";
            }

            //Task Priority Calculator service (Farzad)
            try
            {
                string[] priority = PriorityClient.Calculate(Request, importance, daysUntilDue, hours);
                task.PriorityScore = int.Parse(priority[0]);
                task.PriorityLevel = priority[1];
            }
            catch (Exception)
            {
                PriorityResult local = PriorityRules.Calculate(importance, daysUntilDue, hours);
                task.PriorityScore = local.Score;
                task.PriorityLevel = local.Level;
                note += " The priority service was unavailable, so the priority was worked out on this server.";
            }

            TaskStore.AddTask(task);
            lblAddMessage.Text = "Added \"" + HttpUtility.HtmlEncode(title) + "\": " +
                HttpUtility.HtmlEncode(task.Category) + ", priority " + task.PriorityScore + " (" + HttpUtility.HtmlEncode(task.PriorityLevel) + ")." +
                HttpUtility.HtmlEncode(note);
            txtTitle.Text = "";
            LoadTasks();
        }

        //Complete and Delete buttons in the task list
        protected void gvTasks_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            if (e.CommandName != "CompleteTask" && e.CommandName != "RemoveTask") return;

            int rowIndex = Convert.ToInt32(e.CommandArgument);
            int id = (int)gvTasks.DataKeys[rowIndex].Value;
            TaskRecord task = TaskStore.GetTask(CurrentUsername, id);
            if (task == null)
            {
                lblListMessage.Text = "That task no longer exists.";
                LoadTasks();
                return;
            }

            if (e.CommandName == "RemoveTask")
            {
                TaskStore.DeleteTask(CurrentUsername, id);
                lblListMessage.Text = "Deleted \"" + HttpUtility.HtmlEncode(task.Title) + "\".";
            }
            else if (task.Repeat == "none")
            {
                TaskStore.MarkDone(CurrentUsername, id);
                lblListMessage.Text = "Marked \"" + HttpUtility.HtmlEncode(task.Title) + "\" as done.";
            }
            else
            {
                //A repeating task moves to its next due date from the Recurring Task Scheduler service (Steven)
                TaskScheduler.ServiceClient scheduler = new TaskScheduler.ServiceClient();
                try
                {
                    DateTime[] dates = scheduler.GetOccurrences(task.DueDate, task.Repeat, 2);
                    scheduler.Close();
                    TaskStore.UpdateDueDate(CurrentUsername, id, dates[1]);
                    lblListMessage.Text = "Completed \"" + HttpUtility.HtmlEncode(task.Title) + "\". Next due date: " + dates[1].ToString("ddd, MMM d, yyyy") + ".";
                }
                catch (Exception ex)
                {
                    scheduler.Abort();
                    lblListMessage.Text = "Could not get the next due date: " + HttpUtility.HtmlEncode(ex.Message);
                }
            }
            LoadTasks();
        }

        //Change Password button: checks the current password and saves the new one encrypted in Users.xml
        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (txtNewPassword.Text.Length < 6)
            {
                lblPasswordMessage.Text = "New password must be at least 6 characters.";
                return;
            }
            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                lblPasswordMessage.Text = "New passwords do not match.";
                return;
            }

            if (UserStore.ChangePassword(CurrentUsername, txtCurrentPassword.Text, txtNewPassword.Text))
            {
                lblPasswordMessage.Text = "Password changed.";
            }
            else
            {
                lblPasswordMessage.Text = "Current password is incorrect.";
            }
        }
    }
}
