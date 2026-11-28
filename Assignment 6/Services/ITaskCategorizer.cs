using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

[ServiceContract]
public interface ITaskCategorizer
{
	[OperationContract]
	/// Returns the best category for a task (e.g. "Work", "Finance") based on keywords in its text.
	string CategorizeTask(string taskText);

	[OperationContract]
	/// Categorizes several tasks at once. Result[i] is the category of tasks[i].
	string[] CategorizeTasks(string[] tasks);

	[OperationContract]
	/// Returns the list of categories the service can assign.
	string[] GetCategories();
}
