using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static string filePath = "tasks.txt";
    static List<string> tasks = new List<string>();

    static void Main()
    {
        LoadTasks();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== To-Do List ===");
            Console.WriteLine("1. View Tasks");
            Console.WriteLine("2. Add Task");
            Console.WriteLine("3. Delete Task");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": ViewTasks(); break;
                case "2": AddTask(); break;
                case "3": DeleteTask(); break;
                case "4": SaveTasks(); return;
                default: Console.WriteLine("Invalid choice!"); break;
            }
        }
    }

    static void LoadTasks()
    {
        if (File.Exists(filePath))
            tasks = new List<string>(File.ReadAllLines(filePath));
    }

    static void SaveTasks()
    {
        File.WriteAllLines(filePath, tasks);
    }

    static void ViewTasks()
    {
        Console.Clear();
        Console.WriteLine("Your Tasks:");
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks found.");
        }
        else
        {
            for (int i = 0; i < tasks.Count; i++)
                Console.WriteLine($"{i + 1}. {tasks[i]}");
        }
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadLine();
    }

    static void AddTask()
    {
        Console.Write("Enter new task: ");
        string task = Console.ReadLine();
        if (!string.IsNullOrWhiteSpace(task))
            tasks.Add(task);
        SaveTasks();
    }

    static void DeleteTask()
    {
        ViewTasks();
        Console.Write("Enter task number to delete: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= tasks.Count)
        {
            tasks.RemoveAt(index - 1);
            SaveTasks();
        }
    }
}
