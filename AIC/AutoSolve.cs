//#define SOLVE_ONLY
#define DO_TIMING
//#define DO_TIMING_NOT_STEP
#define NEW_ORDER
//#define DISPLAY_GAMEBOARDS
#define FAULT_INFO


using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Text.RegularExpressions;


namespace Hello.Presentation
{
    public partial class Actions
    {
#if FAULT_INFO
        private class FaultInfo
        {
            public static int processId = -1;

            private string _pid;
            private string _program;
            private string _minor;
            private string _major;
            public FaultInfo()
            {
                if (processId == -1)
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    processId = currentProcess.Id;
                }
                _pid = "";
                _program = "";
                _minor = "";
                _major = "";
            }
            public FaultInfo(string pid, string program, string minor, string major)
            {
                if (processId == -1)
                {
                    Process currentProcess = Process.GetCurrentProcess();
                    processId = currentProcess.Id;
                }
                _pid = pid;
                _program = program;
                _minor = minor;
                _major = major;
            }
            public FaultInfo(FaultInfo fi)
            {
                _pid = fi.PID;
                _program = fi.Program;
                _minor = fi.Minor;
                _major = fi.Major;
            }
            public string PID { get { return _pid; } }
            public string Program { get { return _program; } }
            public string Minor { get { return _minor; } }
            public string Major { get { return _major; } }
            public void WriteToJournal(string label)
            {
                J2WriteLine(string.Format("{0} Minor {1} Major {2}",
                    string.Format("{0}", label).PadLeft(9),
                    string.Format("{0}", Minor).PadLeft(5),
                    string.Format("{0}", Major).PadLeft(5)));
            }
            public void SetValues(string pid, string program, string minor, string major)
            {
                _pid = pid;
                _program = program;
                _minor = minor;
                _major = major;
            }
            
        }
        private static FaultInfo ReadProcessFaults()
        {
            return ReadProcessFaultsX(FaultInfo.processId);
        }

        private static FaultInfo ReadProcessFaultsX(int processId)
        {
            try
            {

                // Start the 'ps' command to get process information (PID, PPID, State, Command)
                using (Process process = new Process())
                {
                    process.StartInfo.FileName = "/bin/ps"; // Path to the ps executable
                                                            //process.StartInfo.Arguments = string.Format("-eo pid,ppid,state,cmd | grep {0}", processId);
                    process.StartInfo.Arguments = string.Format("-p {0} -o pid,comm,minflt,majflt", processId);
                    // Options for ps
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true; // Redirect error for troubleshooting
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true; // Don't create a new window for the process

                    process.Start();

                    // Read the output
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd(); // Capture error output

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        //string[] lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                        // Parse the output line by line
                        foreach (string originalLine in output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            string line = originalLine.TrimStart();

                            // Skip header line (e.g., PID PPID STATE CMD)
                            if (line.StartsWith("PID")) continue;

                            // convert multiple whitespaces to single whitespace
                            string modifiedString = Regex.Replace(line, @"\s+", " ");

                            // Use regular expressions or string splitting to extract data

                            string[] elements = modifiedString.Split(' ');
                            // Console.WriteLine(string.Format(
                            //     "ProcessId {0} Program {1} Minor faults {2} MajorFaults{3}",
                            //     elements[0], elements[1], elements[2], elements[3]));
                            return new FaultInfo(elements[0], elements[1], elements[2], elements[3]);
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error executing ps command. Exit code: {process.ExitCode}");
                        Console.WriteLine($"Error output: {error}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            return new FaultInfo();
        }

        private static FaultInfo InternalFaultInfo = new FaultInfo();

        public static void WriteProcessFaultsToJournal(string label)
        {
            UpdateInternalFaultInfo();
            InternalFaultInfo.WriteToJournal(label);
        }

        private static void UpdateInternalFaultInfo()
        {
            UpdateInternalFaultInfoX(FaultInfo.processId);
        }

        private static void UpdateInternalFaultInfoX(int processId)
        {
            try
            {

                // Start the 'ps' command to get process information (PID, PPID, State, Command)
                using (Process process = new Process())
                {
                    process.StartInfo.FileName = "/bin/ps"; // Path to the ps executable
                                                            //process.StartInfo.Arguments = string.Format("-eo pid,ppid,state,cmd | grep {0}", processId);
                    process.StartInfo.Arguments = string.Format("-p {0} -o pid,comm,minflt,majflt", processId);
                    // Options for ps
                    process.StartInfo.RedirectStandardOutput = true;
                    process.StartInfo.RedirectStandardError = true; // Redirect error for troubleshooting
                    process.StartInfo.UseShellExecute = false;
                    process.StartInfo.CreateNoWindow = true; // Don't create a new window for the process

                    process.Start();

                    // Read the output
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd(); // Capture error output

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        //string[] lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                        // Parse the output line by line
                        foreach (string originalLine in output.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries))
                        {
                            string line = originalLine.TrimStart();

                            // Skip header line (e.g., PID PPID STATE CMD)
                            if (line.StartsWith("PID")) continue;

                            // convert multiple whitespaces to single whitespace
                            string modifiedString = Regex.Replace(line, @"\s+", " ");

                            // Use regular expressions or string splitting to extract data

                            string[] elements = modifiedString.Split(' ');
                            // Console.WriteLine(string.Format(
                            //     "ProcessId {0} Program {1} Minor faults {2} MajorFaults{3}",
                            //     elements[0], elements[1], elements[2], elements[3]));
                            //return new FaultInfo(elements[0], elements[1], elements[2], elements[3]);
                            InternalFaultInfo.SetValues(elements[0], elements[1], elements[2], elements[3]);
                            return; 
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error executing ps command. Exit code: {process.ExitCode}");
                        Console.WriteLine($"Error output: {error}");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
            }
            InternalFaultInfo.SetValues("<Unknown>", "<Unknown>", "<Unknown>", "<Unknown>");

            return;
        }

#endif

        private static int stepCount;

        private void autoSolveSolve()
        {


#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            var timerJwrite = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.SolveClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            timerJwrite.Start();
            JWriteLine(string.Format("Solve_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
            timerJwrite.Stop();
            TimeSpan timeTakenJwrite = timerJwrite.Elapsed;
            JWriteLine(string.Format("Jwrite_{0} {1} microseconds", stepCount, timeTakenJwrite.TotalMicroseconds));
#endif
        }
        private void autoSimpleColoring()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif            
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.SimpleColoringClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING            
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("SimpleColoring_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }
        private void autoXWing()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.XWingClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("XWing_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }
        private void autoYWing()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.YWingClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("YWing_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif
        }
        private void autoXYZWing()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.XYZWingClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("XYZWing_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }
        private void autoWXYZWing()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif            
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.WXYZWingClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("WXYZWing_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }
        private void autoXYChain()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            bQuickXYChain = true;
            mvm.XYChainClick();
            bQuickXYChain = false;
            //mvm.bRepressDebug = false;
#if DO_TIMING            
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("XYChain_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }
        private void autoSwordfish()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.SwordfishClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("Swordfish_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }

        // If we change the order of operations per the SudokuWiki
        // The following example does not work with rectangle elimination
        //
        // 8 6 9 158 2 4 7 3 158
        // 5 4 18 3 7 9 2 6 18
        // 2 3 7 158 15 6 159 189 4
        // 7 125 12 9 3 25 8 4 6
        // 6 25 3 4 8 1 59 279 57
        // 9 8 4 57 6 257 15 12 3
        // 3 12 128 17 4 78 6 5 9
        // 18 7 5 6 9 3 4 18 2
        // 4 9 6 2 15 58 3 178 178
        //
        // the algorith eliminates the 1 in both C5 abd I5
        //
        // strong link is C5 and I5
        //
        // if C5 is base, then we eliminate the 1 in I5 and C8
        // if I5 is the base, then we eliminat the 1 in C5 and I9
        //
        // However, one of C5 and I5 must be a 1
        //
        // Therefore, eliminate RectangleElimination


        private void autoRectangleElimination()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
#if !NEW_ORDER
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.RectangleEliminationClick();
            //mvm.bRepressDebug = false;
#endif            
#if DO_TIMING            
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("RectangleElimination_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }

        private void autoMedusa3D()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.Medusa3DClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING            
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("Medusa3D_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }

        private void autoAlignedPairExclusion()
        {
#if JUNK
            JWriteLine("\nBefore autoAlignedPairExclusion");
            string encodedCells = EncodeCellValuesAsText(0, _cells);
            JWriteLine(encodedCells);
#endif
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.AlignedPairExclusionClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("AlignmentPairExclusion_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif
#if JUNK
            JWriteLine("\nAfter autoAlignedPairExclusion");
            string encodedCells1 = EncodeCellValuesAsText(0, _cells);
            JWriteLine(encodedCells1);
            JWriteLine("");          
#endif
        }

        private void autoAlternatingInferenceChains()
        {
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.AlternatingInferenceChainsClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("AlternatingInferenceChains_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif            
        }

        private void autoChuteRemotePairs()
        {
            // string encoded = EncodeCellValuesAsText(0, _cells);
            // JWriteLine(string.Format("***** Start RCP\n{0}", encoded));
#if DO_TIMING
            var timerSolve = new System.Diagnostics.Stopwatch();
            timerSolve.Start();
#endif
            MainViewModel mvm = MainViewModel.MainViewModelInstance;
            //mvm.bRepressDebug = true;
            mvm.ChuteRemotePairsClick();
            //mvm.bRepressDebug = false;
#if DO_TIMING
            timerSolve.Stop();
            TimeSpan timeTakenSolve = timerSolve.Elapsed;
            JWriteLine(string.Format("ChuteRemotePairs_{0} {1} microseconds", stepCount, timeTakenSolve.TotalMicroseconds));
#endif
            // string encoded1 = EncodeCellValuesAsText(0, _cells);    
            // JWriteLine(string.Format("***** End RCP\n{0}", encoded1));           
        }

        private Cell[] CreateBackupCellSet(Cell[] cells)
        {
            Cell[] newCellSet = new Cell[81];
            for (int ii = 0; ii < 81; ii++)
            {
                newCellSet[ii] = new Cell(cells[ii]);
            }
            return newCellSet;
        }

        private bool CompareCellSets(Cell[] cellSet1, Cell[] cellSet2)
        {
            bool bChanged = false;
            for (int ii = 0; (ii < 81) && (!bChanged); ii++)
            {
                // did number of values changecase 6:
                bChanged = cellSet1[ii].ValueCount != cellSet2[ii].ValueCount;
                // compare Maybe Arrays                
                for (int vv = 0; (vv < 9) && (!bChanged); vv++)
                {
                    bChanged = cellSet1[ii].Maybe[vv] != cellSet2[ii].Maybe[vv];
                }
            }
            return bChanged;
        }

        // cellSet1 is the old CellSet
        // cellSet2 is the new CellSet

        private string EnumerateDifferences(Cell[] cellSet1, Cell[] cellSet2)
        {
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < 81; ii++)
            {
                // did we Mark the cell
                if (cellSet2[ii].ValueCount == 1)
                {
                    // the cell is currently marked
                    if (cellSet1[ii].ValueCount != 1)
                    {
                        // we marked this cell
                        sb.AppendLine(string.Format("Cell {0} Marked", cellSet1[ii].RowAndCol));
                    }
                }
                else
                {
                    // cell is not marked, did we clear some values in the cell
                    StringBuilder sbListChangedValues = new StringBuilder();
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (cellSet1[ii].Maybe[vv] && !cellSet2[ii].Maybe[vv])
                        {
                            // we cleared this value
                            sbListChangedValues.Append(string.Format(" {0}", vv + 1));
                        }
                    }
                    string stringChangedValues = sbListChangedValues.ToString();
                    if (stringChangedValues != "")
                    {
                        sb.AppendLine(string.Format("Cell {0} Cleared{1}", cellSet1[ii].RowAndCol, stringChangedValues));
                    }
                }
            }
            return sb.ToString();
        }

#if NEW_ORDER
        enum AutoSteps
        {
            XWing = 0,
            ChuteRemotePairs = 1,
            SimpleColoring = 2,
            YWing = 3,
            RectangleElimination = 4,
            Swordfish = 5,
            XYZWing = 6,
            XYChain = 7,
            Medusa3D = 8,
            WXYZWing = 9,
            AlignedPairExclusion = 10,
            AlternatingInferenceChains = 11
        }
#endif
#if !NEW_ORDER
    enum AutoSteps
        {
            SimpleColoring = 0,
            XWing = 1,
            YWing = 2,
            XYZWing = 3,
            WXYZWing = 4,
            XYChain = 5,
            Swordfish = 6,
            RectangleElimination = 7,
            Medusa3D = 8,
            ChuteRemotePairs = 9,
            AlignedPairExclusion = 10,
            AlternatingInferenceChains = 11
        }
#endif        


        const int maxAutoStep = (int)AutoSteps.AlternatingInferenceChains;

        private string PerformStep(int step)
        {
            switch ((AutoSteps)step)
            {
                case AutoSteps.SimpleColoring:
                    autoSimpleColoring();
                    return "Simple Coloring";
                case AutoSteps.XWing:
                    autoXWing();
                    return "XWing";
                case AutoSteps.YWing:
                    autoYWing();
                    return "YWing";
                case AutoSteps.XYZWing:
                    autoXYZWing();
                    return "XYZWing";
                case AutoSteps.WXYZWing:
                    autoWXYZWing();
                    return "WXYZWing";
                case AutoSteps.XYChain:
                    autoXYChain();
                    return "XYChain";
                case AutoSteps.Swordfish:
                    autoSwordfish();
                    return "Swordfish";
                case AutoSteps.RectangleElimination:
                    autoRectangleElimination();
                    return "RectangleElimination";
                case AutoSteps.Medusa3D:
                    autoMedusa3D();
                    return "Medusa3D";
                case AutoSteps.AlignedPairExclusion:
                    autoAlignedPairExclusion();
                    return "AlignedPairExclusion";
                case AutoSteps.AlternatingInferenceChains:
                    autoAlternatingInferenceChains();
                    return "AlternatingInferenceChains";
                case AutoSteps.ChuteRemotePairs:
                    autoChuteRemotePairs();
                    return "ChuteRemotePairs";
            }
            return "";
        }

        private void DoAllCellsHaveAValue(string stepName)
        {
            for (int rr = 0; rr < 9; rr++)
            {
                for (int cc = 0; cc < 9; cc++)
                {
                    int value = ObtainValueOfCell(_cells[9 * rr + cc]);
                    if (value == -1)
                    {
                        Debug.WriteLine(string.Format("Step {0} Cell {1} does not have a value", stepName, _cells[9 * rr + cc].RowAndCol));
                    }
                }
            }
        }

        public void AutoSolve()
        {
#if !FAULT_INFO
            AutoSolveSmall();
#endif
#if FAULT_INFO            
            Cell[] backupCellSet = CreateBackupCellSet(_cells);
            Process currentProcess = Process.GetCurrentProcess();

            string processName = currentProcess.ProcessName;
            int processId = currentProcess.Id;
            J2WriteLine(string.Format("Process Id {0} Name {1}", processId, processName));

            FaultInfo fi = ReadProcessFaults();

            var timer = new System.Diagnostics.Stopwatch();
            for (int ii = 0; ii < 10; ii++)
            {
                timer.Restart();
                for (int jj = 0; jj < 81; jj++)
                {
                    _cells[jj] = new Cell(backupCellSet[jj]);
                }
                AutoSolveSmall();

                timer.Stop();
                TimeSpan timerElapsed = timer.Elapsed;
                //Console.Write(string.Format("AutoSolve {0} Elapsed {1} microseconds ", ii, timerElapsed.TotalMicroseconds));
                FaultInfo newFi = ReadProcessFaults();
                // int deltaMajor = Convert.ToInt32(newFi.Major) - Convert.ToInt32(fi.Major);
                // int deltaMinor = Convert.ToInt32(newFi.Minor) - Convert.ToInt32(fi.Minor);
                // Console.WriteLine(string.Format("Minor {0} Major {1} deltaMinor {2} deltaMajor {3}",
                //     newFi.Minor, newFi.Major, deltaMinor, deltaMajor));

                int deltaMajor = Convert.ToInt32(newFi.Major) - Convert.ToInt32(fi.Major);
                int deltaMinor = Convert.ToInt32(newFi.Minor) - Convert.ToInt32(fi.Minor);
                J2Write(string.Format(
                    "*AutoSolve {0} Pre Minor {1} Major {2} Post Minor {3} Major {4} deltaMinor {5} deltaMajor {6}",
                    string.Format("{0}",ii).PadLeft(2),
                    string.Format("{0}",fi.Minor).PadLeft(5),
                    string.Format("{0}",fi.Major).PadLeft(5),
                    string.Format("{0}",newFi.Minor).PadLeft(5),
                    string.Format("{0}",newFi.Major).PadLeft(5),
                    string.Format("{0}",deltaMinor).PadLeft(5),
                    string.Format("{0}",deltaMajor)).PadLeft(5));
                J2WriteLine(string.Format(" Elapsed {0} microseconds ", timerElapsed.TotalMicroseconds));
                fi = newFi;
            }
#endif            
        }

        public void AutoSolveSmall()
        {
#if DO_TIMING_NOT_STEP
            var timerNotStep = new System.Diagnostics.Stopwatch();
            var timerInStep = new System.Diagnostics.Stopwatch();
            var timerStep = new System.Diagnostics.Stopwatch();
            timerNotStep.Start();
#endif

            TrackCall("AutoSolve");
            JWriteLine("Actions.AutoSolve");


            //NewJournal();
            DisplayKeysOfInterest();
            InitializeCallTracker();

            Cell[] backupCellSet = CreateBackupCellSet(_cells);

            bool bDone = false;
            StringBuilder journal = new StringBuilder();

#if SOLVE_ONLY
            autoSolveSolve();
#else
            stepCount = 0;
            while (!bDone)
            {
#if DO_TIMING_NOT_STEP
                timerNotStep.Stop();
                timerInStep.Start();
                timerStep.Restart();
#endif
#if DISPLAY_GAMEBOARDS
                string encoded2 = EncodeCellValuesAsText(0, _cells);
                JWriteLine(string.Format("***** Start Step {0}\n{1}",
                    "Solve",
                    encoded2));
#endif                    
                autoSolveSolve();
#if DISPLAY_GAMEBOARDS                
                string encoded3 = EncodeCellValuesAsText(0, _cells);
                JWriteLine(string.Format("***** Stop Step {0}\n{1}",
                    "Solve",
                    encoded3));
#endif                    
#if DO_TIMING_NOT_STEP
                timerStep.Stop();
                timerInStep.Stop();
                timerNotStep.Start();
                TimeSpan timeTakenStep = timerStep.Elapsed;
                JWriteLine(string.Format("Step Solve {0} microseconds", timeTakenStep.TotalMicroseconds));

#endif
                DoAllCellsHaveAValue("Solve");

                bool bChanged = CompareCellSets(backupCellSet, _cells);
                if (bChanged)
                {
                    string differences = EnumerateDifferences(backupCellSet, _cells);
                    Actions.JWriteLine("********");
                    Actions.JWriteLine(differences);
                    Actions.JWriteLine("********");
                    // something changed
                    // remember current cells as backupCellSet
                    backupCellSet = CreateBackupCellSet(_cells);
                    journal.AppendLine("Solve");
                    journal.Append(differences);
                }

                string stepName = "";
                for (int step = 0; step <= maxAutoStep; step++)
                //int step = (int) AutoSteps.AlternatingInferenceChains;
                //int step = (int)AutoSteps.AlignedPairExclusion;       
                //int step = (int)AutoSteps.ChuteRemotePairs;              
                {
                    stepCount++;

#if DO_TIMING_NOT_STEP
                    timerNotStep.Stop();
                    timerInStep.Start();
                    timerStep.Restart();
#endif
#if DISPLAY_GAMEBOARDS
                    string encoded = EncodeCellValuesAsText(0, _cells);
                    JWriteLine(string.Format("***** Start Step {0}\n{1}",
                        Enum.GetName(typeof(AutoSteps), (AutoSteps) step),
                        encoded));
#endif
                
                    stepName = string.Format("{0}_{1}", PerformStep(step), stepCount);
         
#if DISPLAY_GAMEBOARDS
                    string encoded1 = EncodeCellValuesAsText(0, _cells);
                    JWriteLine(string.Format("***** Stop Step {0}\n{1}",
                        Enum.GetName(typeof(AutoSteps), (AutoSteps) step),
                        encoded1));
#endif

#if DO_TIMING_NOT_STEP
                    timerStep.Stop();
                    timerInStep.Stop();
                    timerNotStep.Start();
                    TimeSpan timeTakenStep1 = timerStep.Elapsed;
                    JWriteLine(string.Format("Step {0} {1} microseconds", stepName, timeTakenStep1.TotalMicroseconds));                    
#endif
                    DoAllCellsHaveAValue(stepName);
                    bChanged = CompareCellSets(backupCellSet, _cells);
                    if (bChanged)
                    {
                        string differences = EnumerateDifferences(backupCellSet, _cells);
                        Actions.JWriteLine("********");
                        Actions.JWriteLine(differences);
                        Actions.JWriteLine("********");
                        // something changed
                        // remember current cells as backupCellSet
                        backupCellSet = CreateBackupCellSet(_cells);
                        // exit step loop, perform solve and then 
                        // repeat step loop
                        journal.AppendLine(stepName);
                        journal.Append(differences);
                        break;
                    }
                }

                // exit when nothing changes
                bDone = !bChanged;
            }
#endif

            Actions.JWriteLine("\n\nJournal\n");
            Actions.JWriteLine(journal.ToString());

#if DO_TIMING_NOT_STEP
            timerNotStep.Stop();
            TimeSpan timeTakenNotStep = timerNotStep.Elapsed;
            JWriteLine(string.Format("NotInStep {0} microseconds", timeTakenNotStep.TotalMicroseconds));
            TimeSpan timeTakenInStep = timerInStep.Elapsed;
            JWriteLine(string.Format("InStep {0} microseconds", timeTakenInStep.TotalMicroseconds));
#endif

        }
    }
}
