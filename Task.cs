using System;


namespace TaskManager
{
    internal class Task
    {
        public int Id { get; private set; }
        public string Title { get; init; }
        public string? Description { get; init; }
        public bool Completed { get; set; }
        public System.DateTime CreatedAt { get; }

        public Task(int id, string title, string? description)
        {
            Id = id;
            Title = title;
            Description = description;
            Completed = false;
            CreatedAt = DateTime.Now;
        }
        public Task(int id, string title) : this(id, title, null)
        {}

    }
}
