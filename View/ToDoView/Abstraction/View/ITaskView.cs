using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDo.Application.Dtos;
using ToDoView.Abstraction.Delegates;

namespace ToDoView.Abstraction.View
{
    public interface ITaskView:IView
    {
        event EventHandler AddClickedEvent;

        event TaskDeletedDelegate TaskDeletedDelegateEvent;

        event TaskEditClickedDelegated TaskEditClickedDelegatedEvent;

        event TaskCheckIsComplitedDelegated TaskCheckIsComplitedDelegatedEvent;

        void LoadTasks(IReadOnlyCollection<TaskDto> tasks);
    }
}
