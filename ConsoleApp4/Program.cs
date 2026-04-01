using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Runtime.InteropServices;

namespace Sample
{
    class Program
    {
        static bool running = true;

        static void Main()
        {
            Console.Title = "Process Manager";
            Thread displayThread = new Thread(DisplayProcesses);
            displayThread.Start();

            while (running)
            {
                Console.WriteLine("\nВведи команду:");
                Console.WriteLine("1 - Завершити процес");
                Console.WriteLine("2 - Змінити пріоритет");
                Console.WriteLine("3 - Запустити процес");
                Console.WriteLine("0 - Вихід");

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
                        StartProcess();
                        break;

                    case "0":
                        running = false;
                        break;
                }
            }
        }

        static void DisplayProcesses()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("ID      Name                      Priority");

                var processes = Process.GetProcesses().OrderBy(p => p.Id);

                foreach (var p in processes)
                {
                    string safeName;
                    string safePriority;
                    try
                    {
                        safeName = p.ProcessName;
                        safePriority = p.PriorityClass.ToString();
                    }
                    catch
                    {
                        safeName = "Access denied";
                        safePriority = "Access denied";
                    }

                    Console.WriteLine("{0,-8} {1,-25} {2}", p.Id, safeName, safePriority);
                }

                Thread.Sleep(10000); 
            }
        }

        static void KillProcess()
        {
            Console.Write("Введить ID процесу: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    Process p = Process.GetProcessById(id);
                    p.Kill();
                    Console.WriteLine("Процес завершено");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
        }

        static void ChangePriority()
        {
            Console.Write("Введить ID процесу: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                try
                {
                    Process p = Process.GetProcessById(id);

                    Console.WriteLine("Оберіть пріоритет:");
                    Console.WriteLine("1 - Idle");
                    Console.WriteLine("2 - BelowNormal");
                    Console.WriteLine("3 - Normal");
                    Console.WriteLine("4 - AboveNormal");
                    Console.WriteLine("5 - High");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1": p.PriorityClass = ProcessPriorityClass.Idle; break;
                        case "2": p.PriorityClass = ProcessPriorityClass.BelowNormal; break;
                        case "3": p.PriorityClass = ProcessPriorityClass.Normal; break;
                        case "4": p.PriorityClass = ProcessPriorityClass.AboveNormal; break;
                        case "5": p.PriorityClass = ProcessPriorityClass.High; break;
                    }

                    Console.WriteLine("Пріоритет змінено");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Помилка: " + ex.Message);
                }
            }
        }

        static void StartProcess()
        {
            Console.Write("Введи шлях до .exe: ");
            string path = Console.ReadLine();

            try
            {
                Process.Start(path);
                Console.WriteLine("Процес запущено");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Помилка: " + ex.Message);
            }
        }

        [DllImport("user32.dll")]
        static extern int MessageBox(IntPtr hWnd, string text, string caption, int options);
    }
}