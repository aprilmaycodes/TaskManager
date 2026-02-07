using System;

namespace TaskManager
{
    internal class MenuManager
    {
        public MenuManager() { }
        private Manager taskManager = new Manager();
        private Dictionary<string, string> options = new Dictionary<string, string>
        {
            { "Help", "View a list of commands and how to use them" },
            { "Add", "Add a task" },
            { "List", "View a list of all tasks" },
            { "View", "View <task id> | View details about chosen task. Replace <task id> with your task id" },
            { "Complete", "Complete <task id> | Marks a chosen task as completed. Replace <task id> with your task id" },
            { "Delete", "Delete <task id> | Deletes a chosen task. Replace <task id> with your task id" },
            { "Exit", "Close the program" },
        };
        private void Help()
        {
            Console.WriteLine("Commands are not case sensitive");
            foreach (KeyValuePair<string, string> option in options)
            {
                Console.WriteLine($"{option.Key}: {option.Value}");
            }
        }

        private void AddTask()
        {
            string title = GetInputFromUser("title");

            Console.WriteLine("Would you like to add task details? Y/N");
            string? addDetails = Console.ReadLine();
            while (addDetails == null || (addDetails.ToLower() != "y" && addDetails.ToLower() != "n"))
            {
                Console.WriteLine("Invalid Input. Would you like to add task details? Y/N");
                addDetails = Console.ReadLine();
            }
            string? details;
            if (addDetails.ToLower() == "y")
            {
                details = GetInputFromUser("description");
            }
            else
            {
                details = null;
            }
            int taskId = taskManager.AddTask(title, details);

            Console.WriteLine($"{title} added as Task {taskId}");


        }

        private string GetInputFromUser(string input_type)
        {
            Console.WriteLine($"Enter task {input_type} below");
            string? userInput = Console.ReadLine();
            while (userInput == null)
            {
                Console.WriteLine($"Please enter a {input_type} for your task");
                userInput = Console.ReadLine();
            }
            return userInput;
        }

        private void ListTasks()
        {
            taskManager.ListTasks();
        }

        private void ViewTask(string taskString)
        {
            int taskId = Convert.ToInt32(taskString);
            if (taskManager.DoesTaskExist(taskId))
            {
                taskManager.ViewTask(taskId);
            }
            else
            {
                Console.WriteLine("No Task Found");
            }
        }
        private void CompleteTask(string taskString)
        {
            int taskId = Convert.ToInt32(taskString);
            if (taskManager.DoesTaskExist(taskId))
            {
                taskManager.CompleteTask(taskId);
                Console.WriteLine($"Task {taskId} marked complete\n");
            }
            else
            {
                Console.WriteLine("No Task Found");
            }
        }
        private void DeleteTask(string taskString)
        {
            int taskId = Convert.ToInt32(taskString);
            if (taskManager.DoesTaskExist(taskId))
            {
                taskManager.DeleteTask(taskId);
                Console.WriteLine($"Task {taskId} deleted\n");
            }
            else
            {
                Console.WriteLine("No Task Found");
            }
        }
        public void Run()
        {
            bool IsRunning = true;
            string? userInput = null;
            Console.WriteLine("=== TASK MANAGER ===");
            while (IsRunning)
            {
                Console.WriteLine("\nWhat would you like to do? (for a list of commands, type help)");
                userInput = Console.ReadLine();
                if (userInput != null)
                {
                    string[] splitInput = userInput.Split(" ");
                    string? id;
                    bool idExists = splitInput.Length > 1;
                
                    if (idExists)
                    {
                        if (!splitInput[1].All(char.IsDigit))
                        {
                            Console.WriteLine("Sorry, that input is invalid. Enter help for a list of valid commands.");
                        }
                        else
                        {
                            id = splitInput[1];
                            switch (splitInput[0].ToLower())
                            {
                                case "view":
                                     ViewTask(id);
                                    break;
                                case "complete":
                                    CompleteTask(id);
                                    break;
                                case "delete":
                                    DeleteTask(id);
                                    break;
                                default:
                                    Console.WriteLine("Sorry, that input is invalid. Enter help for a list of valid commands.");
                                    break;
                            }
                        }

                    }
                    else
                    {
                        switch (splitInput[0].ToLower())
                        {
                            case "help":
                                Help();
                                break;
                            case "add":
                                AddTask();
                                break;
                            case "list":
                                ListTasks();
                                break;
                            case "exit":
                                IsRunning = false;
                                break;
                            default:
                                Console.WriteLine("Sorry, that input is invalid. Enter help for a list of valid commands.");
                                break;
                        }
                    }


                }






            };
        }



    }


    }
