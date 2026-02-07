using System;


namespace TaskManager
{
    internal class Manager
    {
        private Dictionary<int, Task> tasks = new Dictionary<int, Task>();
        private int nextId = 1;

        public void ListTasks()
        {
            foreach (KeyValuePair<int, Task> task in tasks)
            {
                Console.WriteLine($"{task.Key}. {task.Value.Title}");
            }
        }

        public void ViewTask(int taskId)
        {
            Task task = tasks[taskId];
            Console.WriteLine($"\nTask {taskId}");
            Console.WriteLine($"{task.Title}");
            if (task.Description != null)
            {
                Console.WriteLine(task.Description);
            }

            Console.WriteLine($"Created at: {task.CreatedAt}");
            Console.WriteLine($"Completed: {task.Completed}");
        }
        public int AddTask(string title, string? description)
        {
            Task newTask;
            if (description == null)
            {
                newTask = new Task(nextId, title);
            }
            else
            {
                newTask = new Task(nextId, title, description);
            }
            tasks[nextId] = newTask;
            nextId++;
            return newTask.Id;
        }
        public void CompleteTask(int taskId)
        {
            Task task = tasks[taskId];
            task.Completed = true;

        }
        public bool DoesTaskExist(int taskId)
        {
            return tasks.ContainsKey(taskId);
        }

        public void DeleteTask(int taskId)
        {
            bool taskRemoved = tasks.Remove(taskId);

            if (taskRemoved)
            {
                Console.WriteLine($"Task {taskId} removed from list.");
            }
            else
            {
                Console.WriteLine($"Task {taskId} not found.");
            }
        }
    }
}
