using System;
using System.Collections.Generic;

namespace to_do_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ManegTaskManager task1 = new ManegTaskManager();
            task1.HandleMenu();
        }
        enum MenuOption
        {
            Add_task = 1,
            list_task = 2,
            mark_task = 3,
            exit = 4
        }

        class To_Do_List
        {

            public string Title { get; private set; }
            public int Id { get; private set; }
            public string Description { get; private set; }
            public bool IsDone { get; private set; }

            public To_Do_List(string title, string description, int id)
            {
                Title = title;
                Id = id;
                Description = description;
                IsDone = false;
            }
            public void MarkAsDone()
            {
                IsDone = true;
            }
        }



        class ManegTaskManager
        {


            public void HandleMenu()
            {
                List<To_Do_List> tasks = new List<To_Do_List>();

                while (true)
                {
                    ShowMenu();

                    Console.WriteLine("Please enter a number 1 t0 4");
                    int choice = int.Parse(Console.ReadLine());
                    MenuOption option = (MenuOption)choice;

                    switch (option)
                    {
                        case MenuOption.Add_task:
                            add_task(tasks);
                            list_task(tasks);
                            break;

                        case MenuOption.list_task:
                            list_task(tasks);
                            break;

                        case MenuOption.mark_task:
                            mark_task(tasks);
                            list_task(tasks);
                            break;

                        case MenuOption.exit:
                            Console.WriteLine("Goodbye ");
                            return;
                        default:
                            Console.WriteLine("Invalid choice ");
                            break;

                    }
                }
            }


            void ShowMenu()
            {
                Console.WriteLine("===== TO DO LIST =====");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. List Tasks");
                Console.WriteLine("3. Mark Task");
                Console.WriteLine("4. Exit");
                Console.Write("Choose option: ");
            }

            bool IsIdExists(List<To_Do_List> tasks, int id)
            {
                foreach (var task in tasks)
                {
                    if (task.Id == id)
                        return true;
                }
                return false;
            }

            void add_task(List<To_Do_List> tasks)
            {
                while (true)
                {
                    Console.WriteLine("Enter the title of task");
                    string title = Console.ReadLine();

                    int id;
                    while (true)
                    {
                        Console.WriteLine("Enter the ID of task");
                        id = int.Parse(Console.ReadLine());

                        if (!IsIdExists(tasks, id))
                            break;

                        Console.WriteLine("This ID already exists, try another one.");
                    }

                    Console.WriteLine("Do you want write description? yes/no");
                    string op = Console.ReadLine();

                    string description = "";
                    if (op == "yes" || op == "YES")
                    {
                        Console.WriteLine("Enter description");
                        description = Console.ReadLine();
                    }

                    tasks.Add(new To_Do_List(title, description, id));

                    Console.WriteLine("Do you want to add another task? yes/no");
                    string again = Console.ReadLine();
                    if (again == "no" || again == "NO")
                        break;
                }
            }


            void list_task(List<To_Do_List> tasks)
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("No tasks added yet.");
                    return;
                }

                Console.WriteLine("------------------------------------------------------------");
                Console.WriteLine("| ID  | Title           | Description        | Status      |");
                Console.WriteLine("------------------------------------------------------------");

                foreach (var task in tasks)
                {
                    string status = task.IsDone ? "Done" : "Not Done";

                    Console.WriteLine(
                        $"| {task.Id,-3} | " +
                        $"{task.Title,-15} | " +
                        $"{task.Description,-18} | " +
                        $"{status,-10} |"
                    );
                    Console.WriteLine("------------------------------------------------------------");
                }
            }


            void mark_task(List<To_Do_List> tasks)
            {
                if (tasks.Count == 0)
                {
                    Console.WriteLine("No tasks to mark.");
                    return;
                }

                Console.Write("Enter task ID to mark as done: ");
                int id = int.Parse(Console.ReadLine());

                foreach (var task in tasks)
                {
                    if (task.Id == id)
                    {
                        task.MarkAsDone();

                        Console.WriteLine("Task marked as DONE ");
                        return;
                    }
                }
                Console.WriteLine("Task with this ID not found ");
            }
        }
    }
}
