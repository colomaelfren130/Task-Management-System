using static System.Runtime.InteropServices.JavaScript.JSType;
using System;
using TaskManagementBusinessLogic;
using TaskManagementDataLayer;

namespace Task_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            List<string> task = new List<string>();
            string addTask = "";
            int logout = 0;

            
          
           

            Console.Write("Enter Username: ");
            string username = Console.ReadLine();
            Console.Write("Enter Password: ");
            string password = Console.ReadLine();
            while (running)
            {
                UserLoginLogic LoginLogic = new UserLoginLogic();

                if (!LoginLogic.IsLoginCorrect(username, password))
                {
                    Console.WriteLine("User not found. Please try again.");
                    Console.Write("Enter Username: ");
                    username = Console.ReadLine();
                    Console.Write("Enter Password: ");
                    password = Console.ReadLine();
                    continue;
                }

                Console.WriteLine("========================");
                Console.WriteLine("|| Hello, User: " + username + "||");
                Console.WriteLine("=========================");
                DisplayTasks(task);
                Console.WriteLine("==========================");
                Console.WriteLine("Welcome to Task Management System!");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Update Task Status");
                Console.WriteLine("3. Delete Task");
                Console.WriteLine("4. Exit");
                Console.WriteLine("==========================");
                Console.Write("What would you like to do?: ");
                int choice = Convert.ToInt16(Console.ReadLine());
                

                switch (choice)
                {

                    case 1:

                        Console.Write("Insert a new task: ");
                        addTask = Convert.ToString(Console.ReadLine());
                        task.Add(addTask);
                        Console.WriteLine("Task added successfully!");
                        Console.Write("Go back to menu? (1 for yes, 2 for no): ");
                        logout = Convert.ToInt16(Console.ReadLine());
                        
                        switch (logout)
                        {
                            case 1:
                                running = true;
                                break;
                            case 2:
                                running = false;
                                DisplayTasks(task);
                                break;
                        }

                        break;

                    case 2:

                        if (task.Count == 0)
                        {
                            Console.WriteLine("No tasks to update.");
                            break;
                        }
                        for (int i = 0; i < task.Count; i++)
                        {
                            Console.WriteLine("  " + (i + 1) + ". " + task[i]);
                        }
                        Console.Write("Enter task number to update: ");
                        int updateNum;
                        if (int.TryParse(Console.ReadLine(), out updateNum)
                            && updateNum >= 1 && updateNum <= task.Count)
                        {
                            Console.Write("Enter new status (e.g. Done, In Progress): ");
                            string status = Console.ReadLine();

                            string current = task[updateNum - 1];
                            int bracketIndex = current.LastIndexOf(" [");
                            if (bracketIndex != -1)
                            {
                                current = current.Substring(0, bracketIndex);
                            }
                            task[updateNum - 1] = current + " [" + status + "]";
                            Console.WriteLine("Task status updated successfully!");

                        }
                        else
                        {
                            Console.WriteLine("Invalid task number.");
                        }

                        Console.Write("Go back to menu? (1 for yes, 2 for no): ");
                        logout = Convert.ToInt16(Console.ReadLine());
                        switch (logout)
                        {
                            case 1:
                                running = true;
                                break;
                            case 2:
                                DisplayTasks(task);
                                running = false;
                                break;
                        }
                        break;

                    case 3:

                        if (task.Count == 0)
                        {
                            Console.WriteLine("No tasks to delete.");
                            break;
                        }
                        Console.Write("Enter task number to delete: ");
                        int deleteNum;
                        if (int.TryParse(Console.ReadLine(), out deleteNum)
                            && deleteNum >= 1 && deleteNum <= task.Count)
                        {
                            task.RemoveAt(deleteNum - 1);
                            Console.WriteLine("Task deleted successfully!");
                        }
                        else
                        {
                            Console.WriteLine("Invalid task number.");
                        }

                        Console.Write("Go back to menu? (1 for yes, 2 for no): ");
                        logout = Convert.ToInt16(Console.ReadLine());
                        switch (logout)
                        {
                            case 1:
                                running = true;
                                break;
                            case 2:
                                DisplayTasks(task);
                                running = false;
                                break;
                        }
                        break;

                    case 4:

                        Console.WriteLine("Exiting the program....");
                        running = false;
                        break;


                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;

                }

                static void DisplayTasks(List<string> task)
                {
                    Console.WriteLine("Your Current Tasks: ");
                    if (task.Count == 0)
                    {
                        Console.WriteLine(" (no tasks yet)");
                    }
                    else
                    {

                        for (int i = 0; i < task.Count; i++)
                        {
                            Console.WriteLine("  " + (i + 1) + ". " + task[i]);
                        }
                    }
                }



               

            }
            
           






            Console.ReadKey();
        }
    }
}
