using OperationResults;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Abstachens.Features;
using ToDo.Application.Dtos;
using ToDoView.Abstraction.View;

namespace ToDoControles.ToDoControles
{
    public class TaskController
    {
        private readonly ITaskGetAllFeature _taskGetAllFeature;
        private readonly ITaskView _view;
        public TaskController(ITaskGetAllFeature taskGetFeatrue,ITaskView view) 
        {
            _taskGetAllFeature = taskGetFeatrue;
            _view = view;

            _view.OpenEvent += OnOpen;
        }
        private void OnOpen(object? sender, EventArgs e) 
        {
            Result<IReadOnlyCollection<TaskDto>> tasksResult = _taskGetAllFeature.AllTask();

            if (tasksResult.IsFailure)
            {
                _view.ShowError(tasksResult.Error.Message);
                return;

            }
            _view.LoadTasks(tasksResult.Content);
        }
    }
}
