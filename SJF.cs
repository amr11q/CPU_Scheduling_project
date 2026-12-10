#nullable disable

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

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
                sumTat = sumTat + r.TurnaroundTime;
                sumWt = sumWt + r.WaitingTime;
            }
            AverageTat = sumTat / Processes.Count;
            AverageWt = sumWt / Processes.Count;

            
            Processes = Processes.OrderBy(r => IndexInOriginal(allProcesses, r.Pid)).ToList();
        }

        private int IndexInOriginal(List<Process> allProcesses, string pid)
        {
            for (int i = 0; i < allProcesses.Count; i++)
            {
                if (allProcesses[i].Pid == pid) return i;
            }
            return 999;
        }

        
        public string GanttAsText()
        {
            string text = "";
            for (int i = 0; i < Gantt.Count; i++)
            {
                text = text + Gantt[i].Start + "-" + Gantt[i].End + ": " + Gantt[i].Pid;
                if (i < Gantt.Count - 1) text = text + " | ";
            }
            return text;
        }

       
        public void Print(string title)
        {
            Console.WriteLine();
            Console.WriteLine("=== " + title + " ===");
            Console.WriteLine("Algorithm: Shortest Job First (SJF)");
            Console.WriteLine("Gantt Chart: " + GanttAsText());
            Console.WriteLine();
            Console.WriteLine(Pad("PID") + Pad("CT") + Pad("TAT") + Pad("WT"));
            Console.WriteLine(new string('-', 32));
            foreach (ProcessResult r in Processes)
            {
                Console.WriteLine(Pad(r.Pid) + Pad(r.CompletionTime.ToString()) +
                                  Pad(r.TurnaroundTime.ToString()) + Pad(r.WaitingTime.ToString()));
            }
            Console.WriteLine();
            Console.WriteLine("Average TAT: " + AverageTat.ToString("F2") +
                              "    Average WT: " + AverageWt.ToString("F2"));
            Console.WriteLine();
        }

        private string Pad(string value)
        {
            return value.PadRight(8);
        }
    }

    
    public class SJFScheduler
    {
       
        public static SchedulerResult Run(List<Process> input)
        {
            SchedulerResult result = new SchedulerResult();

            
            List<Process> remaining = new List<Process>(input);


            int time = Settings.StartFromZero ? 0 : input.Min(p => p.ArrivalTime);

            while (remaining.Count > 0)
            {
               
                List<Process> arrived = remaining.Where(p => p.ArrivalTime <= time).ToList();

             
                if (arrived.Count == 0)
                {
                    int nextArrival = remaining.Min(p => p.ArrivalTime);
                    result.Gantt.Add(new GanttSegment("Idle", time, nextArrival));
                    time = nextArrival;
                    continue;  
                }

              
              
                Process chosen = arrived
                    .OrderBy(p => p.BurstTime)      
                    .ThenBy(p => p.ArrivalTime)     
                    .First();

              
                int start = time;
                time = time + chosen.BurstTime;
                result.Gantt.Add(new GanttSegment(chosen.Pid, start, time));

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

  
    public class TestCase
    {
        public string Name;
        public List<Process> Processes;

        public TestCase(string name, List<Process> processes)
        {
            Name = name;
            Processes = processes;
        }
    }

    public class TestCases
    {
        public static List<TestCase> All()
        {
            List<TestCase> list = new List<TestCase>();

            list.Add(new TestCase("Test Case 1", new List<Process>
            {
                new Process("P1", 0, 7),
                new Process("P2", 2, 4),
                new Process("P3", 4, 1),
                new Process("P4", 5, 4)
            }));

            list.Add(new TestCase("Test Case 2", new List<Process>
            {
                new Process("P1", 0, 5),
                new Process("P2", 1, 2),
                new Process("P3", 3, 6),
                new Process("P4", 4, 1)
            }));

            list.Add(new TestCase("Test Case 3", new List<Process>
            {
                new Process("P1", 0, 8),
                new Process("P2", 1, 2),
                new Process("P3", 3, 1),
                new Process("P4", 15, 2)
            }));

            list.Add(new TestCase("Test Case 4", new List<Process>
            {
                new Process("P1", 0, 7),
                new Process("P2", 0, 4),
                new Process("P3", 2, 1),
                new Process("P4", 6, 2)
            }));

            list.Add(new TestCase("Test Case 5", new List<Process>
            {
                new Process("P1", 1, 8),
                new Process("P2", 2, 3),
                new Process("P3", 4, 5),
                new Process("P4", 6, 2)
            }));

            return list;
        }
    }

   
}
