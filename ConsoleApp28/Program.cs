using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            ShowProcesses();

            Console.WriteLine();
            Console.WriteLine("1 - Kill process");
            Console.WriteLine("2 - Change process priority");
            Console.WriteLine("3 - Start new process");
            Console.WriteLine("4 - Refresh list");
            Console.WriteLine("0 - Exit");

            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    KillProcess();
                    break;
                case "2":
                    ChangePriority();
                    break;
                case "3":
                    StartNewProcess();
                    break;
                case "4":
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("1-6");
                    break;
            }

            Console.WriteLine("Refreshing in 10 seconds...");
            Thread.Sleep(10000);
        }
    }

    static void ShowProcesses()
    {
        var processes = Process.GetProcesses()
                               .OrderBy(p => p.Id);

        Console.WriteLine("ID\tName\t\tPriority");

        foreach (var process in processes)
        {
            try
            {
                Console.WriteLine(
                    process.Id + "\t" +
                    process.ProcessName + "\t\t" +
                    process.PriorityClass
                );
            }
            catch
            {
                Console.WriteLine(
                    process.Id + "\t" +
                    process.ProcessName + "\t\tAccess denied"
                );
            }
        }
    }

    static void KillProcess()
    {
        Console.Write("Enter process ID to kill: ");

        int id;
        if (int.TryParse(Console.ReadLine(), out id))
        {
            try
            {
                Process process = Process.GetProcessById(id);
                process.Kill();
                Console.WriteLine("Process terminated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void ChangePriority()
    {
        Console.Write("Enter process ID: ");

        int id;
        if (int.TryParse(Console.ReadLine(), out id))
        {
            try
            {
                Process process = Process.GetProcessById(id);

                Console.WriteLine("Available priorities:");
                Console.WriteLine("1 - Idle");
                Console.WriteLine("2 - BelowNormal");
                Console.WriteLine("3 - Normal");
                Console.WriteLine("4 - AboveNormal");
                Console.WriteLine("5 - High");
                Console.WriteLine("6 - RealTime");

                Console.Write("Select priority: ");
                string choice = Console.ReadLine();

                ProcessPriorityClass priority = ProcessPriorityClass.Normal;

                switch (choice)
                {
                    case "1": priority = ProcessPriorityClass.Idle; break;
                    case "2": priority = ProcessPriorityClass.BelowNormal; break;
                    case "3": priority = ProcessPriorityClass.Normal; break;
                    case "4": priority = ProcessPriorityClass.AboveNormal; break;
                    case "5": priority = ProcessPriorityClass.High; break;
                    case "6": priority = ProcessPriorityClass.RealTime; break;
                    default:
                        Console.WriteLine("1-6");
                        return;
                }

                process.PriorityClass = priority;
                Console.WriteLine("Priority changed successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void StartNewProcess()
    {
        Console.Write("Enter program name or path (example: notepad.exe): ");
        string path = Console.ReadLine();

        try
        {
            Process.Start(path);
            Console.WriteLine("Process started.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}