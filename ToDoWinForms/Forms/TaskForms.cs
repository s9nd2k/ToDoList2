using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using OperationResults;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Abstractions.Features;
using ToDo.Application.Dtos;
using ToDoView.Abstraction.Delegates;
using ToDoView.Abstraction.View;
using ToDoWinForms.Control;

namespace ToDoWinForms.Forms
{
    public partial class TaskForms : Form
    {
        private readonly IServiceScope _scope;
        private readonly IServiceProvider _serviceProvider;

        public TaskForms(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _scope = serviceProvider.CreateScope();
            _serviceProvider = _scope.ServiceProvider;

            ReFresh.Click += OnRefreshClicked;
        }

        protected override void OnLoad(EventArgs e)
        {
            LoadTasks();
            base.OnLoad(e);
        }

        private void OnDeleteClicked(Guid taskId)
        {
            ITaskDeleteFeature deleteFeature =
                _serviceProvider.GetRequiredService<ITaskDeleteFeature>();

            Result deleteResult = deleteFeature.Delet(taskId);

            if (deleteResult.IsFailure)
            {
                MessageBox.Show(
                    deleteResult.Error.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "Deletion succed",
                    "Succesful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void OnCheckedCliked(Guid taskId, bool completed)
        {
            ITaskChangeReadlyFeature readlyFeature =
                _serviceProvider.GetRequiredService<ITaskChangeReadlyFeature>();

            Result rewriteResult =
                readlyFeature.ChangeReadlyFeature(taskId, completed);

            if (rewriteResult.IsFailure)
            {
                MessageBox.Show(
                    rewriteResult.Error.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "Deletion succed",
                    "Succesful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void OnAddClicked(object? sender, EventArgs e)
        {
            AddForm addform = _serviceProvider.GetRequiredService<AddForm>();
            addform.ShowDialog();
            PreRefresh();
        }

        private void OnEditClicked(Guid id, string titl, string desc, long? deadline)
        {
            EditForm editForm = _serviceProvider.GetRequiredService<EditForm>();
            editForm.Get(id, titl, desc, deadline);
            editForm.ShowDialog();
            PreRefresh();
        }

        public void LoadTasks()
        {
            IServiceScope scope = _serviceProvider.CreateScope();
            IServiceProvider serviceProvider = scope.ServiceProvider;

            TaskListsCont.Controls.Clear();

            ITaskGetAllFeature taskGetFeature =
                serviceProvider.GetRequiredService<ITaskGetAllFeature>();

            Result<IReadOnlyCollection<TaskDto>> taskResult =
                taskGetFeature.AllTask();

            if (taskResult.IsFailure)
                return;

            foreach (TaskDto task in taskResult.Content)
            {
                TaskControl taskControl = new TaskControl(
                    task.Id,
                    task.IsComplited,
                    task.Ttile,
                    task.Description,
                    task.DeadLine,
                    OnDeleteClicked,
                    OnCheckedCliked,
                    OnEditClicked
                );

                TaskListsCont.Controls.Add(taskControl);
            }
        }

        public void OnRefreshClicked(object? sender, EventArgs e)
        {
            PreRefresh();
        }

        public void SearchTasks()
        {
            IServiceScope scope = _serviceProvider.CreateScope();
            IServiceProvider serviceProvider = scope.ServiceProvider;

            TaskListsCont.Controls.Clear();

            ITaskGetAllFeature taskGetFeature =
                serviceProvider.GetRequiredService<ITaskGetAllFeature>();

            Result<IReadOnlyCollection<TaskDto>> taskResult =
                taskGetFeature.AllTask();

            string search = SearchBox.Text;

            if (taskResult.IsFailure)
                return;

            foreach (TaskDto task in taskResult.Content)
            {
                TaskControl taskControl = new TaskControl(
                    task.Id,
                    task.IsComplited,
                    task.Ttile,
                    task.Description,
                    task.DeadLine,
                    OnDeleteClicked,
                    OnCheckedCliked,
                    OnEditClicked
                );
                if (task.Ttile.Contains(search))
                {
                    TaskListsCont.Controls.Add(taskControl);
                }
            }

        }

        public void PreRefresh()
        {
            if (SearchBox != null)
            {
                SearchTasks();
            }
            else
            {
                LoadTasks();
            }
        }


    }
    
}
