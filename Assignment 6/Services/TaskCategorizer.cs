using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using System.Text.RegularExpressions;

public class TaskCategorizer : ITaskCategorizer
{
    private const string DefaultCategory = "General";

    //keywords for each category; a task gets the category with the most keyword hits
    private static readonly Dictionary<string, string[]> Keywords = new Dictionary<string, string[]>
    {
        { "School",   new[] { "homework", "assignment", "exam", "quiz", "study", "class", "lecture", "project", "cse", "essay", "lab", "midterm", "final", "read", "course" } },
        { "Work",     new[] { "meeting", "email", "report", "deadline", "client", "boss", "presentation", "shift", "interview", "office", "proposal", "standup" } },
        { "Finance",  new[] { "pay", "bill", "rent", "bank", "budget", "tax", "taxes", "invoice", "loan", "credit", "insurance", "deposit", "transfer" } },
        { "Health",   new[] { "doctor", "dentist", "gym", "workout", "run", "medicine", "pharmacy", "appointment", "therapy", "yoga", "checkup", "prescription" } },
        { "Home",     new[] { "clean", "laundry", "dishes", "vacuum", "repair", "fix", "trash", "garden", "cook", "mow", "organize" } },
        { "Shopping", new[] { "buy", "groceries", "grocery", "order", "shop", "store", "purchase", "pick", "amazon", "return" } },
        { "Personal", new[] { "call", "birthday", "mom", "dad", "friend", "family", "gift", "party", "visit", "date", "text" } }
    };

    public string CategorizeTask(string taskText)
    {
        if (string.IsNullOrWhiteSpace(taskText)) return DefaultCategory;

        //split the text into lowercase words (letters/numbers only)
        string[] words = Regex.Split(taskText.ToLower(), @"[^a-z0-9]+")
                              .Where(w => w.Length > 0)
                              .ToArray();

        string best = DefaultCategory;
        int bestScore = 0;

        foreach (var entry in Keywords)
        {
            int score = 0;
            foreach (string word in words)
            {
                foreach (string key in entry.Value)
                {
                    //exact word or simple plural/verb form (e.g. "bills", "meetings", "cleaning")
                    if (word == key || word == key + "s" || word == key + "es" || word == key + "ing")
                    {
                        score++;
                        break;
                    }
                }
            }

            //ties keep the earlier category in the list
            if (score > bestScore)
            {
                bestScore = score;
                best = entry.Key;
            }
        }
        return best;
    }

    public string[] CategorizeTasks(string[] tasks)
    {
        //reject null input and cap the batch size to keep responses small
        if (tasks == null) return new string[0];
        if (tasks.Length > 100) tasks = tasks.Take(100).ToArray();

        return tasks.Select(CategorizeTask).ToArray();
    }

    public string[] GetCategories()
    {
        return Keywords.Keys.Concat(new[] { DefaultCategory }).ToArray();
    }
}
