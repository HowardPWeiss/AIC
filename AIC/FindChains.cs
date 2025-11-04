//#define INVESTIGATE_SLOWNESS
//#define TRACK_CALL
#define PREFILL
#define SET_LIST_AND_LIST
//#define REPORT_LIST_AND_LIST
//#define REPORT_EVENTS
//#define REPORT_THREADS
//#define NOT_USE_RESERVOIR
//#define REPORT_EVENTS_2
//#define INVESTIGATE_SLOWNESS_THREADS
//#define CONSOLE_DURING_PARALLEL
//#define THREAD_CPU_MONITOR
//#define COMPUTE_ONLY

//#define FAULT_INFO


//#define RUSAGE
//#define THREAD_CPU_MONITOR
//#define VERBOSE

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Security.Principal;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.Intrinsics.X86;


namespace Hello.Presentation
{
//#if DIRTY    
    public partial class Actions
    {
        const int Nthreads = 4;
        private static bool bTellDictionary = false;
        private static bool bDisplayListsPerIteration = false;
        public static bool bCreateStrongChainsOnly = true;
        public static bool bCreateBilocationOnly = true;

        private static bool bCreateBilevelStartOnly = false;
        private static bool bDebugVersion4 = false;

        private class BatchOfStrongWeakLists
        {
            private List<StrongWeakList> _listOfStrongWeakLists;
            private int _batchId;
            public BatchOfStrongWeakLists(int batchId)
            {
                _listOfStrongWeakLists = new List<StrongWeakList>();
                _batchId = batchId;
            }
            public int BatchId { get { return _batchId; } }
            public List<StrongWeakList> ListOfStrongWeakLists { get { return _listOfStrongWeakLists; }}
        }

        private class BeginAtEndAtThread
        {
            TimeSpan _beginAt;
            TimeSpan _endAt;
            int _threadId;
            int _batchId;
            public BeginAtEndAtThread(TimeSpan beginAt, TimeSpan endAt, int threadId, int batchId)
            {
                _beginAt = beginAt;
                _endAt = endAt;
                _threadId = threadId;
                _batchId = batchId;
            }
            public TimeSpan BeginAt { get { return _beginAt; } }
            public TimeSpan EndAt { get { return _endAt; } }
            public int ThreadId { get { return _threadId; } }
            public int BatchId { get { return _batchId; }}
        }

        Dictionary<int, List<int>> cellLinkXDictionary = new Dictionary<int, List<int>>();
        private List<Contradiction> FindChains(
            List<int> cellXLinksBilevel,
            List<int> cellXLinksBilocation,
            List<int> cellXLinksWeak,
            List<int> cellXLinksMultilevel,
            List<CellLinkX> cellLinkXs)
        {
            TrackCall("FindChains");

#if !QUEUE_ELEMENTS
            PopulateElementDictionary(cellLinkXs);
#endif                        

            SetupCellLinkXDictionary(cellLinkXs);
            if (bDebugVersion4)
            {
                ListCellLinkXDictionary(cellLinkXDictionary, cellLinkXs);
            }

            CountEntriesInCellLinkXDictionary(cellLinkXDictionary);

            NewBilevelChains();

            Console.WriteLine("Before FindChainsNew");

            // ThreadCpuMonitor.GetThreadCpuTimes();
            // ThreadCpuMonitor.GetThreadCpuTimes2();

            //ThreadCpuMonitor.ThreadTimesForProc();


            List<Contradiction> contradictions = FindChainsNew(
                cellXLinksBilevel,
                cellXLinksBilocation,
                cellXLinksWeak,
                cellXLinksMultilevel,
                cellLinkXs);

            Console.WriteLine("After FindChainsNew");

            // ThreadCpuMonitor.GetThreadCpuTimes();
            // ThreadCpuMonitor.GetThreadCpuTimes2();
            
            return contradictions;
        }


        private void ExpandStrongConnection(
            int firstCellIndex,
            int secondCellIndex,
            int firstCellValue,
            int secondCellValue)
        {
            TrackCall("ExpandStrongConnection");
            JWriteLine(string.Format("  ExpandStrongConnection not{0}-[{1}-{2}]-{3}",
                firstCellValue,
                _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                secondCellValue));
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format(" Possible Values for {0} {1}", firstCellIndex, _cells[firstCellIndex].RowAndCol));
            for (int vv = 0; vv < 9; vv++)
            {
                if (_cells[firstCellIndex].Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));
            sb = new StringBuilder();
            sb.Append(string.Format(" Possible Values for {0} {1}", secondCellIndex, _cells[secondCellIndex].RowAndCol));
            for (int vv = 0; vv < 9; vv++)
            {
                if (_cells[secondCellIndex].Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));

            int manifestationCount = 0;

            JWriteLine(string.Format("  Manifestations of not{0}", firstCellValue));
            sb = new StringBuilder();
            sb.Append(string.Format("   Possible Values for {0} {1}", firstCellIndex, _cells[firstCellIndex]));
            for (int vv = 0; vv < 9; vv++)
            {
                if (vv != firstCellValue)
                {
                    if (_cells[firstCellIndex].Maybe[vv])
                    {
                        sb.Append(string.Format(" {0}", vv));
                    }
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));
            for (int vv = 0; vv < 9; vv++)
            {
                if (vv != firstCellValue)
                {
                    if (_cells[firstCellIndex].Maybe[vv])
                    {
                        JWriteLine(string.Format(" Manifestation[{0}] not{1}-[{2}-{3}]-{4} is {5}-[{2}-{3}]-{4}",
                            manifestationCount++,
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue,
                            vv));
                    }
                }
            }
        }

        private void AddEntryToCellLinkXDictionary(
            int firstCellIndex,
            int firstCellValue,
            int cellLinkXIndex,
            StrongWeakType strongWeak)
        {
            TrackCall("AddEntryToCellLinkXDictionary");
            int dictionaryKey = 2 * (9 * firstCellIndex + firstCellValue) + (int)strongWeak;
            if (!cellLinkXDictionary.ContainsKey(dictionaryKey))
            {
                cellLinkXDictionary.Add(dictionaryKey, new List<int>());
            }
            bool bUnique = true;
            for (int ii = 0; (ii < cellLinkXDictionary[dictionaryKey].Count) && bUnique; ii++)
            {
                bUnique = (cellLinkXDictionary[dictionaryKey][ii] != cellLinkXIndex);
            }
            if (bUnique)
            {
                cellLinkXDictionary[dictionaryKey].Add(cellLinkXIndex);
            }
        }

        private void ExpandWeakConnection(int firstCellIndex, int secondCellIndex, int firstCellValue, int secondCellValue)
        {
            TrackCall("ExpandWeakConnection");
            JWriteLine(string.Format("  ExpandWeakConnection {0}-[{1}-{2}]-not{3}",
                        firstCellValue,
                        _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                        _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                        secondCellValue));
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format(" Possible Values for {0} {1}", firstCellIndex, _cells[firstCellIndex].RowAndCol));
            for (int vv = 0; vv < 9; vv++)
            {
                if (_cells[firstCellIndex].Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));
            sb = new StringBuilder();
            sb.Append(string.Format(" Possible Values for {0} {1}", secondCellIndex, _cells[secondCellIndex].RowAndCol));
            for (int vv = 0; vv < 9; vv++)
            {
                if (_cells[secondCellIndex].Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));

            int manifestationCount = 0;

            JWriteLine(string.Format("  Manifestations of not{0}", firstCellValue));
            sb = new StringBuilder();
            sb.Append(string.Format("   Possible Values for {0} {1}", firstCellIndex, _cells[firstCellIndex]));
            for (int vv = 0; vv < 9; vv++)
            {
                if (vv != firstCellValue)
                {
                    if (_cells[firstCellIndex].Maybe[vv])
                    {
                        sb.Append(string.Format(" {0}", vv));
                    }
                }
            }
            JWriteLine(string.Format("  {0}", sb.ToString()));

            for (int vv = 0; vv < 9; vv++)
            {
                if (vv != secondCellValue)
                {
                    if (_cells[secondCellIndex].Maybe[vv])
                    {
                        JWriteLine(string.Format(" Manifestation[{0}] {1}-[{2}-{3}]-not{4} is {1}-[{2}-{3}]-{5}",
                            manifestationCount++,
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue,
                            vv));
                    }
                }
            }
        }

        // create a dictionary from the cellLinkXs array
        // each element of the dictionary is of the form cellIndex* 2 + StrongWeak, List<int> where each
        //  int is the index of a CellLinkX object in the cellLinkXs array which 
        //  starts with the cell CellLinkX of the correct strong/weak
        // pass this dictionary to the AddToCellLinkXCHainVersion2 method 
        // that method will initialize lists of candidate extension cells from
        // the corresponding dictionary entries
        //
        // the purpose is speed up the candidate selection by front loading searching
        // the cellLinkXs array for CellLinkX entries of the required strength (strong/weak)

        private void SetupCellLinkXDictionary(List<CellLinkX> cellLinkXs)
        {
            TrackCall("SetupCellLinkXDictionary");
            cellLinkXDictionary = new Dictionary<int, List<int>>();

            for (int ii = 0; ii < cellLinkXs.Count; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[ii];
                int firstCellIndex = FirstCellFromCellLinkX(cellLinkX).Location;
                int secondCellIndex = CellFromCellLinkX(cellLinkX).Location;
                int firstCellValue = FirstValueFromCellLinkX(cellLinkX);
                int secondCellValue = ValueFromCellLinkX(cellLinkX);

                if (bTellDictionary)
                {
                    JWriteLine(string.Format("cellLinkX[{0}] {1} From {2} {3} Value {4} to {5} {6} Value {7}",
                        string.Format("{0}", ii).PadLeft(3),
                        Enum.GetName(typeof(CellLinkClass), cellLinkX.CellLinkClass).PadLeft(10),
                        firstCellIndex, _cells[firstCellIndex].RowAndCol,
                        firstCellValue,
                        secondCellIndex, _cells[secondCellIndex].RowAndCol,
                        secondCellValue));
                }

                if (cellLinkX.CellLinkClass == CellLinkClass.Bilocation)
                {
                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format(" Bilocation Cell can be strong or weak"));
                        JWriteLine(string.Format("  Strong not{0}-[{1}-{2}]-{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandStrongConnection(
                            firstCellIndex,
                            secondCellIndex,
                            firstCellValue,
                            secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Strong);

                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format("    Weak {0}-[{1}-{2}]-not{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandWeakConnection(firstCellIndex, secondCellIndex, firstCellValue, secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Weak);
                }
                else if (cellLinkX.CellLinkClass == CellLinkClass.Bilevel)
                {
                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format(" Bilevel Cell can be strong or weak"));
                        JWriteLine(string.Format("  Strong not{0}-[{1}-{2}]-{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandStrongConnection(
                            firstCellIndex,
                            secondCellIndex,
                            firstCellValue,
                            secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Strong);

                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format("    Weak {0}-[{1}-{2}]-not{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandWeakConnection(firstCellIndex, secondCellIndex, firstCellValue, secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Weak);
                }
                else if (cellLinkX.CellLinkClass == CellLinkClass.Multilevel)
                {
                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format(" Multilevel Cell can be strong or weak"));
                        JWriteLine(string.Format("  Strong not{0}-[{1}-{2}]-{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandStrongConnection(
                            firstCellIndex,
                            secondCellIndex,
                            firstCellValue,
                            secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Strong);

                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format("    Weak {0}-[{1}-{2}]-not{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                        ExpandWeakConnection(firstCellIndex, secondCellIndex, firstCellValue, secondCellValue);
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Weak);
                }
                else // if (cellLinkX.CellLinkClass == CellLinkClass.Weak)
                {
                    if (bTellDictionary)
                    {
                        JWriteLine(string.Format("       Weak Cell can only be weak"));
                        JWriteLine(string.Format("    Weak {0}-[{1}-{2}]-not{3}",
                            firstCellValue,
                            _cells[firstCellIndex].RowAndCol.Substring(1, 2),
                            _cells[secondCellIndex].RowAndCol.Substring(1, 2),
                            secondCellValue));
                    }
                    AddEntryToCellLinkXDictionary(
                        firstCellIndex,
                        firstCellValue,
                        ii,
                        StrongWeakType.Weak);
                }
            }
        }

        // list the contents of the CellLinkX dictioary
        // we want to do this in an order other than the natural order of the dictionary
        // to do so we need a class to sort
        private void ListCellLinkXDictionary(
            Dictionary<int, List<int>> cellLinkXDictionary, List<CellLinkX> cellLinkXs)
        {
            TrackCall("ListCellLinkXDictionary");
            for (int cellIndex = 0; cellIndex < 81; cellIndex++)
            {
                for (int cellValue = 0; cellValue < 9; cellValue++)
                {
                    for (int kk = 0; kk < 2; kk++)
                    {
                        StrongWeakType strongWeakType = (kk == 0) ? StrongWeakType.Strong : StrongWeakType.Weak;
                        int dictionaryIndex = 2 * (9 * cellIndex + cellValue) + kk;
                        if (cellLinkXDictionary.ContainsKey(dictionaryIndex))
                        {
                            List<int> cellLinkXindices = cellLinkXDictionary[dictionaryIndex];
                            StringBuilder sb = new StringBuilder();
                            sb.Append(string.Format("Key {0} Cell {1} {2} Value {3} StrongWeak {4}",
                                string.Format("{0}", dictionaryIndex).PadLeft(4),
                                cellIndex,
                                _cells[cellIndex].RowAndCol,
                                cellValue,
                                Enum.GetName(typeof(StrongWeakType), strongWeakType)));


                            for (int jj = 0; jj < cellLinkXindices.Count; jj++)
                            {
                                CellLinkX cellLinkXInList = cellLinkXs[cellLinkXindices[jj]];


                                StrongWeakElement strongWeakElementInList =
#if !QUEUE_ELEMENTS
                                    GetStrongWeakElementFromDictionary(cellLinkXindices[jj], strongWeakType);
#endif
#if QUEUE_ELEMEMNTS
                                    new StrongWeakElement(
                                    //GetStrongWeakElement(
                                        cellLinkXindices[jj], strongWeakType);
#endif

                                sb.Append(string.Format(" {0} {1}",
                                    strongWeakElementInList.Value,
                                    EncodeStrongWeakElement(strongWeakElementInList, cellLinkXs)));
                            }
                            JWriteLine(sb.ToString());
                        }
                    }
                }
            }
        }

        private void CountEntriesInCellLinkXDictionary(
            Dictionary<int, List<int>> cellLinkXDictionary)
        {
            TrackCall("CountEntriesInCellLinkXDictionary");
            int strongEntryCount = 0;
            int weakEntryCount = 0;
            for (int cellIndex = 0; cellIndex < 81; cellIndex++)
            {
                for (int cellValue = 0; cellValue < 9; cellValue++)
                {
                    for (int kk = 0; kk < 2; kk++)
                    {
                        StrongWeakType strongWeakType = (kk == 0) ? StrongWeakType.Strong : StrongWeakType.Weak;
                        int dictionaryIndex = 2 * (9 * cellIndex + cellValue) + kk;
                        if (cellLinkXDictionary.ContainsKey(dictionaryIndex))
                        {
                            if (strongWeakType == StrongWeakType.Strong)
                            {
                                strongEntryCount += cellLinkXDictionary[dictionaryIndex].Count;
                            }
                            else // strongWeakType == StrongWeakType.Weak
                            {
                                weakEntryCount += cellLinkXDictionary[dictionaryIndex].Count;
                            }
                        }
                    }
                }
            }
            JWriteLine(string.Format("{0} Strong, {1} Weak Entries in Dictionary",
                strongEntryCount, weakEntryCount));
        }

        // Find a CellLinkX in the CellLinkX dictionary
        // return the index of the CellLinkX in the CellLinkX list

        public class DummyClass
        {
            string _string;
            public DummyClass()
            {
                _string = ""; 

            }
            public string theString { get { return _string; } set { _string = value; } }
        }
        private int FindCellLinkX(int cellIndex1, int value1, int cellIndex2, StrongWeakType strongWeak, List<CellLinkX> cellLinkXs)
        {
            TrackCall("FindCellLinkX");

            if (bFCN2)
            {
                JWriteLine(string.Format("FindCellLinkX(cellIndex1 {0} {1}, value1 {2}, cellIndex2 {3} {4}, strongWeak {5}",
                    cellIndex1,
                    _cells[cellIndex1].RowAndCol,
                    value1,
                    cellIndex2,
                    _cells[cellIndex2].RowAndCol,
                    Enum.GetName(typeof(StrongWeakType), strongWeak)));
            }

            // create the dictionary index = 2 * (9 * cellIndex + cellValue) + (int) strongWeak
            int dictionaryIndex = 2 * (9 * cellIndex1 + value1) + (int)strongWeak;
            if (cellLinkXDictionary.ContainsKey(dictionaryIndex))
            {
                List<int> cellLinkXIndices = cellLinkXDictionary[dictionaryIndex];

                if (bFCN2)
                {
                    for (int ii = 0; ii < cellLinkXIndices.Count; ii++)
                    {
                        JWriteLine(string.Format(" [{0}] CellLinkX[{1}] {2}",
                            ii,
                            cellLinkXIndices[ii],
                            EncodeCellLinkXByDirection(cellLinkXs[cellLinkXIndices[ii]])
                            ));
                    }
                }

                for (int ii = 0; ii < cellLinkXIndices.Count; ii++)
                {
                    CellLinkX cellLinkX = cellLinkXs[cellLinkXDictionary[dictionaryIndex][ii]];
                    int secondCellIndex = CellFromCellLinkX(cellLinkX).Location;
                    if (secondCellIndex == cellIndex2)
                    {
                        return cellLinkXDictionary[dictionaryIndex][ii];
                    }
                }
            }
            return -1;
        }

        private class FindStatistics
        {
            private int _iteration;
            private int _startChains;
            private int _startBilevelChains;
            private int _droppedChains;
            private int _undroppedChains;
            private int _endChains;
            private int _withContradiction;
            private TimeSpan _duration;
            private TimeSpan _parallel;
            private TimeSpan _durationUser;
            private TimeSpan _parallelUser;
            private TimeSpan _durationTotal;
            private TimeSpan _parallelTotal;
            public FindStatistics(int iteration)
            {
                _iteration = iteration;
                _startChains = -1;
                _startBilevelChains = -1;
                _droppedChains = -1;
                _undroppedChains = -1;
                _withContradiction = -1;
                _endChains = -1;
                _duration = TimeSpan.Zero;
                _parallel = TimeSpan.Zero;
                _durationUser = TimeSpan.Zero;
                _parallelUser = TimeSpan.Zero;
                _durationTotal = TimeSpan.Zero;
                _parallelTotal = TimeSpan.Zero;
            }

            public int Iteration { get { return _iteration; } set { _iteration = value; } }
            public int StartChains { get { return _startChains; } set { _startChains = value; } }
            public int StartBilevelChains { get { return _startBilevelChains; } set { _startBilevelChains = value; } }
            public int DroppedChains { get { return _droppedChains; } set { _droppedChains = value; } }
            public int UndroppedChains { get { return _undroppedChains; } set { _undroppedChains = value; } }
            public int WithContradiction { get { return _withContradiction; } set { _withContradiction = value; } }
            public int EndChains { get { return _endChains; } set { _endChains = value; } }
            public TimeSpan Duration { get { return _duration; } set { _duration = value; } }
            public TimeSpan Parallel { get { return _parallel; } set { _parallel = value; } }
            public TimeSpan DurationUser { get { return _durationUser; } set { _durationUser = value; } }
            public TimeSpan ParallelUser { get { return _parallelUser; } set { _parallelUser = value; } }
            public TimeSpan DurationTotal { get { return _durationTotal; } set { _durationTotal = value; } }
            public TimeSpan ParallelTotal { get { return _parallelTotal; } set { _parallelTotal = value; } }
        }

        private class ChainTimers
        {
            private TimeSpan _currentCreateChains;
            private TimeSpan _previousTimerCreateChains;
            private TimeSpan _currentCreateChainsUser;
            private TimeSpan _previousTimerCreateChainsUser;
            private TimeSpan _currentCreateChainsTotal;
            private TimeSpan _previousTimerCreateChainsTotal;
            public ChainTimers()
            {
            }

            public string EncodeChainTime(string message, Stopwatch timerCreateChains, TimeSpan totalIterationTime)
            {
                CurrentCreateChains = timerCreateChains.Elapsed;
                TimeSpan deltaCreateChainsTime = CurrentCreateChains - PreviousTimerCreateChains;
                PreviousTimerCreateChains = CurrentCreateChains;

                return string.Format("{0} TotalInterationTime {1} CreateChains {2} DeltaCreateChains {3}",
                    message,
                    totalIterationTime.TotalMicroseconds,
                    CurrentCreateChains.TotalMicroseconds,
                    deltaCreateChainsTime.TotalMicroseconds);
            }
            public string EncodeChainTimeUser(string message, TimeSpan timerCreateChainsUser, TimeSpan totalIterationTimeUser)
            {
                CurrentCreateChainsUser = timerCreateChainsUser;
                TimeSpan deltaCreateChainsTimeUser = CurrentCreateChainsUser - PreviousTimerCreateChainsUser;
                PreviousTimerCreateChainsUser = CurrentCreateChainsUser;

                return string.Format("{0} TotalInterationTimeUser {1} CreateChainsUser {2} DeltaCreateChainsUser {3}",
                    message,
                    totalIterationTimeUser.TotalMicroseconds,
                    CurrentCreateChainsUser.TotalMicroseconds,
                    deltaCreateChainsTimeUser.TotalMicroseconds);
            }
             public string EncodeChainTimeTotal(string message, TimeSpan timerCreateChainsTotal, TimeSpan totalIterationTimeTotal)
            {
                CurrentCreateChainsTotal = timerCreateChainsTotal;
                TimeSpan deltaCreateChainsTimeTotal = CurrentCreateChainsTotal - PreviousTimerCreateChainsTotal;
                PreviousTimerCreateChainsTotal = CurrentCreateChainsTotal;

                return string.Format("{0} TotalInterationTimeTotal {1} CreateChainsTotal {2} DeltaCreateChainsTotal {3}",
                    message,
                    totalIterationTimeTotal.TotalMicroseconds,
                    CurrentCreateChainsTotal.TotalMicroseconds,
                    deltaCreateChainsTimeTotal.TotalMicroseconds);
            }
            public TimeSpan CurrentCreateChains { get { return _currentCreateChains; } set { _currentCreateChains = value; } }
            public TimeSpan PreviousTimerCreateChains { get { return _previousTimerCreateChains; } set { _previousTimerCreateChains = value; } }
            public TimeSpan CurrentCreateChainsUser { get { return _currentCreateChainsUser; } set { _currentCreateChainsUser = value; } }
            public TimeSpan PreviousTimerCreateChainsUser { get { return _previousTimerCreateChainsUser; } set { _previousTimerCreateChainsUser = value; } }          
            public TimeSpan CurrentCreateChainsTotal { get { return _currentCreateChainsTotal; } set { _currentCreateChainsTotal = value; } }
            public TimeSpan PreviousTimerCreateChainsTotal { get { return _previousTimerCreateChainsTotal; } set { _previousTimerCreateChainsTotal = value;  } }          

        }
        private List<Contradiction> FindChainsNew(
            List<int> cellXLinksBilevel,
            List<int> cellXLinksBilocation,
            List<int> cellXLinksWeak,
            List<int> cellXLinksMultilevel,
            List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("FindChainsNew");
#endif
            var timerInitialize = new System.Diagnostics.Stopwatch();

            timerInitialize.Start();
#if CHECK_DOUBLE_TO_STRING
            TimeSpan t1 = timerInitialize.Elapsed;
            TimeSpan t1a = timerInitialize.Elapsed;
            TimeSpan t1b = timerInitialize.Elapsed;
            TimeSpan t1c = timerInitialize.Elapsed;

            //JWriteLine(string.Format(">> FindChainsNew Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            TimeSpan t2 = timerInitialize.Elapsed;
            TimeSpan t2a = timerInitialize.Elapsed;
            TimeSpan t2b = timerInitialize.Elapsed;
            TimeSpan t2c = timerInitialize.Elapsed;
            JWriteLine(string.Format(">> FindChainsNew Start {0}", t1.TotalMicroseconds));
            JWriteLine(string.Format(">> FindChainsNew ForceKeyOfInterest Start {0}", t2.TotalMicroseconds));
#endif
#if !CHECK_DOUBLE_TO_STRING
            JWriteLine(string.Format(">> FindChainsNew ForceKeyOfInterest Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
#endif           
#if CHECK_DOUBLE_TO_STRING
            TimeSpan t3 = timerInitialize.Elapsed;
#endif
            ForceKeyOfInterestTrue();
#if CHECK_DOUBLE_TO_STRING
            TimeSpan t4 = timerInitialize.Elapsed;

            string s0 = "s0";
            TimeSpan t6 = timerInitialize.Elapsed;
            double foo = t6.TotalMicroseconds;
            TimeSpan t8 = timerInitialize.Elapsed;
            int x10 = (int)(foo * 10);
            TimeSpan t10 = timerInitialize.Elapsed;
            int r10 = x10 % 10;
            TimeSpan t12 = timerInitialize.Elapsed;
            int d10 = x10 / 10;
            TimeSpan t11 = timerInitialize.Elapsed;
            string s4 = string.Format("{0}.{1}", d10,r10);
            TimeSpan t13 = timerInitialize.Elapsed;            
            string test = foo.ToString();
            TimeSpan t9 = timerInitialize.Elapsed;
            string s1 = string.Format(">> FindChainsNew ForceKeyOfInterest End {0}", timerInitialize.Elapsed.TotalMicroseconds);
            TimeSpan t7 = timerInitialize.Elapsed;
            JWriteLine(s1);
            TimeSpan t5 = timerInitialize.Elapsed;
#endif
#if !CHECK_DOUBLE_TO_STRING
            JWriteLine(string.Format(">> FindChainsNew ForceKeyOfInterest End {0}", timerInitialize.Elapsed.TotalMicroseconds));
#endif
            JWriteLine(string.Format(">> FindChainsNew Declare StringBuilder Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            StringBuilder sb = new StringBuilder();
            JWriteLine(string.Format(">> FindChainsNew Declare StringBuilder End {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine(string.Format(">> FindChainsNew Create statistics List Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            List<FindStatistics> statistics = new List<FindStatistics>();
            JWriteLine(string.Format(">> FindChainsNew Create statistics List End {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine("FindChainsNew Start");
            JWriteLine(string.Format(">> FindChainsNew Create Timers Start {0}", timerInitialize.Elapsed.TotalMicroseconds));


            var timerCreateChains = new System.Diagnostics.Stopwatch();
            var timerCreateChainsUser = Process.GetCurrentProcess().UserProcessorTime; 
            var timerCreateChainsTotal = Process.GetCurrentProcess().TotalProcessorTime; 
            ChainTimers chainTimers = new ChainTimers();
            chainTimers.CurrentCreateChains = timerCreateChains.Elapsed; 
            chainTimers.PreviousTimerCreateChains =  chainTimers.CurrentCreateChains;
            chainTimers.CurrentCreateChainsUser = 
            chainTimers.PreviousTimerCreateChainsUser =  Process.GetCurrentProcess().UserProcessorTime;
            chainTimers.CurrentCreateChainsTotal = Process.GetCurrentProcess().TotalProcessorTime;
            chainTimers.PreviousTimerCreateChainsTotal =  Process.GetCurrentProcess().TotalProcessorTime;

            var timerIterate = new System.Diagnostics.Stopwatch();
            var timerPostInitialize = new System.Diagnostics.Stopwatch();
            var timerNotify = new System.Diagnostics.Stopwatch();

            timerCreateChains.Start();

            JWriteLine(string.Format(">> FindChainsNew Create Timers End {0}", timerInitialize.Elapsed.TotalMicroseconds));

#if CHECK_DOUBLE_TO_STRING
            JWriteLine(string.Format(">> Junk Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            List<StrongWeakList> junkList = 
                Junk(
                    cellXLinksBilevel,
                    cellXLinksBilocation,
                    cellXLinksWeak,
                    cellXLinksMultilevel,
                    cellLinkXs,
                    timerInitialize);
                    
            JWriteLine(string.Format(">> Junk End {0}", timerInitialize.Elapsed.TotalMicroseconds));
#endif
            JWriteLine(string.Format(">> CreateInitialStrongWeakChains Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine(chainTimers.EncodeChainTime(
                "CreateInitialStrongWeakChains Start",
                timerCreateChains,
                TimeSpan.Zero));
            JWriteLine(chainTimers.EncodeChainTimeUser(
                "CreateInitialStrongWeakChainsUser Start",
                timerCreateChainsUser,
                TimeSpan.Zero));
            JWriteLine(chainTimers.EncodeChainTimeTotal(
                "CreateInitialStrongWeakChainsTotal Start",
                timerCreateChainsTotal,
                TimeSpan.Zero));                           


            List<StrongWeakList> strongWeakList =
                CreateInitialStrongWeakChains(
                    cellXLinksBilevel,
                    cellXLinksBilocation,
                    cellXLinksWeak,
                    cellXLinksMultilevel,
                    cellLinkXs,
                    timerInitialize);
            JWriteLine(string.Format(">> CreateInitialStrongWeakChains End {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine(chainTimers.EncodeChainTime(
                "CreateInitialStrongWeakChains End",
                timerCreateChains,
                TimeSpan.Zero));

            JWriteLine(string.Format(">> EliminateSingleObjects Start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine(chainTimers.EncodeChainTime(
                "EliminateSingleObjects Start End",
                timerCreateChains,
                TimeSpan.Zero));
            



            //#if ELIMINATE_SINGLE_ELEMENTS
            // eliminate chains which start with cells that only appear
            // once in the list
            // we are looking for chains which start and end with different
            // strong links -> chains starting with a cell that only appears
            // once in the list of chains cannot have different start and end
            // strong links

            int[] appearances = new int[81];
            for (int ii = 0; ii < 81; ii++)
            {
                appearances[ii] = 0;
            }

            for (int ii = 0; ii < strongWeakList.Count; ii++)
            {
                int firstCellIndex =
                    FirstCellFromCellLinkX(cellLinkXs[strongWeakList[ii][0].Value]).Location;
                appearances[firstCellIndex]++;
            }

            int appearsOnceCount = 0;
            for (int ii = 0; ii < 81; ii++)
            {
                // if (appearances[ii] > 0)
                // {
                //     JWriteLine(string.Format("Cell {0} {1} starts {2} initial elements",
                //         ii, _cells[ii].RowAndCol, appearances[ii]));
                // }
                if (appearances[ii] == 1)
                {
                    appearsOnceCount++;
                }
            }

            JWriteLine(string.Format("{0} cells appear once", appearsOnceCount));
            if (appearsOnceCount > 1)
            {
                List<StrongWeakList> listWithDuplicates = strongWeakList;
                NewBilevelChains();

                for (int ii = 0; ii < listWithDuplicates.Count; ii++)
                {
                    int firstCellIndex =
                        FirstCellFromCellLinkX(cellLinkXs[strongWeakList[ii][0].Value]).Location;
                    // if (appearances[firstCellIndex] == 1)
                    // {
                    //     JWriteLine(string.Format("Eliminate List starting with {0} {1}",
                    //         firstCellIndex, _cells[firstCellIndex].RowAndCol));
                    // }
                    if (appearances[firstCellIndex] != 1)
                    {
                        AddToBilevelChains(listWithDuplicates[ii], cellLinkXs);
                    }
                }

                strongWeakList = bilevelChains;
                JWriteLine(string.Format("{0} elements remain", strongWeakList.Count));
            }
            //#endif   
            JWriteLine(string.Format(">> EliminateSingleObjects End {0}", timerInitialize.Elapsed.TotalMicroseconds));
            JWriteLine(chainTimers.EncodeChainTime(
                "EliminateSingleObjects End",
                timerCreateChains,
                TimeSpan.Zero));



            timerInitialize.Stop();
            TimeSpan timerElapsedInitialize = timerInitialize.Elapsed;

            statistics.Add(new FindStatistics(-1));
            FindStatistics fs = statistics[statistics.Count - 1];
            fs.Iteration = -1;
            fs.Duration = timerElapsedInitialize;
            fs.EndChains = strongWeakList.Count;
            fs.WithContradiction = 0;
            fs.StartChains = 0;
            fs.UndroppedChains = 0;
            fs.DroppedChains = 0;
            fs.StartBilevelChains = 0;
            fs.Parallel = TimeSpan.Zero;

            // sb.AppendLine(string.Format("InitializeChains {0} microseconds", timerElapsedInitialize.TotalMicroseconds));

            // sb.AppendLine(string.Format("CreateInitialStrongWeakChains {0} chains",
            //     strongWeakList.Count));

            // Display all chains
            if (bDisplayListsPerIteration)
            {
                DisplaySelectedStrongWeakLists(strongWeakList, cellLinkXs, true);
            }
#if FAULT_INFO
            FaultInfo preIterate = ReadProcessFaults();
#endif     

#if PREFILL
            JWriteLine(chainTimers.EncodeChainTime(
                "Prefill Start",
                timerCreateChains,
                TimeSpan.Zero));
            Stopwatch prefillStopwatch = new Stopwatch();
            prefillStopwatch.Start();

            List<DummyClass> dummy = new List<DummyClass>();
            for (int ii = 0; ii < /*2 **/ Nthreads; ii++)
            {
                dummy.Add(new DummyClass()); 
            }
            // Execute Parallel.ForEach on the collection
            Console.WriteLine(string.Format("Prefill Parallel.ForEach being at {0}", prefillStopwatch.Elapsed.TotalMilliseconds));

            ParallelOptions options = new ParallelOptions
            {
                MaxDegreeOfParallelism = Nthreads
            };
            Actions.SetTrackCallEnabled(false);
            Parallel.ForEach(dummy, options, dummyInstance =>
            {
                TimeSpan beginAt = prefillStopwatch.Elapsed;

                Thread.Sleep(0);
                TimeSpan endAt = prefillStopwatch.Elapsed;
                double duration = endAt.TotalMilliseconds - beginAt.TotalMilliseconds;
                string durationString = string.Format("{0:###.000}", duration).PadLeft(7);
                dummyInstance.theString = string.Format(
                    "Prefill thread {0} duration {1} start {2:###.0000} end {3:###.0000}",
                    string.Format("{0}", Thread.CurrentThread.ManagedThreadId).PadLeft(2),
                    durationString,
                    beginAt.TotalMilliseconds,
                    endAt.TotalMilliseconds
                    );
            });
            for (int ii = 0; ii < Nthreads; ii++)
            {
                JWriteLine(dummy[ii].theString);
            }
            JWriteLine(chainTimers.EncodeChainTime(
                "Prefill End",
                timerCreateChains,
                TimeSpan.Zero));
            Actions.SetTrackCallEnabled(true);
            prefillStopwatch.Stop();

            Console.WriteLine(string.Format("Prefill Parallel.ForEach elapsed {0}", prefillStopwatch.Elapsed.TotalMilliseconds));
#endif
#if !NOT_USE_RESERVOIR
            Console.WriteLine("Use Reservoir");
#endif
#if NOT_USE_RESERVOIR
            Console.WriteLine("Not Use Reservoir");
#endif
            Reservoir reservoir = new Reservoir(cellLinkXs);

            StringBuilder sbChainTimers = new StringBuilder();

            for (int ii = 0; ii < /*1*/ 20; ii++)
            {
                JWriteLine(string.Format("---------- Start Iterate_{0} ----------", ii));

                Reservoir.RefillReservoir(ii);

                //var timerIterate = new System.Diagnostics.Stopwatch();
                timerIterate.Restart();
                statistics.Add(new FindStatistics(ii));
                FindStatistics fs1 = statistics[statistics.Count - 1];


                // sb.AppendLine(string.Format("\nFindChainsNew iteration {0} start {1} chains, {2} bilevel chains",
                //      ii, strongWeakList.Count, bilevelChains.Count));
                fs1.StartChains = strongWeakList.Count;
                fs1.StartBilevelChains = bilevelChains.Count;

                strongWeakList = ExtendStrongWeakList(
                    ii,
                    strongWeakList,
                    cellLinkXs,
                    fs1,
                    sb,
                    reservoir,
                    timerIterate);

                // sb.AppendLine(string.Format("FindChainsNew iteration {0} end {1} chains, {2} bilevel chains",
                //      ii, strongWeakList.Count, bilevelChains.Count));
                fs1.EndChains = strongWeakList.Count;

                //timerIterate.Stop();
                TimeSpan timerElapsedIterate = timerIterate.Elapsed;
                // sb.AppendLine(string.Format("Iterate {0} {1} microseconds",
                //     ii, timerElapsedIterate.TotalMicroseconds));

                timerNotify.Start();
                JWriteLine(string.Format("---------- End Iterate_{0} {1} microseconds ----------",
                     ii, timerElapsedIterate.TotalMicroseconds));
                timerNotify.Stop();
                fs1.Duration = timerElapsedIterate;


                if (bDisplayListsPerIteration)
                {
                    JWriteLine("Display All Chains");
                    DisplaySelectedStrongWeakLists(strongWeakList, cellLinkXs, true);
                }

#if SEE_CHAINS
                Console.WriteLine("**** Pre CheckForReverseChains ****");
                Console.WriteLine("ByIndex");
                for (int jj = 0; jj < strongWeakList.Count; jj++)
                {
                    Console.WriteLine(string.Format("strongWeakList[{0}]  {1} {2}",
                        string.Format("{0}", jj).PadLeft(4),
                        EncodeListOfStrongWeakElements(strongWeakList[jj]),
                        EncodeStrongWeakList(strongWeakList[jj], cellLinkXs)));
                }
                // JWriteLine("ForEach");
                // int jj1 = 0;
                // foreach (StrongWeakList swl in strongWeakList)
                // {
                //     JWriteLine(string.Format("strongWeakList[{0}]  {1} {2}",
                //         string.Format("{0}", jj1++).PadLeft(4),
                //         EncodeListOfStrongWeakElements(swl),
                //         EncodeStrongWeakList(swl, cellLinkXs)));
                // }
#endif                

                StrongWeakList? reverseChain = CheckForReverseChains(strongWeakList, cellLinkXs);
                if (reverseChain != null)
                {
                    JWriteLine(string.Format("Found Reverse Chain"));
                    JWriteLine(string.Format("{0} {1}\n{2}",
                        EncodeListOfStrongWeakElements(reverseChain),
                        EncodeStrongWeakList(reverseChain, cellLinkXs),
                        EncodeContradictions(reverseChain.Contradictions)));
                    // we have a StrongWeakList with a contradiction
                    // reset bilevelchains to contain only this chain
                    NewBilevelChains();
                    AddToBilevelChains(reverseChain, cellLinkXs);
                }
#if DEBUG_CRC
                else
                {
                    JWriteLine("No reverse Chain found");
                }
#endif                

                // sb.AppendLine(string.Format(
                //      "bilevelChains.Count {0} WithContradiction {1} strongWeakList.Count {2}",
                //      bilevelChains.Count,
                //      CountBilevelChainsWithContradictions(),
                //      strongWeakList.Count));

                fs1.WithContradiction = CountBilevelChainsWithContradictions();
#if NOT_USE_RESERVOIR
                // Show bilevel chains for debug purposes
                JWriteLine(string.Format("\n**** NotUsingReservoir iteration {0} Start ****", ii));
                ListBilevelChainsSorted(strongWeakList, cellLinkXs);
                JWriteLine(string.Format("**** NotUsingReservoir iteration {0}   End ****\n", ii));
                
#endif

                ListBilevelChainsSorted(cellLinkXs);
#if FAULT_INFO
                FaultInfo postIterate = ReadProcessFaults();
                int deltaMajor = Convert.ToInt32(postIterate.Major) - Convert.ToInt32(preIterate.Major);
                int deltaMinor = Convert.ToInt32(postIterate.Minor) - Convert.ToInt32(preIterate.Minor);
                J2WriteLine(string.Format("   Iterate {0} Pre Minor {1} Major {2} Post Minor {3} Major {4} deltaMinor {5} deltaMajor {6}",
                    string.Format("{0}", ii).PadLeft(2),
                    string.Format("{0}",preIterate.Minor).PadLeft(5),
                    string.Format("{0}",preIterate.Major).PadLeft(5),
                    string.Format("{0}",postIterate.Minor).PadLeft(5),
                    string.Format("{0}",postIterate.Major).PadLeft(5),
                    string.Format("{0}",deltaMinor).PadLeft(5),
                    string.Format("{0}",deltaMajor)).PadLeft(5));
                preIterate = postIterate;
#endif



                // end of iteration loop

                TimeSpan totalIterationTime = timerIterate.Elapsed;
                TimeSpan totalIterationTimeUser = Process.GetCurrentProcess().UserProcessorTime;
                TimeSpan totalIterationTimeTotal = Process.GetCurrentProcess().TotalProcessorTime;
                timerIterate.Stop();
                string reportChainTimers = chainTimers.EncodeChainTime(
                    string.Format("Iteration {0}", ii),
                    timerCreateChains,
                    totalIterationTime);
                JWriteLine(reportChainTimers);
                sbChainTimers.AppendLine(reportChainTimers);
                string reportChainTimersUser = chainTimers.EncodeChainTimeUser(
                    string.Format("Iteration {0}", ii),
                    totalIterationTimeUser,
                    totalIterationTimeUser);
                JWriteLine(reportChainTimersUser);
                string reportChainTimersTotal = chainTimers.EncodeChainTimeTotal(
                    string.Format("Iteration {0}", ii),
                    totalIterationTimeTotal,
                    totalIterationTimeTotal);
                JWriteLine(reportChainTimersTotal);

                sbChainTimers.AppendLine(reportChainTimers);
                sbChainTimers.AppendLine(reportChainTimersUser);
                sbChainTimers.AppendLine(reportChainTimersTotal);

                if ((CountBilevelChainsWithContradictions() != 0) ||
                    (strongWeakList.Count == 0))
                {
                    break;
                }
            }

            JWrite(sbChainTimers.ToString());

            timerCreateChains.Stop();
            timerPostInitialize.Stop();

            TimeSpan timerElapsed = timerCreateChains.Elapsed;
            TimeSpan timerPostElapsed = timerPostInitialize.Elapsed;
            TimeSpan timerNotifyElapsed = timerNotify.Elapsed;
            TimeSpan initpluselapsed = timerElapsedInitialize + timerPostElapsed;



            List<Contradiction> uniqueContradictions = ContradictionsFromBilevelChains();
            UpdateCellsFromUniqueContradictions(uniqueContradictions);

            JWriteLine(string.Format("{0} Iterations", statistics.Count - 1));

            string stringIteration = "Iteration";
            string stringDuration = "Duration";
            string stringParallel = "Parallel";
            string stringStrong = "Strong";
            string stringBilevel = "Bilevel";
            string stringDropped = "Dropped";
            string stringUndropped = "Undropped";
            string stringEnd = "End";
            string stringContradictions = "Contradictions";

            int iterationWidth = stringIteration.Length;
            int durationWidth = stringDuration.Length;
            int parallelWidth = stringParallel.Length;
            int strongWidth = stringStrong.Length;
            int bilevelWidth = stringBilevel.Length;
            int droppedWidth = stringDropped.Length;
            int undroppedWidth = stringUndropped.Length;
            int endWidth = stringEnd.Length;
            endWidth = 4;
            int contradictionsWidth = stringContradictions.Length;


            JWriteLine(string.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8}",
                stringIteration.PadLeft(iterationWidth),
                stringDuration.PadLeft(durationWidth),
                stringParallel.PadLeft(parallelWidth),
                stringStrong.PadLeft(strongWidth),
                stringBilevel.PadLeft(bilevelWidth),
                stringDropped.PadLeft(droppedWidth),
                stringUndropped.PadLeft(undroppedWidth),
                stringEnd.PadLeft(endWidth),
                stringContradictions.PadLeft(contradictionsWidth)));

            double totalMicroseconds = 0;
            TimeSpan totalParallel = TimeSpan.Zero;

            for (int ii = 0; ii < statistics.Count + 1; ii++)
            {
                if (ii == statistics.Count)
                {
                    JWriteLine(string.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8}",
                        string.Format("{0}", "Total").PadLeft(iterationWidth),
                        string.Format("{0:0.0}", totalMicroseconds).PadLeft(durationWidth),
                        string.Format("{0:0.0}", totalParallel.TotalMicroseconds).PadLeft(parallelWidth),
                        string.Format(" ").PadLeft(parallelWidth),
                        string.Format("{0}", 0).PadLeft(strongWidth),
                        string.Format("{0}", 0).PadLeft(bilevelWidth),
                        string.Format("{0}", 0).PadLeft(droppedWidth),
                        string.Format("{0}", 0).PadLeft(undroppedWidth),
                        string.Format("{0}", 0).PadLeft(endWidth),
                        string.Format("{0}", 0).PadLeft(contradictionsWidth)));
                }
                else
                {
                    FindStatistics fs2 = statistics[ii];
                    totalMicroseconds += fs2.Duration.TotalMicroseconds;
                    totalParallel += fs2.Parallel;
                    if (fs2.Iteration == -1)
                    {
                        JWriteLine(string.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8}",
                            string.Format("{0}", "Init").PadLeft(iterationWidth),
                            string.Format("{0:0.0}", fs2.Duration.TotalMicroseconds).PadLeft(durationWidth),
                            string.Format("{0:0.0}", fs2.Parallel.TotalMicroseconds).PadLeft(parallelWidth),
                            string.Format("{0}", fs2.StartChains).PadLeft(strongWidth),
                            string.Format("{0}", fs2.StartBilevelChains).PadLeft(bilevelWidth),
                            string.Format("{0}", fs2.DroppedChains).PadLeft(droppedWidth),
                            string.Format("{0}", fs2.UndroppedChains).PadLeft(undroppedWidth),
                            string.Format("{0}", fs2.EndChains).PadLeft(endWidth),
                            string.Format("{0}", fs2.WithContradiction).PadLeft(contradictionsWidth)));
                    }

                    else
                    {
                        JWriteLine(string.Format("{0} {1} {2} {3} {4} {5} {6} {7}",
                            string.Format("{0}", fs2.Iteration).PadLeft(iterationWidth),
                            string.Format("{0:0.0}", fs2.Duration.TotalMicroseconds).PadLeft(durationWidth),
                             string.Format("{0:0.0}", fs2.Parallel.TotalMicroseconds).PadLeft(parallelWidth),
                            string.Format("{0}", fs2.StartChains).PadLeft(strongWidth),
                            string.Format("{0}", fs2.StartBilevelChains).PadLeft(bilevelWidth),
                            string.Format("{0}", fs2.DroppedChains).PadLeft(droppedWidth),
                            string.Format("{0}", fs2.UndroppedChains).PadLeft(undroppedWidth),
                            string.Format("{0}", fs2.EndChains).PadLeft(endWidth),
                            string.Format("{0}", fs2.WithContradiction).PadLeft(contradictionsWidth)));
                    }
                }
            }
            JWriteLine(string.Format("CreateChains {0:0.0} microseconds", timerElapsed.TotalMicroseconds));
            JWriteLine(string.Format("TotalMicroseconds {0:0.0}", totalMicroseconds));
            JWriteLine(string.Format("initpluselapsed {0:0.0} = timerElapsedInitialize {1} + timerPostElapsed {2}",
                initpluselapsed.TotalMicroseconds,
                timerElapsedInitialize.TotalMicroseconds,
                timerPostElapsed.TotalMicroseconds));
            JWriteLine(string.Format("Notify {0:0.0} microseconds", timerNotifyElapsed.TotalMicroseconds));
            JWriteLine(string.Format("PostInitialize {0:0.0} microseconds", timerPostElapsed.TotalMicroseconds));

            string accumulateFile = "accumulate.txt";
            string accumulate = string.Format("Counter,{0},Parallel,{1},TotalMicroseconds,{2},CreateChains,{3}",
                Actions.counter,
                totalParallel.TotalMicroseconds,
                totalMicroseconds,
                timerElapsed.TotalMicroseconds);
            File.AppendAllText(accumulateFile, accumulate + "\n");                

            JWrite(sb.ToString());

            JWriteLine("FindChainsNew End");
            return uniqueContradictions;
        }

        private void DisplaySelectedStrongWeakLists(
            List<StrongWeakList> strongWeakLists,
            List<CellLinkX> cellLinkXs,
            bool bDisplayAll)
        {
            TrackCall("DisplaySelectedStrongWeakLists");


            List<IndexFirstCell> indexFirstCell = new List<IndexFirstCell>();

            // populate the indexFirstCell List from cellLinkX indices
            for (int ii = 0; ii < strongWeakLists.Count; ii++)
            {
                int cellIndex = FirstCellFromCellLinkX(cellLinkXs[strongWeakLists[ii][0].Value]).Location;
                indexFirstCell.Add(new IndexFirstCell(ii, cellIndex));
            }

            List<IndexFirstCell> indexFirstCellSorted = indexFirstCell.OrderBy(o => o.FirstCellIndex).ToList();

            for (int jj = 0; jj < indexFirstCellSorted.Count; jj++)
            {
                int ii = indexFirstCellSorted[jj].Index;
                string testKey1 = EncodeStrongWeakList(strongWeakLists[ii], cellLinkXs).Substring(1);
                string testKey = testKey1.Replace("not", "");
                bool bDisplayChainFormation = IsKeyOfInterest(testKey);

                if (bDisplayChainFormation || bDisplayAll)
                {
                    JWriteLine(string.Format("strongWeakList[{0}] {1} {2}",
                        string.Format("{0}", ii).PadLeft(3),
                        EncodeListOfStrongWeakElements(strongWeakLists[ii]),
                        EncodeStrongWeakList(strongWeakLists[ii], cellLinkXs)));
                }
            }
        }

        private List<StrongWeakList> Junk(
            List<int> cellXLinksBilevel,
            List<int> cellXLinksBilocation,
            List<int> cellXLinksWeak,
            List<int> cellXLinksMultilevel,
            List<CellLinkX> cellLinkXs,
            Stopwatch timerInitialize)
        {
            TrackCall("Junk");
            JWriteLine("Junk Start");

            JWriteLine(string.Format(">> Junk start {0}", timerInitialize.Elapsed.TotalMicroseconds));
            List<StrongWeakList> strongWeakLists = new List<StrongWeakList>();

            var timerCreateChains = new System.Diagnostics.Stopwatch();
            timerCreateChains.Start();
            JWriteLine(string.Format(">> Junk timerCreateChains start {0}", timerInitialize.Elapsed.TotalMicroseconds));

            timerCreateChains.Stop();
            JWriteLine(string.Format(">> JunkChains timerCreateChains end {0}", timerInitialize.Elapsed.TotalMicroseconds));

            TimeSpan timerElapsed = timerCreateChains.Elapsed;
            JWriteLine(string.Format("CreateChains {0} microseconds", timerElapsed.TotalMicroseconds));
            JWriteLine(string.Format("Created {0} strongWeakLists", strongWeakLists.Count));

            // List<Contradiction> contradictions = ExtendBilevelChainsVersion2(cellLinkXs);
            JWriteLine("Junk End");
            JWriteLine(string.Format(">> Junk end {0}", timerInitialize.Elapsed.TotalMicroseconds));

            return strongWeakLists;
        }


        private List<StrongWeakList> CreateInitialStrongWeakChains(
            List<int> cellXLinksBilevel,
            List<int> cellXLinksBilocation,
            List<int> cellXLinksWeak,
            List<int> cellXLinksMultilevel,
            List<CellLinkX> cellLinkXs,
            Stopwatch timerInitialize)
        {
            TrackCall("CreateInitialStrongWeakChains");
            JWriteLine("CreateInitialStrongWeakChains Start");

            JWriteLine(string.Format(">> CreateInitialStrongweakChains start {0}", timerInitialize.Elapsed.TotalMicroseconds));

            List<StrongWeakList> strongWeakLists = new List<StrongWeakList>();

            // initial chains from Bilocation CellLinkX

            var timerCreateChains = new System.Diagnostics.Stopwatch();
            timerCreateChains.Start();
            JWriteLine(string.Format(">> CreateInitialStrongweakChains timerCreateChains start {0}", timerInitialize.Elapsed.TotalMicroseconds));



            for (int ii = 0; ii < cellXLinksBilocation.Count; ii++)
            {
#if FOUND_CHAIN
                int currentTerminatedHashSetSize = terminatedChainHash.Count;
                int currentTotalTerminatedChains = totalTerminatedChains;


                foundChainCount = 0;
                foundChainMaxLength = -1;
                foundChainHash = new HashSet<string>();

                for (int jj = 0; jj < maxLengthHistogramSize; jj++)
                {
                    foundChainBySize[jj] = 0;
                }
#endif                

                if (bDoTellAICC)
                {
                    JWriteLine("- Bilocation StrongWeakList Strong");
                }

                StrongWeakList cellLinkXChainStrong = StartCellLinkXChainNew(
                    cellXLinksBilocation[ii],
                    cellXLinksBilevel,
                    cellXLinksBilocation,
                    cellXLinksWeak,
                    cellXLinksMultilevel,
                    cellLinkXs,
                    StrongWeakType.Strong);

                if (cellLinkXChainStrong.Count != 0)
                {
                    strongWeakLists.Add(cellLinkXChainStrong);
                    // JWriteLine(string.Format("strongWeakLists[{0}] {1}", 
                    //     string.Format("{0}", strongWeakLists.Count - 1).PadLeft(3),
                    //     EncodeStrongWeakList(strongWeakLists[strongWeakLists.Count -1], cellLinkXs)));
                }

                if (bDoTellAICC)
                {
                    JWriteLine("- Bilocation StrongWeakList Weak");
                }
                StrongWeakList cellLinkXChainWeak = StartCellLinkXChainNew(
                    cellXLinksBilocation[ii],
                    cellXLinksBilevel,
                    cellXLinksBilocation,
                    cellXLinksWeak,
                    cellXLinksMultilevel,
                    cellLinkXs,
                    StrongWeakType.Weak);

                if (cellLinkXChainWeak.Count != 0)
                {
                    strongWeakLists.Add(cellLinkXChainWeak);
                    //     JWriteLine(string.Format("strongWeakLists[{0}] {1}", 
                    //         string.Format("{0}", strongWeakLists.Count - 1).PadLeft(3),
                    //         EncodeStrongWeakList(strongWeakLists[strongWeakLists.Count -1], cellLinkXs)));
                }
            }

            timerCreateChains.Stop();
            JWriteLine(string.Format(">> CreateInitialStrongweakChains timerCreateChains end {0}", timerInitialize.Elapsed.TotalMicroseconds));

            TimeSpan timerElapsed = timerCreateChains.Elapsed;
            JWriteLine(string.Format("CreateChains {0} microseconds", timerElapsed.TotalMicroseconds));
            JWriteLine(string.Format("Created {0} strongWeakLists", strongWeakLists.Count));

            // List<Contradiction> contradictions = ExtendBilevelChainsVersion2(cellLinkXs);
            JWriteLine("CreateInitialStrongWeakChains End");
            JWriteLine(string.Format(">> CreateInitialStrongweakChains end {0}", timerInitialize.Elapsed.TotalMicroseconds));

            return strongWeakLists;
        }

        private StrongWeakList StartCellLinkXChainNew(
            int firstLink,
            List<int> cellXLinksBilevel,
            List<int> cellXLinksBilocation,
            List<int> cellXLinksWeak,
            List<int> cellXLinksMultilevel,
            List<CellLinkX> cellLinkXs,
            StrongWeakType strongWeakType)
        {
            TrackCall("StartCellLinkXChainNew");


            CellLinkX firstCellLinkX = cellLinkXs[firstLink];
            Cell firstCell = FirstCellFromCellLinkX(firstCellLinkX);
            // do we only want strong chains that start with bilevel cells
            bool bCreate = (bCreateBilevelStartOnly) ? (firstCell.ValueCount == 2) : true;
            if (bCreateStrongChainsOnly)
            {
                bCreate &= (strongWeakType == StrongWeakType.Strong);
            }
            if (bCreateBilocationOnly)
            {
                bCreate &= (firstCellLinkX.CellLinkClass == CellLinkClass.Bilocation);
            }
            if (!bCreate)
            {
                return new StrongWeakList(strongWeakType);
            }

            StrongWeakList cellLinkXChain = new StrongWeakList(strongWeakType);
            cellLinkXChain.AddNewElement(firstLink);

            string testKey1 = EncodeStrongWeakList(cellLinkXChain, cellLinkXs).Substring(1);
            string testKey = testKey1.Replace("not", "");
            bool bPerformChainFormation = IsKeyOfInterest(testKey);
            if (!bPerformChainFormation)
            {
                return new StrongWeakList(strongWeakType);

            }

            if (bDoTellAICC9)
            {
                JWriteLine(string.Format("\nStartCellLinkXChainNew Start {0} {1}",
                    firstLink,
                    EncodeStrongWeakElement(cellLinkXChain[0], cellLinkXs)));
            }

            if (bDoTellAICC9)
            {
                JWriteLine(string.Format("StartCellLinkXChainNew End {0} {1}\n",
                    firstLink,
                    EncodeStrongWeakElement(cellLinkXChain[0], cellLinkXs)));
            }

            // do not test for bilevel until we have added a link
            return cellLinkXChain;
        }
        


        private List<StrongWeakList> ExtendStrongWeakList(
            int depth,
            List<StrongWeakList> oldStrongWeakList,
            List<CellLinkX> cellLinkXs,
            FindStatistics fs,
            StringBuilder sb,
            Reservoir reservoir,
            Stopwatch timerIterate)
        {
#if TRACK_CALL
            TrackCall("ExtendStrongWeakList");
#endif
            StringBuilder sbIntervals = new StringBuilder();           
            sbIntervals.AppendLine(string.Format(">> ExtendStrongWeakList Start {0}", timerIterate.Elapsed.TotalMicroseconds));
            NewBilevelChains();

       


            int newChains = 0;
            int droppedChains = 0;
            int undroppedChains = 0;

#if VERBOSE
            JWriteLine(string.Format("{0} StrongWeakList in oldStrongWeakList", oldStrongWeakList.Count));
#endif
            List<ListAndList> listAndLists = SharedListsAndLists.ListAndLists;
#if VERBOSE
            JWriteLine(string.Format("{0} ListAndList in listAndLists", SharedListsAndLists.ListAndLists.Count));
#endif

#if SHOW_QUEUE_AND_LIST_STATUS
            Console.WriteLine(string.Format("{0} ListAndList Instances", listAndLists.Count));
            for (int ii = 0; ii < listAndLists.Count; ii++)
            {
                Console.WriteLine(string.Format(
                    "listAndList[{0}] Index {1} listListsCount {2} queueListsCount {3} listElementsCount {4} queueElementsCount {5} matchStatesCount {6}",
                    string.Format("{0}", ii).PadLeft(3),
                    string.Format("{0}", listAndLists[ii].Index).PadLeft(3),
                    listAndLists[ii].ListListsCount,
                    listAndLists[ii].QueueListsCount,
                    listAndLists[ii].ListElementsCount,
                    listAndLists[ii].QueueElementsCount,
                    listAndLists[ii].MatchStatesCount));
            }
#endif

            ParallelOptions options = new ParallelOptions
            {
                MaxDegreeOfParallelism = Nthreads
            };

#if VERBOSE
            Console.WriteLine("Start ParallelForEach");
#endif            

            Stopwatch masterStopwatch = new Stopwatch();
            masterStopwatch.Start();

            Console.WriteLine(string.Format("Environment.ProcessorCount {0} NThreads {1}", Environment.ProcessorCount, Nthreads));
            JWriteLine(string.Format("Environment.ProcessorCount {0} NThreads {1}", Environment.ProcessorCount, Nthreads));


            Actions.SetTrackCallEnabled(false);


            Reservoir.topUpStopwatch = new Stopwatch();
            Reservoir.topUpTime = TimeSpan.Zero;
#if OLD_TIMERS            
            TimeSpan threadProcessingTime = TimeSpan.Zero;
            TimeSpan setupTime = TimeSpan.Zero;
            TimeSpan preAddToCell = TimeSpan.Zero;
            TimeSpan postAddToCell = TimeSpan.Zero;
            TimeSpan durationSum = TimeSpan.Zero;
            TimeSpan beginAtTime = TimeSpan.Zero;
            TimeSpan endAtTime = TimeSpan.Zero;
#endif            
            int chainCount = 0;

            // Process StrongWeakLists in OldStrongWeakList in Parallel

            int nBatches = Nthreads;
            //nBatches = oldStrongWeakList.Count / 8;

            List<BatchOfStrongWeakLists> batchesOfStrongWeakLists = new List<BatchOfStrongWeakLists>();
            for (int ii = 0; ii < nBatches; ii++)
            {
                batchesOfStrongWeakLists.Add(new BatchOfStrongWeakLists(ii));
            }


            //List<List<StrongWeakList>> listsOfStrongWeakLists = new List<List<StrongWeakList>>();
            // for (int ii = 0; ii < nBatches; ii++)
            // {
            //     listsOfStrongWeakLists.Add(new List<StrongWeakList>());
            // }

            for (int ii = 0; ii < oldStrongWeakList.Count; ii++)
            {
                int index = ii % nBatches;
                //listsOfStrongWeakLists[index].Add(oldStrongWeakList[ii]); 
                batchesOfStrongWeakLists[index].ListOfStrongWeakLists.Add(oldStrongWeakList[ii]);
            }

            JWriteLine(string.Format("oldStrongWeakList.Count {0} Nthreads {1} nBatches {2}",
                oldStrongWeakList.Count, Nthreads, nBatches));

            int totalLists = 0;
            // for (int ii = 0; ii < listsOfStrongWeakLists.Count; ii++)
            // {
            //     // string tell = string.Format("listsOfStrongWeakLists[{0}] has {1} instances", ii, listsOfStrongWeakLists[ii].Count);
            //     // Console.WriteLine(tell);
            //     // JWriteLine(tell);
            //     totalLists += listsOfStrongWeakLists[ii].Count;
            // }
            for (int ii = 0; ii < batchesOfStrongWeakLists.Count; ii++)
            {
                totalLists += batchesOfStrongWeakLists[ii].ListOfStrongWeakLists.Count;
            }
#if VERBOSE          
            string tell1 = string.Format("oldStrongWeakList.Count {0} totalLists {1}", oldStrongWeakList.Count, totalLists);
            Console.WriteLine(tell1);
            JWriteLine(tell1);
#endif            

            // Console.WriteLine("Before Parallel.ForEach");
            // ThreadCpuMonitor.GetThreadCpuTimes();
            // ThreadCpuMonitor.GetThreadCpuTimes2();

            sbIntervals.AppendLine(string.Format(">> Parallel.ForEach Started {0}", timerIterate.Elapsed.TotalMicroseconds));

            var startTimeProcess = DateTime.UtcNow;
            var startCpuUsageProcess = Process.GetCurrentProcess().TotalProcessorTime;

            // List<ThreadCpuMonitor.ThreadTimesFromProc> threadTimesFromProc = ThreadCpuMonitor.ThreadTimesForProc();
            // ThreadCpuMonitor.DisplayThreadTimesFromProc(threadTimesFromProc);

#if THREAD_CPU_MONITOR
#if VERBOSE
            Console.WriteLine("Before Parallel.ForEach");
            Console.WriteLine(string.Format("Before Parallel.ForEach {0} ms since boot", ThreadCpuMonitor.MsSinceBoot().TotalMilliseconds));
            JWriteLine(string.Format("*** Before Parallel.ForEach {0} ms since boot", ThreadCpuMonitor.MsSinceBoot().TotalMilliseconds));             //ThreadCpuMonitor.GetThreadCpuTimes2();
#endif
#endif
#if THREAD_CPU_MONITOR
#if VERBOSE
            ThreadCpuMonitor.GetThreadCpuTimes3();
#endif
#endif
            //Parallel.ForEach(oldStrongWeakList, options, strongWeakList =>
            //Parallel.ForEach(listsOfStrongWeakLists, options, listOfStrongWeakLists =>

#if COMPUTE_ONLY
            int parallelCount = 0;
#if RUSAGE            
            long totalThreadTime = 0;
#endif            
#endif
#if !COMPUTE_ONLY
            int parallelCount = 0;
#if RUSAGE            
            long totalThreadTime = 0;
#endif            
#endif
            Parallel.ForEach(batchesOfStrongWeakLists, options, batchOfStrongWeakLists =>
            {
                // for (int ll = 0; ll < listOfStrongWeakLists.Count; ll++)
                // {
                //     StrongWeakList strongWeakList = listOfStrongWeakLists[ll];

#if CONSOLE_DURING_PARALLEL
                Console.WriteLine(string.Format("BatchId {0}", batchOfStrongWeakLists.BatchId));
#endif
                // Console.WriteLine(string.Format("Before Parallel.ForEach Batch {0}", batchOfStrongWeakLists.BatchId));
                // ThreadCpuMonitor.GetThreadCpuTimes();

#if COMPUTE_ONLY
#if RUSAGE
                Thread.CurrentThread.Name = string.Format("ThreadName {0}", parallelCount++);
                string threadName = Thread.CurrentThread.Name;
                ThreadCpuMonitor.RUsage startUsage;
                ThreadCpuMonitor.RUsage endUsage;
                ThreadCpuMonitor.getrusage(ThreadCpuMonitor.RUSAGE_THREAD, out startUsage);
#endif
#endif
#if !COMPUTE_ONLY
#if RUSAGE
                Thread.CurrentThread.Name = string.Format(
                    "ThreadName {0} ManagedThreadId {1}",
                    parallelCount++,
                    Thread.CurrentThread.ManagedThreadId);
                string threadName = Thread.CurrentThread.Name;
                ThreadCpuMonitor.RUsage startUsage;
                ThreadCpuMonitor.RUsage endUsage;
                ThreadCpuMonitor.getrusage(ThreadCpuMonitor.RUSAGE_THREAD, out startUsage);
#endif
#endif
                for (int ll = 0; ll < batchOfStrongWeakLists.ListOfStrongWeakLists.Count; ll++)
                {
#if COMPUTE_ONLY

                    //Stopwatch computeOnlyStopwatch = new Stopwatch();
                    //computeOnlyStopwatch.Start();
                    for (int ii = 0; ii < 50; ii++)
                    {
                        int xx = 0;

                        for (int jj = 0; jj < 1000000; jj++)
                        {
                            xx++;
                        }

                    }

                    //computeOnlyStopwatch.Stop();
                    //Console.WriteLine(string.Format("Compute Only {0} microseconds", computeOnlyStopwatch.Elapsed.TotalMicroseconds));

#endif
#if !COMPUTE_ONLY
                    StrongWeakList strongWeakList = batchOfStrongWeakLists.ListOfStrongWeakLists[ll];

#if OLD_TIMERS
                    beginAtTime = masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    // record time before assigning ListAndList instance
                    TimeSpan localBeginAt = masterStopwatch.Elapsed;
#endif

                    ListAndList listAndList = SharedListsAndLists.GetListAndListForThread(Thread.CurrentThread.ManagedThreadId);
#if !OLD_TIMERS
                    // transfer BeingAt time to 
                    listAndList.ThreadTimes.BeginAtTime = localBeginAt;
#endif
                    //listAndList.ResetListAndList(strongWeakList);
                    listAndList.ResetListAndList(strongWeakList);
#if OLD_TIMERS
                    setupTime = masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.SetupTime = masterStopwatch.Elapsed;
#endif

                    listAndList.BatchID = batchOfStrongWeakLists.BatchId;
                    // Console.WriteLine(string.Format("Process task {0} list {1}",
                    //     Thread.CurrentThread.ManagedThreadId,
                    //     listAndList.Index));
                    listAndList.BeginAt = masterStopwatch.Elapsed;
                    listAndList.ThreadId = Thread.CurrentThread.ManagedThreadId;
#if SET_LIST_AND_LIST
                    listAndList.StrongWeakList.ListAndList = listAndList;
#endif
                    int eventCount = 0;


#if OLD_TIMERS
                    preAddToCell = masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.PreAddToCell = masterStopwatch.Elapsed;
#endif
                    TimeSpan callAt = masterStopwatch.Elapsed;
                    listAndList.ExtendedStrongWeakList = AddToCellLinkXChainVersion4(
                        depth,
                        listAndList.StrongWeakList,
                        cellLinkXs,
                        false,
                        false,
                        masterStopwatch,
                        listAndList.Events,
                        ref eventCount,
                        listAndList.PreallocatedOriginalCandidates,
                        listAndList.PreallocatedTempChains,
                        listAndList.PreallocatedCandidates1,
                        listAndList.PreallocatedCellLinkXIndices,
                        listAndList.PreallocatedContradictions,
                        listAndList.PreallocatedCandidates2,
                        listAndList.PreallocatedMatchStates,
                        listAndList.PreallocatedFoundCellsDictionary,
                        listAndList.PreallocatedStrongWeakElementsToConcatenate
#if !NO_LIST_YESNOVALUE
                        ,
                        listAndList
#endif
                        );


#if OLD_TIMERS
                    postAddToCell = masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.PostAddToCell = masterStopwatch.Elapsed;
#endif
                    // recurse
                    listAndList.EventCount = eventCount;
                    TimeSpan doneAt = masterStopwatch.Elapsed;
                    TimeSpan duration = doneAt - callAt;
                    // Console.WriteLine(string.Format("Thread {0} callAt {1} doneAt {2} Durati0on {3}",
                    //     listAndList.ThreadId, callAt.TotalMilliseconds, doneAt.TotalMilliseconds, duration.TotalMilliseconds));



                    // JWriteLine(string.Format("AddToCellLinkXChainVersion4[{0}] return {1} chains",
                    //     ii, newTempXChains.Count));

                    if (listAndList.ExtendedStrongWeakList.Count == 0)
                    {
                        droppedChains++;
                    }
                    else
                    {
                        // JWriteLine(string.Format("AddToCellLinkXChainVersion2[{0}] return {1} chains",
                        //     ii, newTempXChains.Count));
                        undroppedChains++;
                    }
                    listAndList.EndAt = masterStopwatch.Elapsed;

#if REPORT_EVENTS_2
 
                if (Nthreads == 1)                {
                    doReportEvents(listAndList);
                }
#endif

#if OLD_TIMERS
                    threadProcessingTime += masterStopwatch.Elapsed;
                    durationSum += masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.ThreadProcessingTime += masterStopwatch.Elapsed;
                    listAndList.ThreadTimes.DurationSum += masterStopwatch.Elapsed;
#endif
                    chainCount++;
#if INVESTIGATE_SLOWNESS || INVESTIGATE_SLOWNESS_THREADS
#if OLD_TIMERS
                    endAtTime = masterStopwatch.Elapsed;
#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.EndAtTime = masterStopwatch.Elapsed;
#endif

#endif
#if INVESTIGATE_SLOWNESS_THREADS
#if OLD_TIMERS
                    Console.WriteLine(string.Format("Thread {0} BeginAt {1} EndAt {2} callAt {3} doneAt {4}",
                        Thread.CurrentThread.ManagedThreadId,
                        string.Format("{0:###.0}", beginAtTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", endAtTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", callAt.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", doneAt.TotalMicroseconds).PadLeft(6)));
#endif
#if !OLD_TIMERS
#if CONSOLE_DURING_PARALLEL
                    Console.WriteLine(string.Format("Thread {0} BeginAt {1} EndAt {2} callAt {3} doneAt {4}",
                        Thread.CurrentThread.ManagedThreadId,
                        string.Format("{0:###.0}", listAndList.ThreadTimes.BeginAtTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.EndAtTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", callAt.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", doneAt.TotalMicroseconds).PadLeft(6)));
#endif
#endif

                    //listAndList.BeginAtTimes[listAndList.AtTimesUsed] = beginAtTime;
                    //listAndList.EndAtTimes[listAndList.AtTimesUsed] = endAtTime;
                    listAndList.BeginAtTimes[listAndList.AtTimesUsed] = callAt;
                    listAndList.EndAtTimes[listAndList.AtTimesUsed] = doneAt;
                    listAndList.BatchIds[listAndList.AtTimesUsed] = batchOfStrongWeakLists.BatchId;
                    listAndList.AtTimesUsed++;
#endif
#if INVESTIGATE_SLOWNESS
#if OLD_TIMERS
                    endAtTime = masterStopwatch.Elapsed;
                    string reportTime = string.Format("Thread {0} {1}{2} Setup {3} Pre {4} Post {5} Finish {6} BeginAt {7} EndAt {8}", 
                    Thread.CurrentThread.ManagedThreadId,
                    EncodeListOfStrongWeakElements(strongWeakList),
                    EncodeStrongWeakList(strongWeakList, theReservoir.CellLinkXs),
                    string.Format("{0:###.0}",setupTime.TotalMicroseconds).PadLeft(6),
                    string.Format("{0:###.0}",preAddToCell.TotalMicroseconds).PadLeft(6),
                    string.Format("{0:###.0}",postAddToCell.TotalMicroseconds).PadLeft(6),
                    string.Format("{0:###.0}",masterStopwatch.Elapsed.TotalMicroseconds).PadLeft(6),
                    string.Format("{0:###.0}",beginAtTime.TotalMicroseconds).PadLeft(10),
                    string.Format("{0:###.0}",endAtTime.TotalMicroseconds).PadLeft(10));

#endif
#if !OLD_TIMERS
                    listAndList.ThreadTimes.EndAtTime = masterStopwatch.Elapsed;


#if CONSOLE_DURING_PARALLEL
                    string reportTime = string.Format("Thread {0} Batch {1} {2}{3} BeginAt {4} Setup {5} Pre {6} Post {7} EndAt {8}",
                        string.Format("{0}",Thread.CurrentThread.ManagedThreadId).PadLeft(2),
                        string.Format("{0}",batchOfStrongWeakLists.BatchId).PadLeft(2),
                        EncodeListOfStrongWeakElements(strongWeakList),
                        EncodeStrongWeakList(strongWeakList, theReservoir.CellLinkXs),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.BeginAtTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.SetupTime.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.PreAddToCell.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.PostAddToCell.TotalMicroseconds).PadLeft(6),
                        string.Format("{0:###.0}", listAndList.ThreadTimes.EndAtTime.TotalMicroseconds).PadLeft(6));
#endif
#endif
#if CONSOLE_DURING_PARALLEL
                    Console.WriteLine(reportTime);
                    if (Nthreads == 1)
                    {
                        JWriteLine(reportTime);
                    }
#endif
#endif
#endif
                }

#if COMPUTE_ONLY
#if RUSAGE
                ThreadCpuMonitor.getrusage(ThreadCpuMonitor.RUSAGE_THREAD, out endUsage);

                long userTimeMs = (endUsage.ru_utime.tv_sec - startUsage.ru_utime.tv_sec) * 1000 +
                        (endUsage.ru_utime.tv_usec - startUsage.ru_utime.tv_usec) / 1000;
                long systemTimeMs = (endUsage.ru_stime.tv_sec - startUsage.ru_stime.tv_sec) * 1000 +
                        (endUsage.ru_stime.tv_usec - startUsage.ru_stime.tv_usec) / 1000;

                long userTimeUs = (endUsage.ru_utime.tv_sec - startUsage.ru_utime.tv_sec) * 1000000 +
                        (endUsage.ru_utime.tv_usec - startUsage.ru_utime.tv_usec);
                long systemTimeUs = (endUsage.ru_stime.tv_sec - startUsage.ru_stime.tv_sec) * 1000000 +
                        (endUsage.ru_stime.tv_usec - startUsage.ru_stime.tv_usec);

                string showTime = string.Format(
                    " endUsage.ru_utime.tv_sec {0} startUsage.ru_utime.tv_sec {1}" +
                    " endUsage.ru_utime.tv_usec {2} startUsage.ru_utime.tv_usec {3}",
                    endUsage.ru_utime.tv_sec,
                    startUsage.ru_utime.tv_sec,
                    endUsage.ru_utime.tv_usec,
                    startUsage.ru_utime.tv_usec);

                Console.WriteLine($"{threadName} CPU time: User={userTimeMs} ms, System={systemTimeMs} ms");
                Console.WriteLine($"{threadName} CPU time: User={userTimeUs} us, System={systemTimeUs} us");
                Console.WriteLine(showTime);
                JWriteLine($"{threadName} CPU time: User{userTimeMs} ms, System={systemTimeMs} ms");
                JWriteLine($"{threadName} CPU time: User={userTimeUs} us, System={systemTimeUs} us");
                JWriteLine(showTime);

                totalThreadTime += userTimeUs;
#endif                
#endif
#if !COMPUTE_ONLY
#if RUSAGE
                ThreadCpuMonitor.getrusage(ThreadCpuMonitor.RUSAGE_THREAD, out endUsage);

                long userTimeMs = (endUsage.ru_utime.tv_sec - startUsage.ru_utime.tv_sec) * 1000 +
                        (endUsage.ru_utime.tv_usec - startUsage.ru_utime.tv_usec) / 1000;
                long systemTimeMs = (endUsage.ru_stime.tv_sec - startUsage.ru_stime.tv_sec) * 1000 +
                        (endUsage.ru_stime.tv_usec - startUsage.ru_stime.tv_usec) / 1000;

                long userTimeUs = (endUsage.ru_utime.tv_sec - startUsage.ru_utime.tv_sec) * 1000000 +
                        (endUsage.ru_utime.tv_usec - startUsage.ru_utime.tv_usec);
                long systemTimeUs = (endUsage.ru_stime.tv_sec - startUsage.ru_stime.tv_sec) * 1000000 +
                        (endUsage.ru_stime.tv_usec - startUsage.ru_stime.tv_usec);

                string showTime = string.Format(
                    " endUsage.ru_utime.tv_sec {0} startUsage.ru_utime.tv_sec {1}" +
                    " endUsage.ru_utime.tv_usec {2} startUsage.ru_utime.tv_usec {3}",
                    endUsage.ru_utime.tv_sec,
                    startUsage.ru_utime.tv_sec,
                    endUsage.ru_utime.tv_usec,
                    startUsage.ru_utime.tv_usec);

                Console.WriteLine($"{threadName} CPU time: User={userTimeMs} ms, System={systemTimeMs} ms");
                Console.WriteLine($"{threadName} CPU time: User={userTimeUs} us, System={systemTimeUs} us");
                Console.WriteLine(showTime);
                JWriteLine($"{threadName} CPU time: User{userTimeMs} ms, System={systemTimeMs} ms");
                JWriteLine($"{threadName} CPU time: User={userTimeUs} us, System={systemTimeUs} us");
                JWriteLine(showTime);
                totalThreadTime += userTimeUs;
#endif                
#endif

                // Console.WriteLine(string.Format("After Parallel.ForEach Batch {0}",batchOfStrongWeakLists.BatchId));

                // ThreadCpuMonitor.GetThreadCpuTimes();


            }
            );

            // Console.WriteLine("After Parallel.ForEach");
            // ThreadCpuMonitor.ThreadsForProc();
#if COMPUTE_ONLY
#if RUSAGE
            string tellTotalThreadTime = string.Format("Total Thread Time {0}", totalThreadTime);
            Console.WriteLine(tellTotalThreadTime);
            JWriteLine(tellTotalThreadTime);
#endif            
#endif
#if !COMPUTE_ONLY
#if RUSAGE
            string tellTotalThreadTime = string.Format("Total Thread Time {0}", totalThreadTime);
            Console.WriteLine(tellTotalThreadTime);
            JWriteLine(tellTotalThreadTime);
#endif            
#endif

#if THREAD_CPU_MONITOR
#if VERBOSE
            Console.WriteLine("After Parallel.ForEach");
            Console.WriteLine(string.Format("After Parallel.ForEach {0} ms since boot", ThreadCpuMonitor.MsSinceBoot().TotalMilliseconds)); 
            JWriteLine(string.Format("**** After Parallel.ForEach {0} ms since boot", ThreadCpuMonitor.MsSinceBoot().TotalMilliseconds)); 
#endif
#endif
#if THREAD_CPU_MONITOR
#if VERBOSE
            //ThreadCpuMonitor.GetThreadCpuTimes2();
            ThreadCpuMonitor.GetThreadCpuTimes3();
#endif
#endif

            // List<ThreadCpuMonitor.ThreadTimesFromProc> threadTimesFromProc1 = ThreadCpuMonitor.ThreadTimesForProc();
            // Console.WriteLine("Before Parallel.ForEach");
            // ThreadCpuMonitor.DisplayThreadTimesFromProc(threadTimesFromProc);
            // Console.WriteLine("After Parallel.ForEach");
            // ThreadCpuMonitor.DisplayThreadTimesFromProc(threadTimesFromProc1);

            sbIntervals.AppendLine(string.Format(">> Parallel.ForEach Ended {0}", timerIterate.Elapsed.TotalMicroseconds));

            // Console.WriteLine("After Parallel.ForEach");
            // ThreadCpuMonitor.GetThreadCpuTimes();
            // ThreadCpuMonitor.GetThreadCpuTimes2();
            TimeSpan tsEndParallelForEach = masterStopwatch.Elapsed;
            fs.Parallel = tsEndParallelForEach;

            // TopUpTime is accumulated (under lock) in the Reservoir
#if VERBOSE
            Console.WriteLine(string.Format("topUpTime {0} ", Reservoir.topUpTime.TotalMicroseconds));
            JWriteLine(string.Format("topUpTime {0} ", Reservoir.topUpTime.TotalMicroseconds));
#endif
#if VERBOSE
            var endTimeProcess = DateTime.UtcNow;
            var endCpuUsageProcess = Process.GetCurrentProcess().TotalProcessorTime; 
            var cpuUsedMsProcess = (endCpuUsageProcess - startCpuUsageProcess).TotalMilliseconds;
            var totalMsPassedProcess = (endTimeProcess - startTimeProcess).TotalMilliseconds; 
            var cpuUsageTotalProcess = cpuUsedMsProcess / (Environment.ProcessorCount * totalMsPassedProcess);  
            Console.WriteLine(string.Format("@@@@ cpuTotalUsageProcess {0}", cpuUsageTotalProcess * 100));
            Console.WriteLine(string.Format("@@@@ startCpuUsageProcess {0} endCpuUsageProcess {1} cpuUsedMsProcess {2}",
                startCpuUsageProcess.TotalMilliseconds,
                endCpuUsageProcess.TotalMilliseconds,
                cpuUsedMsProcess));
#endif
            // DurationSum is recorded per ListAndList Instance
            // sum DurationSums accross ListAndList instances to obtain totalDurationSum
            TimeSpan totalDurationSum = TimeSpan.Zero;
            for (int ii = 0; ii < SharedListsAndLists.ListAndLists.Count; ii++)
            {
                totalDurationSum += SharedListsAndLists.ListAndLists[ii].ThreadTimes.DurationSum;
            }

            string tellDuration = string.Format("{0} Lists TotalDuration {1} AverageDuration {2}",
                chainCount,
                totalDurationSum.TotalMicroseconds,
                totalDurationSum.TotalMicroseconds / chainCount);
            Console.WriteLine(tellDuration);
            JWriteLine(tellDuration);

            Actions.SetTrackCallEnabled(true);

          
            Console.WriteLine("End ParallelForEach");
            int longestStrongWeakElementsUsed = -1;
            int longestStrongWeakListsUsed = -1;
            int totalStrongWeakElementsUsed = 0;
            int totalStrongWeakListsUsed = 0;
            for (int ii = 0; ii < listAndLists.Count; ii++)
            {
                // JWriteLine(string.Format("listAndLists[{0}] UsedStrongWeakLists {1} UsedStrongWeakElements {2}",
                //     string.Format("{0}", ii).PadLeft(3),
                //     listAndLists[ii].UsedStrongWeakLists,
                //     listAndLists[ii].UsedStrongWeakElements));
                totalStrongWeakListsUsed += listAndLists[ii].UsedStrongWeakLists;
                if (listAndLists[ii].UsedStrongWeakLists > longestStrongWeakListsUsed)
                {
                    longestStrongWeakListsUsed = listAndLists[ii].UsedStrongWeakLists;
                }
                totalStrongWeakElementsUsed += listAndLists[ii].UsedStrongWeakElements;
                if (listAndLists[ii].UsedStrongWeakElements > longestStrongWeakElementsUsed)
                {
                    longestStrongWeakElementsUsed = listAndLists[ii].UsedStrongWeakElements;
                }
            }

            TimeSpan tsFindLongest = masterStopwatch.Elapsed;

#if VERBOSE
            JWriteLine(string.Format(
                "longestStrongWeakElementsUsed {0} longestStrongWeakListsUsed {1} totalStrongWeakElementsUsed {2} totalStrongWeakListsUsed {3}",
                longestStrongWeakElementsUsed, longestStrongWeakListsUsed, totalStrongWeakElementsUsed, totalStrongWeakListsUsed));
            JWriteLine(Reservoir.EncodeCounts());
            for (int jj = 0; jj < listAndLists.Count; jj++)
            {
                string tell = string.Format(
                    "listAndLists[{0}]" +
                    " Thread {1}" +
                    " _listStrongWeakLists.Count {2}" +
                    " _linkedlistStrongWeakListsInuse.Count {3}" +
                    " _linkedlistStrongWeakListsFree.Count {4}",
                    string.Format("{0}", jj).PadLeft(2),
                    Thread.CurrentThread.ManagedThreadId,
                    listAndLists[jj].ListStrongWeakLists.Count,
                    listAndLists[jj].LinkedlistStrongWeakListsInuse.Count,
                    listAndLists[jj].LinkedlistStrongWeakListsFree.Count);
                Console.WriteLine(tell);
                JWriteLine(tell);
            }
#endif

#if INVESTIGATE_SLOWNESS_THREADS

            sbIntervals.AppendLine(string.Format(">> Create BeginAtEndAtThread Started {0}", timerIterate.Elapsed.TotalMicroseconds));

            // Concatenate the BeginAt and EndAt Arrays

            List<BeginAtEndAtThread> beginAtEndAtThread = new List<BeginAtEndAtThread>();
            for (int ii = 0; ii < SharedListsAndLists.ListAndLists.Count; ii++)
            {
                ListAndList listAndList = SharedListsAndLists.ListAndLists[ii];
                JWriteLine(string.Format("listAndList {0} AtTimesUsed {1}", listAndList.ThreadId, listAndList.AtTimesUsed));

                for (int jj = 0; jj < listAndList.AtTimesUsed; jj++)
                {
                    beginAtEndAtThread.Add(new BeginAtEndAtThread(
                      listAndList.BeginAtTimes[jj],
                      listAndList.EndAtTimes[jj],
                      listAndList.ThreadId,
                      listAndList.BatchIds[jj]));
                }
                listAndList.AtTimesUsed = 0;
            }

            sbIntervals.AppendLine(string.Format(">> Create BeginAtEndAtThread Ended {0}", timerIterate.Elapsed.TotalMicroseconds));
            sbIntervals.AppendLine(string.Format(">> Sort BeginAtEndAtThread Started {0}", timerIterate.Elapsed.TotalMicroseconds));



            // order the list by start time
            List<BeginAtEndAtThread> beginAtEndAtThreadsorted = beginAtEndAtThread.OrderBy(o => o.BeginAt).ToList();

            sbIntervals.AppendLine(string.Format(">> Sort BeginAtEndAtThread Ended {0}", timerIterate.Elapsed.TotalMicroseconds));
            sbIntervals.AppendLine(string.Format(">> Display BeginAtEndAtThread Start {0}", timerIterate.Elapsed.TotalMicroseconds));
            for (int ii = 0; ii < beginAtEndAtThreadsorted.Count; ii++)
            {
                JWriteLine(string.Format("beginAtEndAtThreadsorted[{0}] {1} {2} {3} {4}",
                    string.Format("{0}", ii).PadLeft(4),
                    string.Format("{0}", beginAtEndAtThreadsorted[ii].ThreadId).PadLeft(2),
                    string.Format("{0}", beginAtEndAtThreadsorted[ii].BatchId).PadLeft(2),
                    string.Format("{0:###.0}", beginAtEndAtThreadsorted[ii].BeginAt.TotalMicroseconds).PadLeft(10),
                    string.Format("{0:###.0}", beginAtEndAtThreadsorted[ii].EndAt.TotalMicroseconds).PadLeft(10)));
            }
            sbIntervals.AppendLine(string.Format(">> Display BeginAtEndAtThread Ended {0}", timerIterate.Elapsed.TotalMicroseconds));
            sbIntervals.AppendLine(string.Format(">> CreateActivityPlot Start {0}", timerIterate.Elapsed.TotalMicroseconds));


            int plotsteps = (int)(tsEndParallelForEach.TotalMicroseconds + 9);
            plotsteps = plotsteps / 10;
            bool[][] bOnOff = new bool[4][];
            for (int ii = 0; ii < 4; ii++)
            {
                bOnOff[ii] = new bool[plotsteps];
            }
            for (int ii = 0; ii < 4; ii++)
            {
                for (int jj = 0; jj < plotsteps; jj++)
                {
                    bOnOff[ii][jj] = false;
                }
            }

            for (int ii = 0; ii < beginAtEndAtThreadsorted.Count; ii++)
            {
                int firstIndex = (int)(beginAtEndAtThreadsorted[ii].BeginAt.TotalMicroseconds + 9);
                firstIndex /= 10;
                int secondIndex = (int)(beginAtEndAtThreadsorted[ii].EndAt.TotalMicroseconds + 9);
                secondIndex /= 10;
                int column = -1;
                for (int jj = 0; jj < SharedListsAndLists.ListAndLists.Count; jj++)
                {
                    if (SharedListsAndLists.ListAndLists[jj].ThreadId == beginAtEndAtThreadsorted[ii].ThreadId)
                    {
                        column = jj;
                    }

                }
                if (column != -1)
                {
                    for (int jj = firstIndex; jj <= secondIndex; jj++)
                    {
                        if (jj < plotsteps)
                        {
                            bOnOff[column][jj] = true;
                        }
                        else
                        {
                        }
                    }
                }
            }
            sbIntervals.AppendLine(string.Format(">> CreateActivityPlot Ended {0}", timerIterate.Elapsed.TotalMicroseconds));
            sbIntervals.AppendLine(string.Format(">> DisplayActivityPlot Start {0}", timerIterate.Elapsed.TotalMicroseconds));


            JWriteLine("\nStart Activity Plot\n");

            int lowest = -1;
            int highest = -1;

            for (int ii = 0; ii < plotsteps; ii++)
            {
                if (bOnOff[0][ii] || bOnOff[1][ii] || bOnOff[2][ii] || bOnOff[3][ii])
                {
                    if (lowest == -1)
                    {
                        lowest = ii;
                    }
                    highest = ii;
                }

            }

            if (highest > plotsteps)
            {
                highest = plotsteps;
            }

            for (int ii = lowest; ii < highest; ii++)
            {

                JWriteLine(string.Format("At {0} {1}{2}{3}{4}",
                    string.Format("{0}", ii * 10).PadLeft(6),
                    bOnOff[0][ii] ? string.Format("{0}", SharedListsAndLists.ListAndLists[0].ThreadId) : " ",
                    bOnOff[1][ii] ? string.Format("{0}", SharedListsAndLists.ListAndLists[1].ThreadId) : " ",
                    bOnOff[2][ii] ? string.Format("{0}", SharedListsAndLists.ListAndLists[2].ThreadId) : " ",
                    bOnOff[3][ii] ? string.Format("{0}", SharedListsAndLists.ListAndLists[3].ThreadId) : " "));
            }
                
            JWriteLine("\nEndActivityPlot\n");
            sbIntervals.AppendLine(string.Format(">> DisplayActivityPlot Ended {0}", timerIterate.Elapsed.TotalMicroseconds));




#endif

#if REPORT_THREADS
            Dictionary<int, int> threadCounts = new Dictionary<int, int>();
            for (int ii = 0; ii < listAndLists.Count; ii++)
            {
                int theKey = listAndLists[ii].ThreadId;
                if (!threadCounts.ContainsKey(theKey))
                {
                    threadCounts.Add(theKey, 0);
                }
                threadCounts[theKey]++;
            }
            Dictionary<int, TimeSpan> threadBegins = new Dictionary<int, TimeSpan>();
            Dictionary<int, TimeSpan> threadEnds = new Dictionary<int, TimeSpan>();
            for (int ii = 0; ii < listAndLists.Count; ii++)
            {
                int theKey = listAndLists[ii].ThreadId;
                if (!threadBegins.ContainsKey(theKey))
                {
                    threadBegins.Add(theKey, listAndLists[ii].BeginAt);
                }
                else
                {
                    if (listAndLists[ii].BeginAt < threadBegins[theKey])
                    {
                        threadBegins[theKey] = listAndLists[ii].BeginAt;
                    }
                }
                if (!threadEnds.ContainsKey(theKey))
                {
                    threadEnds.Add(theKey, listAndLists[ii].EndAt);
                }
                else
                {
                    if (listAndLists[ii].EndAt > threadEnds[theKey])
                    {
                        threadEnds[theKey] = listAndLists[ii].EndAt;
                    }
                }
            }

            foreach (KeyValuePair<int, int> threadCount in threadCounts)
            {
                JWriteLineJournalOnly(string.Format("Thread {0} used for {1} StrongWeakLists Begin {2} End {3}",
                    string.Format("{0}", threadCount.Key).PadLeft(2),
                    string.Format("{0}", threadCount.Value).PadLeft(3),
                    string.Format("{0:###.0000}", threadBegins[threadCount.Key].TotalMilliseconds).PadLeft(8),
                    string.Format("{0:###.0000}", threadEnds[threadCount.Key].TotalMilliseconds).PadLeft(8)));
            }

#endif
#if REPORT_LIST_AND_LIST
            int maxEventCount = -1;

            // Order By Start Time
            List<ListAndList> sortedListAndLists = listAndLists.OrderBy(o => o.BeginAt.TotalMilliseconds).ToList();
            for (int ii = 0; ii < sortedListAndLists.Count; ii++)
            {
                ListAndList theListAndList = sortedListAndLists[ii];

                // Order By ListAndList Index
                //for (int ii = 0; ii < listAndLists.Count; ii++)
                //{
                //    ListAndList theListAndList = listAndLists[ii];
                double duration = theListAndList.EndAt.TotalMilliseconds - theListAndList.BeginAt.TotalMilliseconds;
                string durationString = string.Format("{0:###.000}", duration).PadLeft(7);
                JWriteLine(string.Format("ListAndList[{0}] thread {1} duration {2} start {3:###.0000} end {4:###.0000}",
                    string.Format("{0}", ii).PadLeft(3),
                    string.Format("{0}", theListAndList.ThreadId).PadLeft(2),
                    durationString,
                    theListAndList.BeginAt.TotalMilliseconds,
                    theListAndList.EndAt.TotalMilliseconds
                    ));
#if REPORT_EVENTS
            doReportEvents(theListAndList);
            JWriteLine(string.Format(" eventCount {0}", theListAndList.EventCount));
            if (listAndLists[ii].EventCount > maxEventCount)
            {
                maxEventCount = theListAndList.EventCount;
            }

 
#endif
            }
#if REPORT_EVENTS
            JWriteLine(String.Format("MaxEventCount {0}", maxEventCount));
#endif
#endif

            JWriteLine(string.Format("Parallel.ForEach duration {0} us", tsEndParallelForEach.TotalMicroseconds));
            Console.WriteLine(string.Format("Parallel.ForEach duration {0} us", tsEndParallelForEach.TotalMicroseconds));
            TimeSpan totalThreadProcessingTime = TimeSpan.Zero;
            for (int ii = 0; ii < SharedListsAndLists.ListAndLists.Count; ii++)
            {
                totalThreadProcessingTime += SharedListsAndLists.ListAndLists[ii].ThreadTimes.ThreadProcessingTime;
            }

#if VERBOSE
            string tellTotalThreadProcessingTime = string.Format("threadProcessingTime {0}", totalThreadProcessingTime.TotalMicroseconds);
            Console.WriteLine(tellTotalThreadProcessingTime);
            JWriteLine(tellTotalThreadProcessingTime); 

            JWriteLine(string.Format("Find Longest {0}", (tsFindLongest - tsEndParallelForEach).TotalMicroseconds));
            JWriteLine(string.Format("MaxFoundCells {0}", maxFoundCells));
#endif

            int maxStrongWeakCount = -1;
            int maxElementCount = -1;

#if VERBOSE
            for (int ii = 0; ii < listAndLists.Count; ii++)
            {
                string tell = string.Format(
                    "listAndLists[{0}]" +
                    " Thread {1}" +
                    " _listStrongWeakLists.Count {2}" +
                    " _linkedlistStrongWeakListsInuse.Count {3}" +
                    " _linkedlistStrongWeakListsFree.Count {4}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].ThreadId,
                    listAndLists[ii].ListStrongWeakLists.Count,
                    listAndLists[ii].LinkedlistStrongWeakListsInuse.Count,
                    listAndLists[ii].LinkedlistStrongWeakListsFree.Count);
                JWriteLine(tell);
                Console.WriteLine(tell);
            }
#endif
#if !LIST_AND_LIST_PER_STRONG_WEAK_LIST
            sbIntervals.AppendLine(string.Format(">> ClassifyThread Start {0}", timerIterate.Elapsed.TotalMicroseconds));

            // listAndLists[ii].LinkedlistStrongWeakListsInuse includes terminated chains
            for (int ii = 0; ii < SharedListsAndLists.ListAndLists.Count; ii++)
            {
                int unterminatedChains = 0;
                int terminatedChains = 0;
                // must  enumerate LinkedList<LinkedListNode<StrongWeakList>>
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListInuse = listAndLists[ii].LinkedlistStrongWeakListsInuse.GetEnumerator();
                while (enumeratorLinkedlistStrongWeakListInuse.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse.Current;
                    if (swl.Inuse)
                    {
                        unterminatedChains++;
                    }
                    else
                    {
                        terminatedChains++;
                    }
                }
#if VERBOSE
                JWriteLine(string.Format("listAndLists[{0}].LinkedlistStrongWeak Count {1} Terminated {2} Untermoined {3} Terminated+Unterminated {4}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].LinkedlistStrongWeakListsInuse.Count,
                    terminatedChains,
                    unterminatedChains,
                    terminatedChains + unterminatedChains));
                JWriteLine(string.Format("listAndLists[{0}].ListStrongWeakLists.Count {0}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].ListStrongWeakLists.Count));
#endif
            }
            sbIntervals.AppendLine(string.Format(">> ClassifyThread End {0}", timerIterate.Elapsed.TotalMicroseconds));

#endif

            sbIntervals.AppendLine(string.Format(">> Create NewStrongweakList Start {0}", timerIterate.Elapsed.TotalMicroseconds));


            TimeSpan tsStartCreateNewStrongWeakList = masterStopwatch.Elapsed;
            List<StrongWeakList> newStrongWeakList = new List<StrongWeakList>();
            string tellNewStrongListBefore =string.Format(
                "Thread {0} Before newStrongweakList Count {1} Capacity {2}",
                Thread.CurrentThread.ManagedThreadId,
                newStrongWeakList.Count,
                newStrongWeakList.Capacity);
            Console.WriteLine(tellNewStrongListBefore);
            JWriteLine(tellNewStrongListBefore);

            for (int ii = 0; ii < listAndLists.Count; ii++)
            {

                List<StrongWeakList> extendedStrongWeakList = listAndLists[ii].LinkedlistStrongWeakListsInuse.ToList();
                newChains += extendedStrongWeakList.Count;

                int elementCount = 0;
                for (int jj = 0; jj < extendedStrongWeakList.Count; jj++)
                {
                    elementCount += extendedStrongWeakList[jj].Count;
                }

                if (extendedStrongWeakList.Count > maxStrongWeakCount)
                {
                    maxStrongWeakCount = extendedStrongWeakList.Count;
                }

                if (elementCount > maxElementCount)
                {
                    maxElementCount = elementCount;
                }

                // Console.WriteLine(string.Format("ExtenedStrongWeakList[{0}] has {1} StrongWeakListInstances {2} Elements",
                //     ii,
                //     extendedStrongWeakList.Count,
                //     elementCount));

                int addedChains = 0;
                int skippedChains = 0;
                for (int jj = 0; jj < extendedStrongWeakList.Count; jj++)
                {
                    StrongWeakList testStrongWeakList = extendedStrongWeakList[jj];
                    // Only add Inuse chains
                    if (testStrongWeakList.Inuse)
                    {
                        addedChains++;
                        newStrongWeakList.Add(extendedStrongWeakList[jj]);
                    }
                    else
                    {
                        skippedChains++;
                    }
                }
                if (Nthreads == 1)
                {
                    JWriteLine(string.Format(
                        "newStrongWeakList.Count {0} extendedStrongWeakList.Count {1} Added {2} Skipped {3} Added+Skipped {4}",
                        newStrongWeakList.Count, extendedStrongWeakList.Count, addedChains, skippedChains, addedChains + skippedChains));

                }


                listAndLists[ii].LinkedlistStrongWeakListsInuse.Clear();
#if VERBOSE
                JWriteLine(string.Format("listAndLists[{0}].LinkedlistStrongWeakListsInuse.Clear() .Count {1}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].LinkedlistStrongWeakListsInuse.Count));
#endif
                listAndLists[ii].ListStrongWeakLists.Clear();
#if VERBOSE
                JWriteLine(string.Format("listAndLists[{0}].ListsStrongWeakLists.Clear() .Count {1}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].ListStrongWeakLists.Count));
                JWriteLine(string.Format("listAndLists[{0}].LinkedlistStrongWeakListsFree.Count {1}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].LinkedlistStrongWeakListsFree.Count));
                JWriteLine(string.Format("Enumerate listAndLists[{0}] LinkedlistStrongWeakListsFree to ListStrongWeakLists",
                    string.Format("{0}", ii).PadLeft(2)));
#endif
                // Assumption - the enumerator walks the LinkedList
                // if not, we need to recreate the free LinkedList
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListsFree = listAndLists[ii].LinkedlistStrongWeakListsFree.GetEnumerator();
                MainViewModel mvm = MainViewModel.MainViewModelInstance;
                int count1 = 0;
                while (enumeratorLinkedlistStrongWeakListsFree.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListsFree.Current;
#if SEE_ADD
                    JWriteLine(string.Format("Add linkedlistStrongWeakListInuse[{0}] {1} {2} to ListStrongWeakLists",
                        string.Format("{0}", count1++).PadLeft(4),
                        mvm.theActions.EncodeListOfStrongWeakElements(swl),
                        mvm.theActions.EncodeStrongWeakList(swl, theReservoir.CellLinkXs)));
#endif
                    listAndLists[ii].ListStrongWeakLists.Add(swl);

                }
#if VERBOSE
                string tell = string.Format(
                    "listAndLists[{0}]" +
                    " Thread {1}" +
                    " _listStrongWeakLists.Count {2}" +
                    " _linkedlistStrongWeakListsInuse.Count {3}" +
                    " _linkedlistStrongWeakListsFree.Count {4}",
                    string.Format("{0}", ii).PadLeft(2),
                    listAndLists[ii].ThreadId,
                    listAndLists[ii].ListStrongWeakLists.Count,
                    listAndLists[ii].LinkedlistStrongWeakListsInuse.Count,
                    listAndLists[ii].LinkedlistStrongWeakListsFree.Count);
                JWriteLine(tell);
                Console.WriteLine(tell);
#endif
            }

            sbIntervals.AppendLine(string.Format(">> Create NewStrongweakList End {0}", timerIterate.Elapsed.TotalMicroseconds));
            TimeSpan tsEndCreateNewStrongWeakList = masterStopwatch.Elapsed; 
            string tellNewStrongListAfter = string.Format(
                "Thread {0} After newStrongweakList Count {1} Capacity {2}",
                Thread.CurrentThread.ManagedThreadId,
                newStrongWeakList.Count,
                newStrongWeakList.Capacity);
            Console.WriteLine(tellNewStrongListAfter);
            JWriteLine(tellNewStrongListAfter);

            TimeSpan tsConcatenateChains = masterStopwatch.Elapsed;
            JWriteLine(string.Format("ConcatentateChains {0}", (tsConcatenateChains - tsFindLongest).TotalMilliseconds));
            JWriteLine(string.Format("\n**** newStrongWeakList {0} Start ****", newStrongWeakList.Count));
            JWriteLine("Remove call to ListBilevelChainsSorted");
            //ListBilevelChainsSorted(newStrongWeakList, cellLinkXs);
            JWriteLine("\n**** newStrongWeakList   End ****");
            JWriteLine(string.Format("{0} StrongWeakList in newStrongWeakList", newStrongWeakList.Count));
            JWriteLine(string.Format("{0} maxStrongWeakCount, {1} maxElementCount", maxStrongWeakCount, maxElementCount));


            // sb.AppendLine(string.Format("droppedChains {0} undroppedChains {1} newChains {2} newStrongWeakList.Count {3}",
            //     droppedChains, undroppedChains, newChains, newStrongWeakList.Count));
            fs.DroppedChains = droppedChains;
            fs.UndroppedChains = undroppedChains;

            sbIntervals.AppendLine(string.Format(">> ExtendStrongWeakList ended at {0}", timerIterate.Elapsed.TotalMicroseconds));
            JWrite(sbIntervals.ToString());
            masterStopwatch.Stop();
            return newStrongWeakList;
        }

        private void doReportEvents(ListAndList theListAndList)
        {
            // List<ParallelEvent> sortedEvents = theListAndList.Events.OrderBy(o => o.When.TotalMilliseconds).ToList();

            // for (int jj = 0; jj < theListAndList.Events.Count; jj++)
            // {
            //     JWriteLine(string.Format(" basic unsorted[{0}] {1} {2}",
            //         jj,
            //         theListAndList.Events[jj].When.TotalMilliseconds,
            //         theListAndList.Events[jj].Id));
            // }

            // for (int jj = 0; jj < sortedEvents.Count; jj++)
            // {
            //     JWriteLine(string.Format(" basic sorted[{0}] {1} {2}", jj, sortedEvents[jj].When.TotalMilliseconds, sortedEvents[jj].Id));
            // }

            // for (int jj = 0; jj < sortedEvents.Count; jj++)
            // {
            //     double duration1 = sortedEvents[jj].When.TotalMilliseconds - theListAndList.BeginAt.TotalMilliseconds;
            //     double duration2 = duration1;
            //     if (jj > 0)
            //     {
            //         duration2 = sortedEvents[jj].When.TotalMilliseconds - sortedEvents[jj - 1].When.TotalMilliseconds;
            //     }
            //     string mark = (duration2 > .5) ? "*" : " ";
            //     string duration1String = string.Format("{0:###.000}", duration1).PadLeft(7);
            //     string duration2String = string.Format("{0:###.000}", duration2).PadLeft(7);
            //     JWriteLine(string.Format(" {0} SORTED[{1}] Id {2} Elapsed {3} at {4}",
            //         mark,
            //         string.Format("{0}", jj).PadLeft(2),
            //         string.Format("{0}", theListAndList.Events[jj].Id).PadLeft(2),
            //         duration2String,
            //         duration1String));

            // }
            for (int jj = 0; jj < theListAndList.EventCount; jj++)
            {
                double duration1 = theListAndList.Events[jj].When.TotalMicroseconds - theListAndList.BeginAt.TotalMicroseconds;
                double duration2 = duration1;
                if (jj > 0)
                {
                    duration2 = theListAndList.Events[jj].When.TotalMicroseconds - theListAndList.Events[jj - 1].When.TotalMicroseconds;
                }
                string mark = (duration2 > .5) ? "*" : " ";
                string duration1String = string.Format("{0:######.000}", duration1).PadLeft(10);
                string duration2String = string.Format("{0:######.000}", duration2).PadLeft(10);
                string beginAtString = string.Format("{0:######.000}", theListAndList.BeginAt.TotalMicroseconds).PadLeft(10);
                string endAtString = string.Format("{0:######.000}", theListAndList.EndAt.TotalMicroseconds).PadLeft(10);
                JWriteLine(string.Format(" {0} event[{1}] Id {2} Elapsed {3} at {4} fom {5} to {6}",
                    mark,
                    string.Format("{0}", jj).PadLeft(3),
                    string.Format("{0}", theListAndList.Events[jj].Id).PadLeft(2),
                    duration2String,
                    duration1String,
                    beginAtString,
                    endAtString));

            }

        }

        // return a list of unique contradictions extracted from the current 
        // bilevelChains
        private List<Contradiction> ContradictionsFromBilevelChains()
        {
            TrackCall("ContradictionsFromBilevelChains");
            List<Contradiction> uniqueContradictions = new List<Contradiction>();
            HashSet<Contradiction> foundContradictions = new HashSet<Contradiction>();
            for (int ii = 0; ii < bilevelChains.Count; ii++)
            {
                List<Contradiction> listContradictions = bilevelChains[ii].Contradictions;
                for (int jj = 0; jj < listContradictions.Count; jj++)
                {
                    // have we seen this contradiction
                    if (!foundContradictions.Contains(listContradictions[jj]))
                    {
                        // no - add to uniqueContradicitons and foundContradictions
                        foundContradictions.Add(listContradictions[jj]);
                        uniqueContradictions.Add(listContradictions[jj]);
                    }
                }
            }
            return uniqueContradictions;
        }
        private void UpdateCellsFromUniqueContradictions(List<Contradiction> uniqueContradictions)
        {
            TrackCall("UpdateCellsFromUniqueContradictions");
            for (int ii = 0; ii < uniqueContradictions.Count; ii++)
            {
                Contradiction theContradiction = uniqueContradictions[ii];
                JWriteLine(string.Format("Contradiction[{0}] Cell {1} {2} Clear {3}",
                    ii,
                    theContradiction.CellIndex,
                    _cells[theContradiction.CellIndex].RowAndCol,
                    theContradiction.Value));

                _cells[theContradiction.CellIndex].Maybe[theContradiction.Value] = false;
            }
        }

        private List<StrongWeakList> FakeAddToCellLinkXChainVersion4(
                    List<StrongWeakList> preallocatedTempChains,
                    StrongWeakList toAdd)
        {
            for (int ii = 0; ii < 10; ii++)
            {
                preallocatedTempChains.Add(toAdd);
            }
            return preallocatedTempChains;
        }

        private List<StrongWeakList> FakeAddToCellLinkXChainVersion4_Version2(
            int depth,
            StrongWeakList cellLinkXChain,
            List<CellLinkX> cellLinkXs,
            bool bTestForBilevel,
            bool bRecurse,
            Stopwatch masterStopwatch,
            List<ParallelEvent> events,
            ref int eventCount,
            List<StrongWeakElement> preallocatedOriginalCandidates,
            List<StrongWeakList> preallocatedTempChains,
            List<StrongWeakElement> preallocatedCandidates1,
            List<int> preallocatedCellLinkXIndices,
            List<Contradiction> preallocatedContradictions,
            List<StrongWeakElement> preallocatedCandidates2,
#if MATCH_STATES_LIST
            List<StrongWeakType> preallocatedMatchStates,
#endif
#if !MATCH_STATES_LIST
            MatchStatesArray preallocatedMatchStates,
#endif
            Dictionary<int, List<YesNoValue>> preallocatedFoundCellsDictionary,
            List<StrongWeakElement> preallocatedStrongWeakElementsToConcatenate
#if !NO_LIST_YESNOVALUE
            ,
            ListAndList listAndList
#endif
            )
        {
            return preallocatedTempChains;
        }
    }
//#endif    
}
