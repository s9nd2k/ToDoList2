using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDo.Application.Dtos
{
    public class TaskDto
    {
        public TaskDto(Guid id, string ttile, string description, long? deadLine, long createdAt, bool isComplited)
        {
            Id = id;
            Ttile = ttile;
            Description = description;
            DeadLine = deadLine;
            CreatedAt = createdAt;
            IsComplited = isComplited;
        }

        public Guid Id { get; }
        public string Ttile { get; }
        public string Description { get; }
        public long? DeadLine { get; }
        public long CreatedAt { get; }

        public bool IsComplited {  get; }

    }
}
