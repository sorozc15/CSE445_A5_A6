<%@ Page Title="Member" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Member.aspx.cs" Inherits="Assignment_6.Member" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">

    <main>
        <section class="row">
            <h1>My Tasks</h1>
            <p>
                <asp:Label ID="lblWelcome" runat="server" /><br />
                <asp:Label ID="lblSummary" runat="server" />
            </p>
        </section>

    <div>
        <h2>Add a Task</h2>
        <p>The category and priority are filled in automatically. Repeating tasks move to their next due date when you complete them.</p>
        Task title:<br />
        <asp:TextBox ID="txtTitle" runat="server" Width="400" MaxLength="100" /><br />
        Due date:<br />
        <asp:TextBox ID="txtDue" runat="server" TextMode="Date" /><br />
        Importance (1 = low, 5 = high):<br />
        <asp:DropDownList ID="ddlImportance" runat="server">
            <asp:ListItem Text="1" Value="1" />
            <asp:ListItem Text="2" Value="2" />
            <asp:ListItem Text="3" Value="3" Selected="True" />
            <asp:ListItem Text="4" Value="4" />
            <asp:ListItem Text="5" Value="5" />
        </asp:DropDownList><br />
        Estimated hours:<br />
        <asp:TextBox ID="txtHours" runat="server" Text="2" Width="80" /><br />
        Repeats:<br />
        <asp:RadioButtonList ID="rblRepeat" runat="server" RepeatDirection="Horizontal">
            <asp:ListItem Text="Does not repeat" Value="none" Selected="True" />
            <asp:ListItem Text="Daily" Value="daily" />
            <asp:ListItem Text="Weekly" Value="weekly" />
            <asp:ListItem Text="Monthly" Value="monthly" />
        </asp:RadioButtonList>
        <asp:Button ID="btnAddTask" runat="server" Text="Add Task" OnClick="btnAddTask_Click" /><br />
        <asp:Label ID="lblAddMessage" runat="server" />
    </div>

    <div>
        <h2>Task List</h2>
        <asp:GridView ID="gvTasks" runat="server" CssClass="table table-striped"
            AutoGenerateColumns="false"
            DataKeyNames="Id"
            OnRowCommand="gvTasks_RowCommand"
            OnRowDataBound="gvTasks_RowDataBound"
            EmptyDataText="No tasks yet. Add one above.">
            <Columns>
                <asp:BoundField DataField="Title" HeaderText="Task" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="DueText" HeaderText="Due" />
                <asp:BoundField DataField="RepeatText" HeaderText="Repeats" />
                <asp:BoundField DataField="PriorityText" HeaderText="Priority" />
                <asp:BoundField DataField="StatusText" HeaderText="Status" />
                <asp:ButtonField CommandName="CompleteTask" Text="Complete" />
                <asp:ButtonField CommandName="RemoveTask" Text="Delete" />
            </Columns>
        </asp:GridView>
        <asp:Label ID="lblListMessage" runat="server" />
    </div>

    <div>
        <h2>Change Password</h2>
        Current password:<br />
        <asp:TextBox ID="txtCurrentPassword" runat="server" TextMode="Password" /><br />
        New password:<br />
        <asp:TextBox ID="txtNewPassword" runat="server" TextMode="Password" /><br />
        Confirm new password:<br />
        <asp:TextBox ID="txtConfirmPassword" runat="server" TextMode="Password" /><br />
        <asp:Button ID="btnChangePassword" runat="server" Text="Change Password" OnClick="btnChangePassword_Click" /><br />
        <asp:Label ID="lblPasswordMessage" runat="server" />
    </div>
    </main>

</asp:Content>
