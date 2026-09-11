namespace Task_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool running = true;
            string task = "";
            string addTask = "";
            Console.Write("Enter Username: ");
            string username = Console.ReadLine();

            Console.WriteLine("Hello, User: " + username);

            while (running)
            {
                Console.WriteLine("Welcome to Task Management System!");
                Console.WriteLine("1. Add Task");
                Console.WriteLine("2. Update Task Status");
                Console.WriteLine("3. Delete Task");
                Console.WriteLine("4. Exit");
                Console.Write("What would you like to do?: ");
                int choice = Convert.ToInt16(Console.ReadLine());

                switch (choice)
                {

                    case 1:

                        Console.Write("Insert a new task: ");
                        addTask = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Task added successfully!");
                        break;

                    case 2:

                        Console.Write("Update Task Status: ");
                        addTask = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Task status updated successfully!");
                        break;

                    case 3:

                        Console.Write("Insert a new task: ");
                        addTask = Convert.ToString(Console.ReadLine());
                        Console.WriteLine("Task deleted successfully!");
                        break;

                    case 4:

                        running = false;
                        Console.WriteLine("Session Terminated Successfully");
                        Console.WriteLine("Hello " + username + " Your Current Tasks are:");
                        Console.WriteLine(addTask);
                        break;

                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;

                }
                Console.Write("Go back to menu? y/n: ");
                
                string goBack = Console.ReadLine();
                if (goBack == "y")
                {
                    running = true;
                }
                else if (goBack == "n") {
                    Console.WriteLine("Hello " + username + " Your Current Tasks are:");
                    Console.WriteLine(addTask);
                    

                    running = false;
                }

               
            }
            










            Console.ReadKey();
        }
    }
}
