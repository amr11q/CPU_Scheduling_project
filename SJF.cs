
#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;

namespace OSScheduler
{
    public static class Settings
    {
        public const bool StartFromZero = false;
    }

    
    public class Process
    {
        public string Pid;
        public int ArrivalTime;
        public int BurstTime;

        public Process(string pid, int arrivalTime, int burstTime)
        {
            Pid = pid;
            ArrivalTime = arrivalTime;
            BurstTime = burstTime;
        }
    }

    
    public class GanttSegment
    {
        public string Pid;
        public int Start;
        public int End;

        public GanttSegment(string pid, int start, int end)
        {
            Pid = pid;
            Start = start;
            End = end;
        }
    }

    
    public class ProcessResult
    {
        public string Pid;
        public int CompletionTime;
        public int TurnaroundTime;
        public int WaitingTime;
    }

    
    public class SchedulerResult
    {
        public List<ProcessResult> Processes = new List<ProcessResult>();
        public List<GanttSegment> Gantt = new List<GanttSegment>();

        public double AverageTat;
        public double AverageWt;

        public void CalculateSummary(List<Process> allProcesses)
        {
            double sumTat = 0;
            double sumWt = 0;

            foreach (ProcessResult r in Processes)
            {
                sumTat += r.TurnaroundTime;
                sumWt += r.WaitingTime;
            }

            if (Processes.Count > 0)
            {
                AverageTat = sumTat / Processes.Count;
                AverageWt = sumWt / Processes.Count;
            }

           
            Processes = Processes
                .OrderBy(r => IndexInOriginal(allProcesses, r.Pid))
                .ToList();
        }

        private int IndexInOriginal(List<Process> allProcesses, string pid)
        {
            for (int i = 0; i < allProcesses.Count; i++)
            {
                if (allProcesses[i].Pid == pid)
                    return i;
            }

            return 999;
        }
    }

    
    public class SJFScheduler
    {
        public static SchedulerResult Run(List<Process> input)
        {
            if (input == null || input.Count == 0)
                throw new ArgumentException("Enter at least one process.");

            SchedulerResult result = new SchedulerResult();

            
            List<Process> remaining = new List<Process>(input);

            int time = Settings.StartFromZero
                ? 0
                : input.Min(p => p.ArrivalTime);

            while (remaining.Count > 0)
            {
                
                List<Process> arrived = remaining
                    .Where(p => p.ArrivalTime <= time)
                    .ToList();

              
                if (arrived.Count == 0)
                {
                    int nextArrival = remaining.Min(p => p.ArrivalTime);

                    result.Gantt.Add(
                        new GanttSegment("Idle", time, nextArrival)
                    );

                    time = nextArrival;
                    continue;
                }

                
                Process chosen = arrived
                    .OrderBy(p => p.BurstTime)
                    .ThenBy(p => p.ArrivalTime)
                    .First();

                int start = time;

                
                time += chosen.BurstTime;

                
                result.Gantt.Add(
                    new GanttSegment(chosen.Pid, start, time)
                );

               
                ProcessResult r = new ProcessResult();

                r.Pid = chosen.Pid;
                r.CompletionTime = time;
                r.TurnaroundTime = time - chosen.ArrivalTime;
                r.WaitingTime = r.TurnaroundTime - chosen.BurstTime;

                result.Processes.Add(r);

                
                remaining.Remove(chosen);
            }

            
            result.CalculateSummary(input);

            return result;
        }
    }
}
