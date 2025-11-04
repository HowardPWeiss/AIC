using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{

    public partial class Actions
    {

        private class PerThreadArguments
        {
            private int _taskId;
            private BatchOfStrongWeakLists _batchOfStrongWeakLists;
            private int _parallelCount;
            private Stopwatch _masterStopwatch;
            private int _depth;
            private int _droppedChains;
            private int _undroppedChains;
            private int _chainCount;
            private long _totalThreadTime;
            private Actions _actions;
            private List<CellLinkX> _cellLinkXs;
            public PerThreadArguments()
            {
            }

            public PerThreadArguments(
                int taskId,
                BatchOfStrongWeakLists batchOfStrongWeakLists,
                int parallelCount,
                Stopwatch masterStopwatch,
                int depth,
                int droppedChains,
                int undroppedChains,
                int chainCount,
                long totalThreadTime,
                Actions actions,
                List<CellLinkX> cellLinkXs)
            {
                _taskId = taskId;
                _batchOfStrongWeakLists = batchOfStrongWeakLists;
                _parallelCount = parallelCount;
                _masterStopwatch = masterStopwatch;
                _depth = depth;
                _droppedChains = droppedChains;
                _undroppedChains = undroppedChains;
                _chainCount = chainCount;
                _totalThreadTime = totalThreadTime;
                _actions = actions;
                _cellLinkXs = cellLinkXs;
            }
            
             public PerThreadArguments(
                PerThreadArguments perThreadArguments
                         )
            {
                _taskId = perThreadArguments.TaskId;
                _batchOfStrongWeakLists = perThreadArguments.BatchOfStrongWeakLists;
                _parallelCount = perThreadArguments.ParallelCount;
                _masterStopwatch = perThreadArguments.MasterStopwatch;
                _depth = perThreadArguments.Depth;
                _droppedChains = perThreadArguments.DroppedChains;
                _undroppedChains = perThreadArguments.UndroppedChains;
                _chainCount = perThreadArguments.ChainCount; 
                _totalThreadTime = perThreadArguments.TotalThreadTime;
                _actions = perThreadArguments.Actions;
                _cellLinkXs = perThreadArguments.CellLinkXs;
            }
                   
            public int TaskId { get { return _taskId; } set { _taskId = value; } }
            public BatchOfStrongWeakLists BatchOfStrongWeakLists { get { return _batchOfStrongWeakLists; } set { _batchOfStrongWeakLists = value; } }
            public int ParallelCount { get { return _parallelCount; } set { _parallelCount = value; } }  
            public Stopwatch MasterStopwatch { get { return _masterStopwatch; } set { _masterStopwatch = value; } }
            public int Depth { get { return _depth; } set { _depth = value; }}
            public int DroppedChains { get { return _droppedChains; } set { _droppedChains = value; } }
            public int UndroppedChains { get { return _undroppedChains; } set { _undroppedChains = value; } }    
            public int ChainCount { get { return _chainCount; } set { _chainCount = value; } }   

            public long TotalThreadTime { get { return _totalThreadTime; } set { _totalThreadTime = value; } }    
            public Actions Actions { get { return _actions; } set { _actions = value; } } 
            public List<CellLinkX> CellLinkXs { get { return _cellLinkXs;} set { _cellLinkXs = value; } }
        }
        private static /*async Task*/ void DoParallel(
            PerThreadArguments perThreadArguments
        )
        {
#if RUSAGE            
            Thread.CurrentThread.Name = string.Format(
                "ThreadName {0} ManagedThreadId {1}",
                perThreadArguments.ParallelCount,
                Thread.CurrentThread.ManagedThreadId);
            string threadName = Thread.CurrentThread.Name;
            ThreadCpuMonitor.RUsage startUsage;
            ThreadCpuMonitor.RUsage endUsage;
            ThreadCpuMonitor.getrusage(ThreadCpuMonitor.RUSAGE_THREAD, out startUsage);
#endif            
            for (int ll = 0; ll < perThreadArguments.BatchOfStrongWeakLists.ListOfStrongWeakLists.Count; ll++)
            {
                StrongWeakList strongWeakList = perThreadArguments.BatchOfStrongWeakLists.ListOfStrongWeakLists[ll];

                // record time before assigning ListAndList instance
                TimeSpan localBeginAt = perThreadArguments.MasterStopwatch.Elapsed;

                ListAndList listAndList = SharedListsAndLists.GetListAndListForThread(Thread.CurrentThread.ManagedThreadId);
                // transfer BeingAt time to 
                listAndList.ThreadTimes.BeginAtTime = localBeginAt;
                //listAndList.ResetListAndList(strongWeakList);
                listAndList.ResetListAndList(strongWeakList);
                listAndList.ThreadTimes.SetupTime = perThreadArguments.MasterStopwatch.Elapsed;

                listAndList.BatchID = perThreadArguments.BatchOfStrongWeakLists.BatchId;
                // Console.WriteLine(string.Format("Process task {0} list {1}",
                //     Thread.CurrentThread.ManagedThreadId,
                //     listAndList.Index));
                listAndList.BeginAt = perThreadArguments.MasterStopwatch.Elapsed;
                listAndList.ThreadId = Thread.CurrentThread.ManagedThreadId;
                listAndList.StrongWeakList.ListAndList = listAndList;
                int eventCount = 0;


                listAndList.ThreadTimes.PreAddToCell = perThreadArguments.MasterStopwatch.Elapsed;
                TimeSpan callAt = perThreadArguments.MasterStopwatch.Elapsed;
                listAndList.ExtendedStrongWeakList = perThreadArguments.Actions.AddToCellLinkXChainVersion4(
                    perThreadArguments.Depth,
                    listAndList.StrongWeakList,
                    perThreadArguments.CellLinkXs,
                    false,
                    false,
                    perThreadArguments.MasterStopwatch,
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
                    ,
                    listAndList
                    );


                listAndList.ThreadTimes.PostAddToCell = perThreadArguments.MasterStopwatch.Elapsed;
                // recurse
                listAndList.EventCount = eventCount;
                TimeSpan doneAt = perThreadArguments.MasterStopwatch.Elapsed;
                TimeSpan duration = doneAt - callAt;
                // Console.WriteLine(string.Format("Thread {0} callAt {1} doneAt {2} Durati0on {3}",
                //     listAndList.ThreadId, callAt.TotalMilliseconds, doneAt.TotalMilliseconds, duration.TotalMilliseconds));



                // JWriteLine(string.Format("AddToCellLinkXChainVersion4[{0}] return {1} chains",
                //     ii, newTempXChains.Count));

                if (listAndList.ExtendedStrongWeakList.Count == 0)
                {
                    perThreadArguments.DroppedChains++;
                }
                else
                {
                    // JWriteLine(string.Format("AddToCellLinkXChainVersion2[{0}] return {1} chains",
                    //     ii, newTempXChains.Count));
                    perThreadArguments.UndroppedChains++;
                }
                listAndList.EndAt = perThreadArguments.MasterStopwatch.Elapsed;


                listAndList.ThreadTimes.ThreadProcessingTime += perThreadArguments.MasterStopwatch.Elapsed;
                listAndList.ThreadTimes.DurationSum += perThreadArguments.MasterStopwatch.Elapsed;
                perThreadArguments.ChainCount++;
            }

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

            perThreadArguments.TotalThreadTime += userTimeUs;
#endif            

        }
    }
}
