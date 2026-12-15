using System;
using System.Collections.Generic;
using System.Linq;
using OSScheduler;
using PriorityNonPreemptiveModule;
using SRTFModule;
using FCFSMODULE;

internal class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("==========================================");
        Console.WriteLine("       CPU SCHEDULING ALGORITHMS");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. FCFS");
        Console.WriteLine("2. SJF - Non-Preemptive");
        Console.WriteLine("3. SRTF - Preemptive");
        Console.WriteLine("4. Priority - Non-Preemptive");
        Console.Write("Choose algorithm (1-4): ");
        string choice = Console.ReadLine()?.Trim() ?? "";
        if (choice is not ("1" or "2" or "3" or "4"))
        {
            Console.WriteLine("Invalid choice.");
            return;
        }

        int count = ReadInt("Enter number of processes: ", 1);
        var pids = new List<string>();
        var arrivals = new List<int>();
        var bursts = new List<int>();
        var priorities = new List<int>();
        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"\nProcess {i + 1}");
            Console.Write("PID (e.g. P1): ");
            string pid = (Console.ReadLine() ?? "").Trim();
            while (string.IsNullOrWhiteSpace(pid) || pids.Contains(pid, StringComparer.OrdinalIgnoreCase))
            {
                Console.Write("PID cannot be empty or duplicated. Enter another PID: ");
                pid = (Console.ReadLine() ?? "").Trim();
            }
            pids.Add(pid);
            arrivals.Add(ReadInt("Arrival Time: ", 0));
            bursts.Add(ReadInt("Burst Time: ", 1));
            if (choice == "4") priorities.Add(ReadInt("Priority (smaller number = higher priority): ", 1));
        }

        Console.WriteLine("\n--------------- RESULTS ---------------");
        switch (choice)
        {
            case "1": RunFCFS(pids, arrivals, bursts); break;
            case "2": RunSJF(pids, arrivals, bursts); break;
            case "3": RunSRTF(pids, arrivals, bursts); break;
            case "4": RunPriority(pids, arrivals, bursts, priorities); break;
        }
        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }

    private static void RunFCFS(List<string> ids, List<int> at, List<int> bt)
    {
        var input = ids.Select((id, i) => new FCFSProcess(id, at[i], bt[i])).ToList();
        var r = FCFSScheduler.Run(input);
        PrintGantt(r.Gantt.Select(x => (x.Pid, x.Start, x.End)));
        PrintRows(input.Select(p => (p.Pid, p.ArrivalTime, p.BurstTime, p.CompletionTime, p.TurnaroundTime, p.WaitingTime)));
        PrintAverages(r.AverageTAT, r.AverageWT, r.CpuUtilization);
    }

    private static void RunSJF(List<string> ids, List<int> at, List<int> bt)
    {
        var input = ids.Select((id, i) => new OSScheduler.Process(id, at[i], bt[i])).ToList();
        var r = SJFScheduler.Run(input);
        PrintGantt(r.Gantt.Select(g => (g.Pid, g.Start, g.End)));
        PrintRows(r.Processes.Select(p => { var x = input.First(q => q.Pid == p.Pid); return (p.Pid, x.ArrivalTime, x.BurstTime, p.CompletionTime, p.TurnaroundTime, p.WaitingTime); }));
        int start = input.Min(p => p.ArrivalTime);
        int end = r.Gantt.Count == 0 ? start : r.Gantt.Max(g => g.End);
        int busy = input.Sum(p => p.BurstTime);
        PrintAverages(r.AverageTat, r.AverageWt, end > start ? busy * 100.0 / (end - start) : 0);
    }


    private static void RunSRTF(List<string> ids, List<int> at, List<int> bt)
    {
        var input = ids.Select((id, i) => new SrtfProcess(id, at[i], bt[i])).ToList();

        var r = SrtfScheduler.Run(input);

        PrintGantt(r.Gantt.Select(g => (g.Pid, g.Start, g.End)));

        PrintRows(input.Select(p => (p.Pid, p.ArrivalTime, p.BurstTime,p.CompletionTime, p.TurnaroundTime,p.WaitingTime)));

        PrintAverages( r.AverageTAT,r.AverageWT,r.CpuUtilization);
    }


    private static void RunPriority(List<string> ids, List<int> at, List<int> bt, List<int> pr)
    {
        var input = ids.Select((id, i) => new PriorityProcess(id, at[i], bt[i], pr[i])).ToList();
        var r = PriorityNonPreemptiveScheduler.Run(input);
        PrintGantt(r.GanttChart.Select(g => (g.Label, g.StartTime, g.EndTime)));
        PrintRows(r.Processes.Select(p => (p.Pid, p.ArrivalTime, p.BurstTime, p.CompletionTime, p.TurnaroundTime, p.WaitingTime)));
        PrintAverages(r.AverageTurnaroundTime, r.AverageWaitingTime, r.CpuUtilization);
    }

    private static void PrintGantt(IEnumerable<(string Pid, int Start, int End)> segments)
    {
        Console.WriteLine("Gantt Chart:");
        Console.WriteLine(string.Join(" | ", segments.Select(s => $"{s.Start}-{s.End}: {s.Pid}")));
    }

    private static void PrintRows(IEnumerable<(string Pid, int AT, int BT, int CT, int TAT, int WT)> rows)
    {
        Console.WriteLine("\nPID\tAT\tBT\tCT\tTAT\tWT");
        foreach (var r in rows)
            Console.WriteLine($"{r.Pid}\t{r.AT}\t{r.BT}\t{r.CT}\t{r.TAT}\t{r.WT}");
    }

    private static void PrintAverages(double tat, double wt, double cpu)
    {
        Console.WriteLine($"\nAverage Turnaround Time: {tat:F2}");
        Console.WriteLine($"Average Waiting Time:    {wt:F2}");
        Console.WriteLine($"CPU Utilization:         {cpu:F2}%");
    }

    private static int ReadInt(string prompt, int minimum)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= minimum)
                return value;
            Console.WriteLine($"Please enter an integer greater than or equal to {minimum}.");
        }
    }
}
