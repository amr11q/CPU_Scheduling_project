using System;
using System.Collections.Generic;

namespace SRTFModule
{

public class SrtfProcess
{
    public string Pid;
    public int ArrivalTime;
    public int BurstTime;
    public int RemainingTime;
    public int CompletionTime;
    public int TurnaroundTime;
    public int WaitingTime;

    public SrtfProcess(string pid, int at, int bt)
    {
        Pid = pid;
        ArrivalTime = at;
        BurstTime = bt;
        RemainingTime = bt; 
    }
}

public class SrtfScheduler
{
    public static void Run(List<SrtfProcess> processes)
    {
        int time = 0;
        int completed = 0;
        int n = processes.Count;

        string currentLabel = "";
        int segmentStart = 0;
        List<string> ganttChart = new List<string>();

        while (completed < n)
        {
           
            SrtfProcess? shortest = null;

            foreach (SrtfProcess p in processes)
            {
                if (p.RemainingTime > 0 && p.ArrivalTime <= time)
                {
                    if (shortest == null || p.RemainingTime < shortest.RemainingTime)
                    {
                        shortest = p;
                    }
                }
            }

         
            if (shortest == null)
            {
                if (currentLabel != "Idle")
                {
                    if (currentLabel != "")
                        ganttChart.Add($"{currentLabel} ({segmentStart}-{time})");

                    currentLabel = "Idle";
                    segmentStart = time;
                }
                time++;
            }
            else
            {
               
                if (currentLabel != shortest.Pid)
                {
                    if (currentLabel != "")
                        ganttChart.Add($"{currentLabel} ({segmentStart}-{time})");

                    currentLabel = shortest.Pid;
                    segmentStart = time;
                }

                
                shortest.RemainingTime--;
                time++;

                
                if (shortest.RemainingTime == 0)
                {
                    shortest.CompletionTime = time;
                    completed++;
                }
            }
        }

        
        if (currentLabel != "")
            ganttChart.Add($"{currentLabel} ({segmentStart}-{time})");

      
        double sumTat = 0;
        double sumWt = 0;

        Console.WriteLine("=== 3. SRTF - Preemptive ===");
        Console.WriteLine("Gantt Chart: " + string.Join(" | ", ganttChart));
        Console.WriteLine("\nPID\tAT\tBT\tCT\tTAT\tWT");

        foreach (SrtfProcess p in processes)
        {
            p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
            p.WaitingTime = p.TurnaroundTime - p.BurstTime;

            sumTat += p.TurnaroundTime;
            sumWt += p.WaitingTime;

            Console.WriteLine($"{p.Pid}\t{p.ArrivalTime}\t{p.BurstTime}\t{p.CompletionTime}\t{p.TurnaroundTime}\t{p.WaitingTime}");
        }

        Console.WriteLine($"\nAverage TAT = {sumTat / n:F2}");
        Console.WriteLine($"Average WT  = {sumWt / n:F2}");
    }
}
}
