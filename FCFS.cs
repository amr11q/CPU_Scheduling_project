using System;
using System.Collections.Generic;
using System.Linq;

namespace FCFSMODULE
{
    public sealed class FCFSProcess
    {
        public string Pid { get; set; }
        public int ArrivalTime { get; set; }
        public int BurstTime { get; set; }
        public int CompletionTime { get; set; }
        public int TurnaroundTime { get; set; }
        public int WaitingTime { get; set; }

        public FCFSProcess(string pid, int arrivalTime, int burstTime)
        {
            Pid = pid; ArrivalTime = arrivalTime; BurstTime = burstTime;
        }
    }

    public sealed class FCFSResult
    {
        public List<(string Pid, int Start, int End)> Gantt { get; } = new();
        public double AverageTAT { get; set; }
        public double AverageWT { get; set; }
        public double CpuUtilization { get; set; }
    }

    public static class FCFSScheduler
    {
        public static FCFSResult Run(List<FCFSProcess> processes)
        {
            if (processes == null || processes.Count == 0)
                throw new ArgumentException("Enter at least one process.");
            var ordered = processes.OrderBy(p => p.ArrivalTime).ToList();
            var result = new FCFSResult();
            int time = 0;
            double totalTat = 0, totalWt = 0;
            foreach (var p in ordered)
            {
                if (time < p.ArrivalTime)
                {
                    result.Gantt.Add(("Idle", time, p.ArrivalTime));
                    time = p.ArrivalTime;
                }
                int start = time;
                time += p.BurstTime;
                p.CompletionTime = time;
                p.TurnaroundTime = p.CompletionTime - p.ArrivalTime;
                p.WaitingTime = p.TurnaroundTime - p.BurstTime;
                totalTat += p.TurnaroundTime;
                totalWt += p.WaitingTime;
                result.Gantt.Add((p.Pid, start, time));
            }
            result.AverageTAT = totalTat / processes.Count;
            result.AverageWT = totalWt / processes.Count;
            int busy = processes.Sum(p => p.BurstTime);
            result.CpuUtilization = time > 0 ? busy * 100.0 / time : 0;
            return result;
        }
    }
}
