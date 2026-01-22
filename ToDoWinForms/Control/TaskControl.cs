using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace ToDoWinForms.Control
{
    public partial class TaskControl : UserControl
    {
        public TaskControl(
            Guid taskId,
            bool isCompleted,
            string title,
            string description,
            long? deadline,
            Action<Guid> deleteCallBack,
            Action<Guid, bool> completedCallBack,
            Action<Guid, string, string, long?> editCallBack)
        {
            InitializeComponent();

            TaskIsComplited.Checked = isCompleted;
            TaskGroup.Text = title;
            DescriptionLable.Text = description;

            SetDeadlineColor(deadline);

            DelitButton.Click += (s, e) => deleteCallBack?.Invoke(taskId);

            TaskIsComplited.CheckedChanged += (s, e) =>  completedCallBack?.Invoke(taskId, TaskIsComplited.Checked);

            EditButton.Click += (s, e) => editCallBack?.Invoke(taskId, title, description, deadline);
        }

        private void SetDeadlineColor(long? deadline)
        {
            if (deadline == null)
                return;

            DateTime deadlineDate = DateTimeOffset.FromUnixTimeSeconds(deadline.Value).DateTime;

            int daysLeft = (DateTime.Now.Date - deadlineDate.Date).Days;

            if (daysLeft <= 3)
            {
                TaskGroup.BackColor = Color.LightCoral;  
            }
            else if (daysLeft <= 7)
            {
                TaskGroup.BackColor = Color.Khaki;        
            }
            else if (daysLeft > 7)
            {
                TaskGroup.BackColor = Color.LightGreen;   
            }
        }
    }
}
