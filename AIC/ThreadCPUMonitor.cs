using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using Hello.Presentation;
using System.Runtime.InteropServices;

public class ThreadCpuMonitor
{
    public static void GetThreadCpuTimes()
    {
        int currentPid = Process.GetCurrentProcess().Id;
        string tasksPath = $"/proc/{currentPid}/task";

        if (!Directory.Exists(tasksPath))
        {
            Console.WriteLine($"Error: {tasksPath} not found.");
            return;
        }

        foreach (string taskDir in Directory.EnumerateDirectories(tasksPath))
        {
            string tidString = Path.GetFileName(taskDir);
            if (int.TryParse(tidString, out int tid))
            {
                string statFilePath = Path.Combine(taskDir, "stat");
                if (File.Exists(statFilePath))
                {
                    try
                    {
                        string statContent = File.ReadAllText(statFilePath);
                        string[] parts = statContent.Split(' ');

                        // utime is the 14th field (index 13)
                        // stime is the 15th field (index 14)
                        if (parts.Length > 14 && long.TryParse(parts[13], out long utime) && long.TryParse(parts[14], out long stime))
                        {
                            long totalCpuTimeTicks = utime + stime;
                            // You would need to get the system's clock ticks per second
                            // to convert this to a time unit like milliseconds or seconds.
                            // This often involves P/Invoking to sysconf(_SC_CLK_TCK).
                            Console.WriteLine($"Thread ID: {tid}, CPU Time (ticks): {totalCpuTimeTicks}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error reading stat file for thread {tid}: {ex.Message}");
                    }
                }
            }
        }
    }

    public static void GetThreadCpuTimes2()
    {
        Console.WriteLine("ThreadCpuMonitor2");
        var myProcess = Process.GetCurrentProcess();

        int myPid = Process.GetCurrentProcess().Id;
        // Get the collection of threads for the current process
        ProcessThreadCollection threads = myProcess.Threads;

        // Iterate through the threads and display their properties
        foreach (ProcessThread thread in threads)
        {
            Console.WriteLine($"  Thread ID: {thread.Id}");
            Console.WriteLine($"  Base Priority: {thread.BasePriority}");
            Console.WriteLine($"  Current Priority: {thread.CurrentPriority}");
            try
            {
                var startTime = thread.StartTime;
                Console.WriteLine($"  Start Time: {startTime}");
            }
            catch (Exception ex)
            {
            }
            Console.WriteLine($"  Total Processor Time: {thread.TotalProcessorTime}");
            Console.WriteLine($"  User Processor Time: {thread.UserProcessorTime}");
            Console.WriteLine($"  Thread State: {thread.ThreadState}");
            try
            {
                var waitReason = thread.WaitReason;
                Console.WriteLine($"  Wait Reason: {waitReason}");
            }
            catch (Exception ex)
            {
            }
            Console.WriteLine("-----------------------------------");
        }
    }

    public static void GetThreadCpuTimes3()
    {
        Console.WriteLine("ThreadCpuMonitor3");
        Actions.JWriteLine("ThreadCpuMonitor3");
        var myProcess = Process.GetCurrentProcess();
        myProcess.Refresh();

        int myPid = Process.GetCurrentProcess().Id;
        // Get the collection of threads for the current process
        ProcessThreadCollection threads = myProcess.Threads;

        foreach (ProcessThread thread in threads)
        {
            try
            {
                Process process = Process.GetProcessById(thread.Id);

                StringBuilder sbProcessD = new StringBuilder();
                sbProcessD.Append(string.Format($"Process Name: {process.ProcessName}"));
                sbProcessD.Append(string.Format($" Process ID: {process.Id}"));
                sbProcessD.Append(string.Format($" Main Window Title: {process.MainWindowTitle}"));
                sbProcessD.Append(string.Format($" TotalProcessorTime: {process.TotalProcessorTime.TotalNanoseconds}"));
                sbProcessD.Append(string.Format($" UserProcessorTime: {process.UserProcessorTime.TotalNanoseconds}"));
                Console.WriteLine(sbProcessD.ToString());
                Actions.JWriteLine(sbProcessD.ToString());
            }
            catch (Exception ex)
            {
            }           
        }

            
        // Iterate through the threads and display their properties

        string headingId = "Thread ID";
        string headingBasePriority = "Base Priority";
        string headingCurrentPriority = "Current Priority";
        string headingStartTime = "StartTime";
        string headingTotalProcessorTime = "Total Processor Time";
        string headindUserProcessingTime = "Total User Time";
        string headingThreadState = "Thread; State";
        string headingWaitReawson = "Wait Reason";

        string heading = string.Format("{0},{1},{2},{3},{4},{5},{6},{7}",
            headingId,
            headingBasePriority,
            headingCurrentPriority,
            headingStartTime,
            headingTotalProcessorTime,
            headindUserProcessingTime,
            headingThreadState,
            headingWaitReawson);

        Console.WriteLine(heading);
        Actions.JWriteLine(heading);        

       
        foreach (ProcessThread thread in threads)
        {
            string strId = string.Format("{0}", thread.Id);
            string strBasePriority = string.Format("{0}", thread.BasePriority);
            string strCurrentPriority = string.Format("{0}", thread.CurrentPriority);
            string strStartTime = "";
            try
            {
                strStartTime = string.Format("{0}", thread.StartTime);
            }
            catch (Exception ex)
            {
            }
            string strTotalProcessorTime = string.Format("{0}", thread.TotalProcessorTime.TotalNanoseconds);
            string strUserProcessorTime = string.Format("{0}", thread.UserProcessorTime.TotalNanoseconds);
            string strUserThreadState = string.Format("{0}", thread.ThreadState);
            string strWaitReason = "";
            try
            {
                strWaitReason = string.Format("{0}", thread.WaitReason);
            }
            catch (Exception ex)
            {
            }
            string encoded = string.Format(
                "{0},{1},{2},{3},{4},{5},{6},{7}",
                strId,
                strBasePriority,
                strCurrentPriority,
                strStartTime,
                strTotalProcessorTime,
                strUserProcessorTime,
                strUserThreadState,
                strWaitReason);
            Console.WriteLine(encoded);
            Actions.JWriteLine(encoded);            
        }
    }

    public static List<int> GetThreadIds(int pid)
    {
        var threadIds = new List<int>();
        var taskDirectory = $"/proc/{pid}/task/";

        if (!Directory.Exists(taskDirectory))
        {
            // The process does not exist or has already exited
            throw new ArgumentException($"Process with PID {pid} not found.");
        }

        try
        {
            // Enumerate the subdirectories under /proc/[pid]/task/
            // Each subdirectory name is a thread ID (TID)
            var tidDirectories = Directory.EnumerateDirectories(taskDirectory);
            foreach (var dir in tidDirectories)
            {
                var tid = Path.GetFileName(dir);
                if (int.TryParse(tid, out int threadId))
                {
                    threadIds.Add(threadId);
                }
            }
        }
        catch (Exception ex)
        {
            // Handle exceptions like permissions errors
            Console.WriteLine($"An error occurred while reading /proc: {ex.Message}");
        }

        return threadIds;
    }

    public static void ThreadsForProc()
    {
        // Example usage: get thread IDs for the current process
        int currentPid = System.Diagnostics.Process.GetCurrentProcess().Id;
        Console.WriteLine($"Getting threads for PID: {currentPid}");

        List<int> threads = GetThreadIds(currentPid);

        if (threads.Any())
        {
            Console.WriteLine("Thread IDs:");
            foreach (var threadId in threads)
            {

                string statString = string.Format($"/proc/{threadId}/stat");
                // Open the file to read from.
                string readText = "";
                try
                {
                    readText = File.ReadAllText(statString);
                }
                catch (Exception ex)
                {
                }
                //Console.WriteLine(string.Format("{0}: {1}", statString2, readText2));
                // Because the executable name in field (2) can contain spaces and parentheses, the
                // standard scanf is unreliable. When parsing, the recommended method is to find the
                // first and last parentheses () to correctly isolate the executable name, and then 
                // parse the remaining fields. 
                    int leftParenFirstInstance = readText.IndexOf('(');
                string substringStartAtFirstLeftParen = readText.Substring(leftParenFirstInstance);
                int rightParenLastInstance = substringStartAtFirstLeftParen.LastIndexOf(')');
                string threadName = substringStartAtFirstLeftParen.Substring(0, rightParenLastInstance + 1);
              
                Console.WriteLine($"  - {threadId} {threadName}");
            }
        }
        else
        {
            Console.WriteLine("No threads found.");
        }
    }

    public class ThreadTimesFromProc
    {
        private int _threadId;
        private int _utime;
        private int _stime;
        public ThreadTimesFromProc()
        {
        }
        public ThreadTimesFromProc(int threadId, int utime, int stime)
        {
            _threadId = threadId;
            _utime = utime;
            _stime = stime;
        }
        public int ThreadId { get { return _threadId; } set { _threadId = value; } }
        public int UTime { get { return _utime; } set { _utime = value; } }
        public int STime { get { return _stime; } set { _stime = value; } }
    }

    public static List<ThreadTimesFromProc> ThreadTimesForProc()
    {

        List<ThreadTimesFromProc> threadTimesFromProc = new List<ThreadTimesFromProc>();

        // Example usage: get thread IDs for the current process
        int currentPid = System.Diagnostics.Process.GetCurrentProcess().Id;
        Console.WriteLine($"Getting threads for PID: {currentPid}");

        string statString1 = string.Format($"/proc/{currentPid}/stat");
        // Open the file to read from.#if JUNK1
        string readText1 = File.ReadAllText(statString1);
        Console.WriteLine(string.Format("{0}: {1}", statString1, readText1));




        List<int> threads = GetThreadIds(currentPid);

        if (threads.Any())
        {
            Console.WriteLine("Thread IDs:");
            foreach (var threadId in threads)
            {
                Console.WriteLine($"  - {threadId}");


                string statString = string.Format($"/proc/{currentPid}/task/{threadId}/stat");
                // Open the file to read from.
                string readText = File.ReadAllText(statString);
                Console.WriteLine(string.Format("{0}: {1}", statString, readText));

                string statString2 = string.Format($"/proc/{threadId}/stat");
                // Open the file to read from.
                string readText2 = File.ReadAllText(statString2);
                Console.WriteLine(string.Format("{0}: {1}", statString2, readText2));


                // Because the executable name in field (2) can contain spaces and parentheses, the
                // standard scanf is unreliable. When parsing, the recommended method is to find the
                // first and last parentheses () to correctly isolate the executable name, and then 
                // parse the remaining fields. 
                int leftParenFirstInstance = readText.IndexOf('(');
                string substringAfterFirstLeftParen = readText.Substring(leftParenFirstInstance + 1);
                int rightParenLastInstance = substringAfterFirstLeftParen.LastIndexOf(')');
                string substringAfterLastRightParen = substringAfterFirstLeftParen.Substring(rightParenLastInstance + 1);
                string[] elements = substringAfterLastRightParen.Split(' ');
                //Console.WriteLine(string.Format("{0} has {1} elements", substringAfterLastRightParen, elements.Length));
                // for (int ii = 0; ii < elements.Length; ii++)
                // {
                //     Console.WriteLine(string.Format("element[{0}] {1}",
                //         string.Format("{0}", ii).PadLeft(2),
                //         elements[ii]));
                // }
                string utime = elements[12];
                string stime = elements[13];
                //Console.WriteLine(string.Format("utime {0} stime {1}", utime, stime));
                int utimeInt = -1;
                int stimeInt = -1;
                //Console.WriteLine(string.Format("thread {0} utime {1} stime {2}", threadId, utime, stime));
                try
                {
                    utimeInt = Convert.ToInt32(utime);
                    stimeInt = Convert.ToInt32(stime);
                }
                catch (Exception ex)
                {
                }

                threadTimesFromProc.Add(new ThreadTimesFromProc(threadId, utimeInt, stimeInt));


                // Because the executable name in field (2) can contain spaces and parentheses, the
                // standard scanf is unreliable. When parsing, the recommended method is to find the
                // first and last parentheses () to correctly isolate the executable name, and then 
                // parse the remaining fields. 
                int leftParenFirstInstance2 = readText2.IndexOf('(');
                string substringAfterFirstLeftParen2 = readText2.Substring(leftParenFirstInstance2 + 1);
                int rightParenLastInstance2 = substringAfterFirstLeftParen2.LastIndexOf(')');
                string substringAfterLastRightParen2 = substringAfterFirstLeftParen2.Substring(rightParenLastInstance2 + 1);
                string[] elements2 = substringAfterLastRightParen2.Split(' ');
                //Console.WriteLine(string.Format("{0} has {1} elements", substringAfterLastRightParen, elements.Length));
                // for (int ii = 0; ii < elements.Length; ii++)
                // {
                //     Console.WriteLine(string.Format("element[{0}] {1}",
                //         string.Format("{0}", ii).PadLeft(2),
                //         elements[ii]));
                // }
                string utime2 = elements[12];
                string stime2 = elements[13];
                //Console.WriteLine(string.Format("utime {0} stime {1}", utime, stime));
                int utimeInt2 = -1;
                int stimeInt2 = -1;
                //Console.WriteLine(string.Format("thread {0} utime {1} stime {2}", threadId, utime, stime));
                try
                {
                    utimeInt2 = Convert.ToInt32(utime2);
                    stimeInt2 = Convert.ToInt32(stime2);
                }
                catch (Exception ex)
                {
                }
                

                Console.WriteLine(String.Format("utime {0} stime {1} utime2 {2} stime2 {3}",
                    utimeInt, stimeInt, utimeInt2, stimeInt2));
                  

            }
        }
        else
        {
            // Console.WriteLine("No threads found.");
        }
        
        return threadTimesFromProc;
    }



    public static void DisplayThreadTimesFromProc(List<ThreadTimesFromProc> threadTimesFromProc)
    {
        Console.WriteLine(string.Format("ThreadTimes for {0} threads", threadTimesFromProc.Count));
        for (int ii = 0; ii < threadTimesFromProc.Count; ii++)
        {
            Console.WriteLine(string.Format("thread[{0}] id {1} utime {2} stime {3}",
                string.Format("{0}", ii).PadLeft(2),
                string.Format("{0}", threadTimesFromProc[ii].ThreadId).PadLeft(6),
                string.Format("{0}", threadTimesFromProc[ii].UTime).PadLeft(6),
                string.Format("{0}", threadTimesFromProc[ii].STime).PadLeft(6)));
        }
    }

    public static TimeSpan MsSinceBoot()
    {
        long millisecondsSinceBoot = Environment.TickCount64;
        return TimeSpan.FromMilliseconds(millisecondsSinceBoot);
    }

    // Define the rusage struct
    [StructLayout(LayoutKind.Sequential)]
    public struct RUsage
    {
        public TimeVal ru_utime;    // user time used
        public TimeVal ru_stime;    // system time used
        public IntPtr ru_maxrss;    // maximum resident set size
        public IntPtr ru_ixrss;     // integral shared memory size
        public IntPtr ru_idrss;     // integral unshared data size
        public IntPtr ru_isrss;     // integral unshared stack size
        public IntPtr ru_minflt;    // page reclaims (soft page faults)
        public IntPtr ru_majflt;    // page faults (hard page faults)
        public IntPtr ru_nswap;     // swaps
        public IntPtr ru_inblock;   // block input operations
        public IntPtr ru_oublock;   // block output operations
        public IntPtr ru_msgsnd;    // messages sent
        public IntPtr ru_msgrcv;    // messages received
        public IntPtr ru_nsignals;  // signals received
        public IntPtr ru_nvcsw;     // voluntary context switches
        public IntPtr ru_nivcsw;    // involuntary context switches
    }

    // Define the timeval struct
    [StructLayout(LayoutKind.Sequential)]
    public struct TimeVal
    {
        public long tv_sec;     // seconds
        public long tv_usec;    // microseconds
    }

    // Import the getrusage function
    [DllImport("libc", SetLastError = true)]
    public static extern int getrusage(int who, out RUsage usage);

    public const int RUSAGE_THREAD = 1;




}
