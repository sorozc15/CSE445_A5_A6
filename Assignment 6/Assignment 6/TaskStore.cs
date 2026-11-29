using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Hosting;
using System.Xml;
using System.Xml.Linq;

// TaskRecord class: Represents one task that belongs to a user.
// TaskStore class: Static class. Used to read and write the users' tasks in App_Data/Tasks.xml.

namespace Assignment_6
{
    public class TaskRecord
    {
        public int Id { get; set; }
        public string Owner { get; set; }
        public string Title { get; set; }
        public DateTime DueDate { get; set; }
        public string Category { get; set; }
        public int Importance { get; set; }
        public int Hours { get; set; }
        public int PriorityScore { get; set; }
        public string PriorityLevel { get; set; }
        public string Repeat { get; set; }
        public bool Done { get; set; }

        public string DueText { get { return DueDate.ToString("ddd, MMM d, yyyy"); } }
        public string PriorityText { get { return PriorityScore + " (" + PriorityLevel + ")"; } }
        public string RepeatText { get { return Repeat == "none" ? "No" : Repeat; } }
        public string StatusText { get { return Done ? "Done" : (DueDate.Date < DateTime.Today ? "Overdue" : "Open"); } }
    }

    public static class TaskStore
    {
        private static readonly object fileLock = new object();
        private static string filePath;
        private static string FilePath
        {
            get
            {
                return filePath ?? (filePath = HostingEnvironment.MapPath("~/App_Data/Tasks.xml"));
            }
        }

        //Loads Tasks.xml (starts an empty list if the file is missing)
        private static XDocument LoadXml()
        {
            if (!System.IO.File.Exists(FilePath))
            {
                return new XDocument(new XElement("Tasks"));
            }
            return XDocument.Load(FilePath);
        }

        //Saves to Tasks.xml and refreshes the copy that Global.asax keeps in Application state
        private static void SaveXml(XDocument doc)
        {
            doc.Save(FilePath);

            HttpContext context = HttpContext.Current;
            if (context != null)
            {
                var cached = new XmlDocument();
                cached.Load(FilePath);
                context.Application.Lock();
                context.Application["Tasks.xml"] = cached;
                context.Application.UnLock();
            }
        }

        //Finds a task by id that belongs to the given user
        private static XElement FindTask(XDocument doc, string owner, int id)
        {
            return doc.Root.Elements("Task").FirstOrDefault(t =>
                (int?)t.Attribute("id") == id &&
                string.Equals((string)t.Element("Owner"), owner, StringComparison.OrdinalIgnoreCase));
        }

        //Turns a Task element into a record (a missing field gets a default value)
        private static TaskRecord ToRecord(XElement t)
        {
            DateTime due;
            if (!DateTime.TryParseExact((string)t.Element("DueDate"), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out due))
            {
                due = DateTime.Today;
            }
            return new TaskRecord
            {
                Id = (int?)t.Attribute("id") ?? 0,
                Owner = (string)t.Element("Owner") ?? "",
                Title = (string)t.Element("Title") ?? "",
                DueDate = due,
                Category = (string)t.Element("Category") ?? "General",
                Importance = (int?)t.Element("Importance") ?? 3,
                Hours = (int?)t.Element("Hours") ?? 1,
                PriorityScore = (int?)t.Element("Priority") ?? 0,
                PriorityLevel = (string)t.Element("Level") ?? "Low",
                Repeat = (string)t.Element("Repeat") ?? "none",
                Done = (bool?)t.Element("Done") ?? false
            };
        }

        //Grabs all of a user's tasks: open tasks first by priority, then by due date
        public static List<TaskRecord> GetTasks(string owner)
        {
            lock (fileLock)
            {
                return LoadXml().Root.Elements("Task")
                    .Where(t => string.Equals((string)t.Element("Owner"), owner, StringComparison.OrdinalIgnoreCase))
                    .Select(ToRecord)
                    .OrderBy(t => t.Done)
                    .ThenByDescending(t => t.PriorityScore)
                    .ThenBy(t => t.DueDate)
                    .ToList();
            }
        }

        //Gets one of the user's tasks, or null if it does not exist
        public static TaskRecord GetTask(string owner, int id)
        {
            lock (fileLock)
            {
                XElement task = FindTask(LoadXml(), owner, id);
                return task == null ? null : ToRecord(task);
            }
        }

        //Adds a new task to Tasks.xml and returns its id
        public static int AddTask(TaskRecord task)
        {
            lock (fileLock)
            {
                XDocument doc = LoadXml();
                int id = doc.Root.Elements("Task").Select(t => (int?)t.Attribute("id") ?? 0).DefaultIfEmpty(0).Max() + 1;
                doc.Root.Add(new XElement("Task",
                    new XAttribute("id", id),
                    new XElement("Owner", task.Owner),
                    new XElement("Title", task.Title),
                    new XElement("DueDate", task.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
                    new XElement("Category", task.Category),
                    new XElement("Importance", task.Importance),
                    new XElement("Hours", task.Hours),
                    new XElement("Priority", task.PriorityScore),
                    new XElement("Level", task.PriorityLevel),
                    new XElement("Repeat", task.Repeat),
                    new XElement("Done", false)));
                SaveXml(doc);
                return id;
            }
        }

        //Moves a repeating task to its next due date
        public static bool UpdateDueDate(string owner, int id, DateTime dueDate)
        {
            lock (fileLock)
            {
                XDocument doc = LoadXml();
                XElement task = FindTask(doc, owner, id);
                if (task == null) return false;
                task.SetElementValue("DueDate", dueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                SaveXml(doc);
                return true;
            }
        }

        //Marks a task as done
        public static bool MarkDone(string owner, int id)
        {
            lock (fileLock)
            {
                XDocument doc = LoadXml();
                XElement task = FindTask(doc, owner, id);
                if (task == null) return false;
                task.SetElementValue("Done", true);
                SaveXml(doc);
                return true;
            }
        }

        //Deletes a task
        public static bool DeleteTask(string owner, int id)
        {
            lock (fileLock)
            {
                XDocument doc = LoadXml();
                XElement task = FindTask(doc, owner, id);
                if (task == null) return false;
                task.Remove();
                SaveXml(doc);
                return true;
            }
        }
    }
}
