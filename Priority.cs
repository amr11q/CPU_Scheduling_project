
using System;
using System.Collections.Generic;
using System.Linq;

namespace PriorityNonPreemptiveModule
{


    public sealed class PriorityProcess
    {
        public string Pid { get; }
        public int ArrivalTime { get; }
        public int BurstTime { get; }
        public int Priority { get; }

        public int CompletionTime { get; private set; }
        public int TurnaroundTime { get; private set; }
        public int WaitingTime { get; private set; }

        public PriorityProcess(
            string pid,
            int arrivalTime,
            int burstTime,
            int priority)
        {
            if (string.IsNullOrWhiteSpace(pid))
                throw new ArgumentException(
                    "PID cannot be empty.", nameof(pid));

            if (arrivalTime < 0)
                throw new ArgumentOutOfRangeException(
                    nameof(arrivalTime));

            if (burstTime <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(burstTime));

            if (priority <= 0)
                throw new ArgumentOutOfRangeException(
                    nameof(priority));

            Pid = pid.Trim();
            ArrivalTime = arrivalTime;
            BurstTime = burstTime;
            Priority = priority;
        }

        internal void SetResults(int completionTime)
        {
            long minimumCompletion =
                (long)ArrivalTime + BurstTime;

            if (completionTime < minimumCompletion)
                throw new ArgumentOutOfRangeException(
                    nameof(completionTime));

            CompletionTime = completionTime;

            TurnaroundTime = CompletionTime - ArrivalTime;

            WaitingTime = TurnaroundTime - BurstTime;
        }
    }




    public sealed class PriorityGanttBlock
    {
        public string Label { get; }
        public int StartTime { get; }
        public int EndTime { get; }
        public bool IsIdle { get; }

        internal PriorityGanttBlock(
            string label,
            int startTime,
            int endTime,
            bool isIdle)
        {
            if (string.IsNullOrWhiteSpace(label))
                throw new ArgumentException(nameof(label));

            if (startTime < 0 || endTime <= startTime)
                throw new ArgumentException(
                    "Invalid Gantt block time interval.");

            Label = label;
            StartTime = startTime;
            EndTime = endTime;
            IsIdle = isIdle;
        }
    }




    public sealed class PriorityScheduleResult
    {
        public IReadOnlyList<PriorityProcess> Processes { get; }
        public IReadOnlyList<PriorityGanttBlock> GanttChart { get; }

        public double AverageTurnaroundTime { get; }
        public double AverageWaitingTime { get; }
        public double CpuUtilization { get; }

        internal PriorityScheduleResult(
            List<PriorityProcess> processes,
            List<PriorityGanttBlock> ganttChart)
        {
            Processes = processes.AsReadOnly();
            GanttChart = ganttChart.AsReadOnly();

            int count = processes.Count;

            AverageTurnaroundTime = count > 0
                ? processes.Average(p => p.TurnaroundTime)
                : 0;

            AverageWaitingTime = count > 0
                ? processes.Average(p => p.WaitingTime)
                : 0;

            long busyTime = 0;

            foreach (PriorityGanttBlock block in ganttChart)
            {
                if (!block.IsIdle)
                {
                    busyTime +=
                        (long)block.EndTime - block.StartTime;
                }
            }

            long totalTime = ganttChart.Count > 0
                ? ganttChart[ganttChart.Count - 1].EndTime
                : 0;

            CpuUtilization = totalTime > 0
                ? (double)busyTime / totalTime * 100.0
                : 0;
        }
    }




    public static class PriorityNonPreemptiveScheduler
    {
        public static PriorityScheduleResult Run(
            List<PriorityProcess> inputProcesses)
        {
          
            if (inputProcesses == null)
                throw new ArgumentNullException(
                    nameof(inputProcesses));

         
            List<PriorityProcess> processes =
                new List<PriorityProcess>();

            HashSet<string> usedPids =
                new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (PriorityProcess p in inputProcesses)
            {
                if (p == null)
                    throw new ArgumentException(
                        "Process list cannot contain null values.");

                if (!usedPids.Add(p.Pid))
                    throw new ArgumentException(
                        $"Duplicate PID found: {p.Pid}");

                processes.Add(new PriorityProcess(
                    p.Pid,
                    p.ArrivalTime,
                    p.BurstTime,
                    p.Priority
                ));
            }

            int n = processes.Count;

         
            List<PriorityGanttBlock> gantt =
                new List<PriorityGanttBlock>();

            bool[] completed = new bool[n];

            int currentTime = 0;
            int completedCount = 0;

         
            while (completedCount < n)
            {
                int selectedIndex = -1;

                for (int i = 0; i < n; i++)
                {
                    PriorityProcess current = processes[i];

                    if (completed[i] ||
                        current.ArrivalTime > currentTime)
                    {
                        continue;
                    }

                    if (selectedIndex == -1)
                    {
                        selectedIndex = i;
                        continue;
                    }

                    PriorityProcess selected =
                        processes[selectedIndex];

                  
                    bool higherPriority =
                        current.Priority < selected.Priority;

                 
                    bool earlierArrival =
                        current.Priority == selected.Priority &&
                        current.ArrivalTime < selected.ArrivalTime;

                    bool lowerPid =
                        current.Priority == selected.Priority &&
                        current.ArrivalTime == selected.ArrivalTime &&
                        string.Compare(
                            current.Pid,
                            selected.Pid,
                            StringComparison.OrdinalIgnoreCase) < 0;

                    if (higherPriority || earlierArrival || lowerPid)
                    {
                        selectedIndex = i;
                    }
                }

                if (selectedIndex == -1)
                {
                    int nextArrival = int.MaxValue;

                    for (int i = 0; i < n; i++)
                    {
                        if (!completed[i] &&
                            processes[i].ArrivalTime < nextArrival)
                        {
                            nextArrival =
                                processes[i].ArrivalTime;
                        }
                    }

                    gantt.Add(new PriorityGanttBlock(
                        "IDLE",
                        currentTime,
                        nextArrival,
                        true
                    ));

                    currentTime = nextArrival;

                    continue;
                }

             
                PriorityProcess selectedProcess =
                    processes[selectedIndex];

                int startTime = currentTime;

                currentTime = checked(
                    currentTime + selectedProcess.BurstTime
                );

             
                selectedProcess.SetResults(currentTime);

                
                gantt.Add(new PriorityGanttBlock(
                    selectedProcess.Pid,
                    startTime,
                    currentTime,
                    false
                ));

                completed[selectedIndex] = true;
                completedCount++;
            }

            return new PriorityScheduleResult(
                processes,
                gantt
            );
        }
    }
}
