
using System;
using System.Collections.Generic;
using System.Linq;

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

   
    public class SrtfGanttSegment
    {
        public string Pid;
        public int Start;
        public int End;

        public SrtfGanttSegment(string pid, int start, int end)
        {
            Pid = pid;
            Start = start;
            End = end;
        }
    }

    
    public class SrtfResult
    {
        public List<SrtfGanttSegment> Gantt = new List<SrtfGanttSegment>();

        public double AverageTAT;
        public double AverageWT;
        public double CpuUtilization;
    }

    public class SrtfScheduler
    {
        public static SrtfResult Run(List<SrtfProcess> processes)
        {
            if (processes == null || processes.Count == 0)
                throw new ArgumentException("Enter at least one process.");

            SrtfResult result = new SrtfResult();

            int time = processes.Min(p => p.ArrivalTime);
            int completed = 0;
            int n = processes.Count;

            string currentLabel = "";
            int segmentStart = time;

            while (completed < n)
            {
                SrtfProcess shortest = null;

               
                foreach (SrtfProcess p in processes)
                {
                    if (p.RemainingTime > 0 && p.ArrivalTime <= time)
                    {
                        if (shortest == null ||
                            p.RemainingTime < shortest.RemainingTime)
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
                        {
                            result.Gantt.Add(
                                new SrtfGanttSegment(
                                    currentLabel, segmentStart, time));
                        }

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
                        {
                            result.Gantt.Add(
                                new SrtfGanttSegment(
                                    currentLabel, segmentStart, time));
                        }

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
            {
                result.Gantt.Add(
                    new SrtfGanttSegment(
                        currentLabel, segmentStart, time));
            }

            
            double sumTat = 0;
            double sumWt = 0;

            foreach (SrtfProcess p in processes)
            {
                p.TurnaroundTime =
                    p.CompletionTime - p.ArrivalTime;

                p.WaitingTime =
                    p.TurnaroundTime - p.BurstTime;

                sumTat += p.TurnaroundTime;
                sumWt += p.WaitingTime;
            }

            result.AverageTAT = sumTat / n;
            result.AverageWT = sumWt / n;

            int busy = processes.Sum(p => p.BurstTime);
            int startTime = processes.Min(p => p.ArrivalTime);

            result.CpuUtilization =
                time > startTime
                ? busy * 100.0 / (time - startTime)
                : 0;

            return result;
        }
    }
}
