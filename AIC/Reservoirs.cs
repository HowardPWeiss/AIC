#define USE_LINKED_LIST_SWL
//#define TRACK_CALL
//#define DO_ENUMERATE_INUSE
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    // reservoir to hold instances of ListAndList
    public partial class Actions
    {
        private static Reservoir theReservoir;
        private const int NListAndList = 2000;

        private class Reservoir
        {
            private List<CellLinkX> _cellLinkXs;

            private static List<ListAndList> _listListAndList;
            private static List<StrongWeakList> _listStrongWeakList;
#if USE_LINKED_LIST_SWL
            private static LinkedList<StrongWeakList>? _linkedlistStrongWeakListInuse;
            private static LinkedList<StrongWeakList>? _linkedlistStrongWeakListFree;
#endif
            private static int _iteration;
            public Reservoir(List<CellLinkX> cellLinkXs)
            {
#if TRACK_CALL
                TrackCall("Reservoir(List<CellLinkX> cellLinkXs)");
#endif                                
                theReservoir = this;
                Console.WriteLine(string.Format("Create reservoir"));
                _cellLinkXs = cellLinkXs;

                _listListAndList = new List<ListAndList>(NListAndList);

                _listStrongWeakList = new List<StrongWeakList>();
#if USE_LINKED_LIST_SWL
                _linkedlistStrongWeakListInuse = new LinkedList<StrongWeakList>();
                _linkedlistStrongWeakListFree = new LinkedList<StrongWeakList>();
#endif
                _iteration = -1;
#if USE_LINKED_LIST_SWL
                Console.WriteLine(string.Format(
                    "_listStrongWeakList.Count {0}" +
                    " _linkedlistStrongWeakListInuse.Count {1}" +
                    " _linkedlisttrongWeakFreeInuse.Count {2}",
                    _listStrongWeakList.Count,
                    _linkedlistStrongWeakListInuse.Count,
                    _linkedlistStrongWeakListFree.Count));
#endif
                DisplayStrongWeakListsAndQueues();
            }

            public static string EncodeCounts()
            {
                return string.Format(
                    "Reservoir _listStrongWeakList.Count {0}" +
                    " _linkedlistStrongWeakListInuse.Count {1}" +
                    " _linkedlisttrongWeakFreeInuse.Count {2}",
                    _listStrongWeakList.Count,
                    _linkedlistStrongWeakListInuse.Count,
                    _linkedlistStrongWeakListFree.Count);
            }

            private void DisplayStrongWeakListsAndQueues()
            {
#if TRACK_CALL
                TrackCall("DisplayStrongWeakListsAndQueues");
#endif
                MainViewModel mvm = MainViewModel.MainViewModelInstance;
#if USE_LINKED_LIST_SWL
                Console.WriteLine(string.Format(
                    "_listStrongWeakList.Count {0} _linkedlistStrongWeakListInuse.Count {1} _linkedlisttrongWeakFreeInuse.Count {1}",
                    _listStrongWeakList.Count, _linkedlistStrongWeakListInuse.Count, _linkedlistStrongWeakListFree.Count));
#endif
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListInuse = _linkedlistStrongWeakListInuse.GetEnumerator();

                int count1 = 0;
                while (enumeratorLinkedlistStrongWeakListInuse.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse.Current;
                    JWriteLine(string.Format("linkedlistStrongWeakListInuse[{0}] {1} {2}",
                    string.Format("{0}", count1++).PadLeft(4),
                    mvm.theActions.EncodeListOfStrongWeakElements(swl),
                    mvm.theActions.EncodeStrongWeakList(swl, _cellLinkXs)));
                }

                count1 = 0;
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListFree = _linkedlistStrongWeakListFree.GetEnumerator(); count = 0;
                while (enumeratorLinkedlistStrongWeakListFree.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListFree.Current;
                    JWriteLine(string.Format("linkedlistStrongWeakListFree[{0}] {1} {2}",
                    string.Format("{0}", count++).PadLeft(4),
                    mvm.theActions.EncodeListOfStrongWeakElements(swl),
                    mvm.theActions.EncodeStrongWeakList(swl, _cellLinkXs)));
                }
            }

            private void LogStrongWeakListsAndQueues()
            {
#if TRACK_CALL
                TrackCall("LogStrongWeakListsAndQueues");
#endif    
                JWriteLine("\n*** LogStrongWeakListsAndQueues Start ****");
                MainViewModel mvm = MainViewModel.MainViewModelInstance;
#if USE_LINKED_LIST_SWL
                JWriteLine(string.Format(
                    "_listStrongWeakList.Count {0} _linkedlistStrongWeakListInuse.Count {1} _linkedlisttrongWeakFreeInuse.Count {2}",
                    _listStrongWeakList.Count, _linkedlistStrongWeakListInuse.Count, _linkedlistStrongWeakListFree.Count));
#endif
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListInuse = _linkedlistStrongWeakListInuse.GetEnumerator();

                int count1 = 0;
                while (enumeratorLinkedlistStrongWeakListInuse.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse.Current;
                    JWriteLine(string.Format("linkedlistStrongWeakListInuse[{0}] {1} {2}",
                    string.Format("{0}", count1++).PadLeft(4),
                    mvm.theActions.EncodeListOfStrongWeakElements(swl),
                    mvm.theActions.EncodeStrongWeakList(swl, _cellLinkXs)));
                }

                count1 = 0;
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListFree = _linkedlistStrongWeakListFree.GetEnumerator(); count = 0;
                while (enumeratorLinkedlistStrongWeakListFree.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListFree.Current;
                    JWriteLine(string.Format("linkedlistStrongWeakListFree[{0}] {1} {2}",
                    string.Format("{0}", count++).PadLeft(4),
                    mvm.theActions.EncodeListOfStrongWeakElements(swl),
                    mvm.theActions.EncodeStrongWeakList(swl, _cellLinkXs)));
                }
                JWriteLine("*** LogStrongWeakListsAndQueues   End ****\n");
            }

            private void LogLinkedlistStrongWeakListInuse()
            {
#if TRACK_CALL
                TrackCall("LogLinkedlistStrongWeakListInuse");
#endif                                
                JWriteLine("\n*** LogLinkedlistStrongWeakListInuse Start ****");
                MainViewModel mvm = MainViewModel.MainViewModelInstance;
#if USE_LINKED_LIST_SWL
                JWriteLine(string.Format(
                    "Reservoir: _listStrongWeakList.Count {0} _linkedlistStrongWeakListInuse.Count {1} _linkedlistStrongWeakFree.Count {2}",
                    _listStrongWeakList.Count, _linkedlistStrongWeakListInuse.Count, _linkedlistStrongWeakListFree.Count));
                // Check that  _listStrongWeakList.Count = _linkedlistStrongWeakListInuse.Count + _linkedlistStrongWeakListFree.Count));
                JWriteLine(string.Format("Reservoir: _listStrongWeakList.Count {0} _linkedlistStrongWeakListInuse.Count + _linkedlistStrongWeakFree.Count {1}",
                    _listStrongWeakList.Count, _linkedlistStrongWeakListInuse.Count + _linkedlistStrongWeakListFree.Count));


#endif
#if DO_ENUMERATE_INUSE
                IEnumerator<StrongWeakList> enumeratorLinkedlistStrongWeakListInuse = _linkedlistStrongWeakListInuse.GetEnumerator();
                int count1 = 0;
                while (enumeratorLinkedlistStrongWeakListInuse.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse.Current;
                    JWriteLine(string.Format("linkedlistStrongWeakListInuse[{0}] {1} {2}",
                    string.Format("{0}", count1++).PadLeft(4),
                    mvm.theActions.EncodeListOfStrongWeakElements(swl),
                    mvm.theActions.EncodeStrongWeakList(swl, _cellLinkXs)));
                }
#endif                
                JWriteLine("*** LogLinkedlistStrongWeakListInuse   End ****\n");
            }

            // preserve StrongWeakLists for 1 generation since they are input to
            // ExtendStrongWeak list 

            public static void RefillReservoir(int iteration)
            {
#if TRACK_CALL
                TrackCall("Refillreservoir");
#endif

                // count allocated and unallocated lists
                int allocatedCount = 0;
                int unallocatedCount = 0;
                for (int ii = 0; ii < _listStrongWeakList.Count; ii++)
                {
                    if (_listStrongWeakList[ii].Allocated)
                    {
                        allocatedCount++;
                    }
                    else
                    {
                        unallocatedCount++;
                    }
                }
                Console.WriteLine("Currently do not recycle ListAndList objects so total is cumulative");
                Console.WriteLine(string.Format(
                    "Refill Reservoir iteration {0} - have {1} ListAndList instances {2} _listStrongWeakList.Count",
                    iteration,

                    SharedListsAndLists.ListAndLists.Count,
                                   
                    _listStrongWeakList.Count
                ));
                Console.WriteLine(string.Format("_listStrongWeakList.Count {0} allocatedCount {1} unallocatedCount {2} allocatedCount+unallocatedCount {3}",
                     _listStrongWeakList.Count, allocatedCount, unallocatedCount, allocatedCount + unallocatedCount));
                JWriteLine("Currently do not recycle ListAndList objects so total is cumulative");
                JWriteLine(string.Format(
                    "Refill Reservoir iteration {0} - have {1} ListAndList instances {2} _listStrongWeakList.Count",
                    iteration,
                    _listListAndList.Count,
                    _listStrongWeakList.Count
                    ));
                JWriteLine(string.Format("_listStrongWeakList.Count {0} allocatedCount {1} unallocatedCount {2} allocatedCount+unallocatedCount {3}",
                    _listStrongWeakList.Count, allocatedCount, unallocatedCount, allocatedCount + unallocatedCount));


#if SEE_LINKED_LISTS
                theReservoir.LogStrongWeakListsAndQueues();
#endif
                _iteration = iteration;

                MainViewModel mvm = MainViewModel.MainViewModelInstance;

#if !NOT_USE_ENUMERATOR_IN_REFIll
                int listsToKeep = 0;
                int listsToReturn = 0;
                int[] countByLength = new int[20];
                Array.Clear(countByLength);
                List<List<StrongWeakList>> listsByLength = new List<List<StrongWeakList>>();
                for (int ii = 0; ii < 20; ii++)
                {
                    listsByLength.Add(new List<StrongWeakList>());
                }

                for (int ii = 0; ii < _listStrongWeakList.Count; ii++)
                {
                    // the length of a list element is iteration + 1
                    StrongWeakList swl = _listStrongWeakList[ii];
                    int swlIteration = swl.Count;
                    countByLength[swlIteration]++;
                    // elimminate strong weak lists that are too short
                    // or are in not inuse (e.g. allocated by AddRoCellLinkXChain but 
                    // then terminated)
#if ENUMERATE_FOUND_TERMINATED_CHAINS                    
                    if ((swl.Count != 0) && !swl.Inuse)
                    {
                        JWriteLine(string.Format("Found Terminated Chain Inuse {0} {1} {2}",
                            string.Format("{0}", swl.Inuse).PadLeft(5),
                            mvm.theActions.EncodeListOfStrongWeakElements(swl),
                            mvm.theActions.EncodeStrongWeakList(swl, theReservoir.CellLinkXs)));
                    }
#endif                    
                    bool bReturn =
                        (swl.Allocated) && ((swlIteration < iteration + 1) || (!swl.Inuse));
                    listsByLength[swlIteration].Add(swl);
                    if (swl.Allocated)
                    {
                        if (bReturn)
                        {
                            listsToReturn++;
                        }
                        else
                        {
                            listsToKeep++;
                        }
                    }
#if ENUMERATE_LIST
                    if (swlIteration != 0)
                    {
                        JWriteLine(string.Format("NonZero[{0}] Return[{1}] Keep[{2}] listStrongWealList[{3}]" +
                            " swlIteration {4} iteration {5} return {6} {7} {8}",
                            string.Format("{0}", nonZeroCount++).PadLeft(4),
                            string.Format("{0}", listsToReturn - 1).PadLeft(4),
                            string.Format("{0}", listsToKeep - 1).PadLeft(4),
                            string.Format("{0}", ii).PadLeft(4),
                            string.Format("{0}", swlIteration).PadLeft(2),
                            string.Format("{0}", iteration).PadLeft(2),
                            string.Format("{0}", bReturn).PadLeft(5),
                            mvm.theActions.EncodeListOfStrongWeakElements(swl),
                            mvm.theActions.EncodeStrongWeakList(swl, theReservoir.CellLinkXs)));
                    }
#endif
                }
                Console.WriteLine(string.Format("ListsToKeep {0} ListsToReturn {1} ListsToKeep+ListsToReturn {2}",
                    listsToKeep, listsToReturn, listsToKeep + listsToReturn));
                JWriteLine(string.Format("ListsToKeep {0} ListsToReturn {1} ListsToKeep+ListsToReturn {2}",
                    listsToKeep, listsToReturn, listsToKeep + listsToReturn));

                StringBuilder sb = new StringBuilder();
                for (int ii = 0; ii < countByLength.Length; ii++)
                {
                    if (countByLength[ii] != 0)
                    {
                        sb.AppendLine(string.Format("countByLength[{0}] {1}",
                            string.Format("{0}", ii).PadLeft(2),
                            string.Format("{0}", countByLength[ii]).PadLeft(4)));
                    }
                }
                JWriteLine(sb.ToString());
                Console.WriteLine(sb.ToString());

                StringBuilder sb1 = new StringBuilder();
                for (int ii = 0; ii < countByLength.Length; ii++)
                {
                    if (listsByLength[ii].Count != 0)
                    {
                        sb1.AppendLine(string.Format("listByLength[{0}] {1}",
                            string.Format("{0}", ii).PadLeft(2),
                            string.Format("{0}", listsByLength[ii].Count).PadLeft(4)));
                    }
                }
                JWriteLine(sb1.ToString());
                Console.WriteLine(sb1.ToString());

                //MainViewModel mvm = MainViewModel.MainViewModelInstance;

                for (int ii = 0; ii < countByLength.Length; ii++)
                {
                    if ((ii != 0) && (listsByLength[ii].Count != 0))
                    {

                        int inuseCount = 0;
                        int notInuseCount = 0;
                        for (int jj = 0; jj < listsByLength[ii].Count; jj++)
                        {
                            if (listsByLength[ii][jj].Inuse)
                            {
                                inuseCount++;
                            }
                            else
                            {
                                notInuseCount++;
                            }
                        }
                        JWriteLine(string.Format("listsByLength[{0}] Count {1} Inuse {2} NotInuse {3} Inuse+NotInuse {4}",
                            string.Format("{0}", ii).PadLeft(2),
                            listsByLength.Count,
                            inuseCount,
                            notInuseCount,
                            inuseCount + notInuseCount)); ;
                    }
                }
                JWriteLine(sb1.ToString());
                Console.WriteLine(sb1.ToString());

                for (int ii = 0; ii < _listStrongWeakList.Count; ii++)
                {
                    // the length of a list element is iteration + 1
                    StrongWeakList swl = _listStrongWeakList[ii];
                    int swlIteration = swl.Count;
                    if (swl.Allocated && (swlIteration < iteration + 1))
                    {
                        Reservoir.ReturnStrongWeakListToReservoir(swl);
                    }
                }
#endif
#if NOT_USE_ENUMERATOR_IN_REFIll                 
                int listsToKeep = 0;
                int listsToReturn = 0;
                int nonZeroCount = 0;
                
                IEnumerator <StrongWeakList> enumeratorLinkedlistStrongWeakListInuse = _linkedlistStrongWeakListInuse.GetEnumerator();
                int count1 = 0;
                while (enumeratorLinkedlistStrongWeakListInuse.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse.Current;
                    int swlIteration = swl.Count;
                    bool bReturn = (swlIteration < iteration + 1);
                    if (bReturn)
                    {
                        listsToReturn++;

                    }
                    else
                    {
                        listsToKeep++;
                    }

                    if (swlIteration != 0)
                    {
                        JWriteLine(string.Format("NonZero[{0}] Return[{1}] Keep[{2}] listStrongWealList[{3}]" +
                            " swlIteration {4} iteration {5} return {6} {7} {8}",
                            string.Format("{0}", nonZeroCount++).PadLeft(4),
                            string.Format("{0}", listsToReturn - 1).PadLeft(4),
                            string.Format("{0}", listsToKeep - 1).PadLeft(4),
                            string.Format("{0}", count1++).PadLeft(4),
                            string.Format("{0}", swlIteration).PadLeft(2),
                            string.Format("{0}", iteration).PadLeft(2),
                            string.Format("{0}", bReturn).PadLeft(5),
                            mvm.theActions.EncodeListOfStrongWeakElements(swl),
                            mvm.theActions.EncodeStrongWeakList(swl, theReservoir.CellLinkXs)));
                    }
                }
                Console.WriteLine(string.Format("ListsToKeep {0} ListsToReturn {1}", listsToKeep, listsToReturn));
                JWriteLine(string.Format("ListsToKeep {0} ListsToReturn {1}", listsToKeep, listsToReturn));

                IEnumerator <StrongWeakList> enumeratorLinkedlistStrongWeakListInuse1 = _linkedlistStrongWeakListInuse.GetEnumerator();
                while (enumeratorLinkedlistStrongWeakListInuse1.MoveNext())
                {
                    StrongWeakList swl = enumeratorLinkedlistStrongWeakListInuse1.Current;
                    // the length of a list element is iteration + 1
                    int swlIteration = swl.Count;
                    if (swlIteration < iteration + 1)
                    {
                        Reservoir.ReturnStrongWeakListToReservoir(swl);
                    }
                }
#endif                
                theReservoir.LogLinkedlistStrongWeakListInuse();
            }

            public static ListAndList GetListAndList(int index, StrongWeakList oldStrongWeakList)
            {
#if TRACK_CALL
                TrackCall("GetListAndList");
#endif
                _listListAndList.Add(new ListAndList(index, oldStrongWeakList));
                ListAndList added = _listListAndList[_listListAndList.Count - 1];
                //Console.WriteLine(string.Format("GetListAndList {0} Add ListAndList", index));
                return added;
            }

            public int Iteration { get { return _iteration; } set { _iteration = value; } }

            public const int MinFreeListThreshold = 100;

            public static TimeSpan topUpTime;
            public static Stopwatch topUpStopwatch;
            public static void TopUpFreeLists(ListAndList listAndList)
            {
                if (listAndList.LinkedlistStrongWeakListsFree.Count < MinFreeListThreshold)
                {
                    topUpStopwatch.Start();
                    Console.WriteLine(string.Format(
                        "TopUp listAndList.LinkedlistStrongWeakListsFree.Count {0}",
                        listAndList.LinkedlistStrongWeakListsFree.Count));

                    lock (_reservoirlockObject)
                    {
                        topUpStopwatch.Start();
                        for (int ii = 0; ii < MinFreeListThreshold; ii++)
                        {
                            StrongWeakList added = GetStrongWeakListFromReservoir(
                                listAndList,
                                listAndList.Index,
                                StrongWeakType.Strong);

                            listAndList.ListStrongWeakLists.Add(added);
                            listAndList.LinkedlistStrongWeakListsFree.AddLast(added);
                        }
                        topUpStopwatch.Stop();
                        topUpTime += topUpStopwatch.Elapsed;

                    }
                }
            }
 
            private static readonly object _reservoirlockObject = new object(); // A dedicated object for locking


            public static StrongWeakList GetStrongWeakListFromReservoir(
                ListAndList listAndList,
                int index,
                StrongWeakType initialStrongWeakType)
            {
#if TRACK_CALL
                TrackCall("GetStrongWeakListFromReservoir");
#endif                                
#if USE_LINKED_LIST_SWL
                MainViewModel mvm = MainViewModel.MainViewModelInstance;
                // is the queue empty

                if (_linkedlistStrongWeakListFree.Count == 0)
                {
                    StrongWeakList? added = null;
                    // must lock listStrongWeakList when adding new StrongWeakLists
                    lock (_reservoirlockObject)
                    {
                        _listStrongWeakList.Add(new StrongWeakList(listAndList, index, initialStrongWeakType));
                        added = _listStrongWeakList[_listStrongWeakList.Count - 1];
                        _linkedlistStrongWeakListInuse.AddLast(added);
                    }
                    added.Inuse = false;        // guarantee that list is not inuse
                    added.Allocated = true;
                    LinkedListNode<StrongWeakList> theLinkedListNode = _linkedlistStrongWeakListInuse.Last;
                    added.theLinkedListNode = theLinkedListNode;

#if DO_ENUMERATE
                    JWriteLine(string.Format(
                        "GetStrongWeakListFromReservoir New" +
                        " _linkedlistStrongWeakListInuse.Count {0} SWL {1} {2}",
                        _linkedlistStrongWeakListInuse.Count,
                        mvm.theActions.EncodeListOfStrongWeakElements(added),
                        mvm.theActions.EncodeStrongWeakList(added, theReservoir.CellLinkXs)));
#endif                        
                    return added;
                }
                else
                {
                    LinkedListNode<StrongWeakList> theLinkedNode = _linkedlistStrongWeakListFree.First;
                    _linkedlistStrongWeakListFree.RemoveFirst();
                    _linkedlistStrongWeakListInuse.AddLast(theLinkedNode);
                    StrongWeakList oldStrongWeakList1 = theLinkedNode.Value;
#if DO_ENUMERATE                    
                    JWriteLine(string.Format(
                        "GetStrongweakListFromReservoir Reuse _listStrongWeakList.Count {0}" +
                        " _linkedlistStrongWeakListInuse.Count {1}" +
                        " _linkedlistStrongWeakListFree.Count {2}",
                        _listStrongWeakList.Count,
                        _linkedlistStrongWeakListInuse.Count,
                        _linkedlistStrongWeakListFree.Count));
#endif
                    StrongWeakList oldStrongWeakList = theLinkedNode.Value;
#endif
                    oldStrongWeakList.ResetStrongWeakList(listAndList, index, initialStrongWeakType);
                    oldStrongWeakList.Allocated = true;
                    //oldStrongWeakList.Clear();
                    return oldStrongWeakList;
                }
            }

            public static void ReturnStrongWeakListToReservoir(StrongWeakList strongWeakList)
            {
#if TRACK_CALL
                TrackCall("ReturnStrongWeakListToReservoir");
#endif                                
                // guarantee that any StrongWeakList in Free List has Count of 0
                strongWeakList.Clear();
                // mark list not in use
                strongWeakList.Inuse = false;
                strongWeakList.Allocated = false;
#if USE_LINKED_LIST

                // remove node from inuse
                try
                {
#if SPECIAL_CASE_FIRST_AND_LAST                    
                    if (strongWeakList.theLinkedListNode.Previous == null)
                    {
                        // Console.WriteLine("ReturnStrongWeakListToReservoir Remove First");
                        LinkedListNode<StrongWeakList> headNode = _linkedlistStrongWeakListInuse.First;
                        _linkedlistStrongWeakListInuse.RemoveFirst();
                        _linkedlistStrongWeakListFree.AddLast(headNode);
                    }
                    else if (strongWeakList.theLinkedListNode.Next == null)
                    {
                        // Console.WriteLine("ReturnStrongWeakListToReservoir Remove Last");
                        LinkedListNode<StrongWeakList> tailNode = _linkedlistStrongWeakListInuse.Last;
                        _linkedlistStrongWeakListInuse.RemoveLast();
                        _linkedlistStrongWeakListFree.AddLast(tailNode);
                    }
                    else
#endif
                    {
                        _linkedlistStrongWeakListInuse.Remove(strongWeakList.theLinkedListNode);
                        // add node to free
                        _linkedlistStrongWeakListFree.AddLast(strongWeakList.theLinkedListNode);
                    }
                }
                catch (Exception ex)
                {
#if SHOW_EXCEPTION_ON_CONSOLE                    
                    MainViewModel mvm = MainViewModel.MainViewModelInstance;
                    Console.WriteLine(string.Format("StrongWeakList {0} {1}",
                        mvm.theActions.EncodeListOfStrongWeakElements(strongWeakList),
                        mvm.theActions.EncodeStrongWeakList(strongWeakList, theReservoir.CellLinkXs)));
                    if (strongWeakList.theLinkedListNode.Previous != null)
                    {
                        Console.WriteLine(string.Format("theLinkedNode.Previous {0}", strongWeakList.theLinkedListNode.Previous));
                    }
                    if (strongWeakList.theLinkedListNode.Next != null)
                    {
                        Console.WriteLine(string.Format("theLinkedNode.Next {0}", strongWeakList.theLinkedListNode.Next));
                    }
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
#endif                    
                }

#if DO_ENUMERATE
                JWriteLine(string.Format(
                    "ReturnStrongWeakListToReservoir StrongWeakList ListSize {0}" +
                    " _linkedlistStrongWeakListInuse.Count {1}" +
                    " _linkedlistStrongWeakListFree.Count {1}",
                    _listStrongWeakList.Count,
                    _linkedlistStrongWeakListInuse.Count,
                    _linkedlistStrongWeakListFree.Count));
#endif
#endif
            }
            public List<CellLinkX> CellLinkXs { get { return _cellLinkXs; } }
        }

        private void ListBilevelChainsSorted(List<StrongWeakList> bilevelChains, List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("ListBilevelChainsSorted 2");
#endif
            //if (bDoTellEBC3)
            {
                JWriteLine(string.Format("\nListBilevelChainsSorted {0} Chains Start\n", bilevelChains.Count));
                List<IndexFirstCell> indexFirstCell = new List<IndexFirstCell>();

                // populate the indexFirstCell List from cellLinkX indices
                for (int ii = 0; ii < bilevelChains.Count; ii++)
                {
                    int cellIndex = FirstCellFromCellLinkX(cellLinkXs[bilevelChains[ii][0].Value]).Location;
                    indexFirstCell.Add(new IndexFirstCell(ii, cellIndex));
                }

                List<IndexFirstCell> indexFirstCellSorted = indexFirstCell.OrderBy(o => o.FirstCellIndex).ToList();
                
                for (int ii = 0; ii < bilevelChains.Count; ii++)
                {
                    int index = indexFirstCellSorted[ii].Index;
                    // we need a list of bilevel chains to compute the testKey
                    // List<int> tempChainOfChains = new List<int>();
                    // tempChainOfChains.Add(indexFirstCellSorted[ii].Index);
                    // string testKey = KeyForChainOfChains(tempChainOfChains, bilevelChains, cellLinkXs);
                    // bool bDisplayBilevelChains = IsKeyOfInterest(testKey);
                    // if (bDisplayBilevelChains)
                    // {
                    //     string prelude = string.Format("BilevelChain[{0}] ",
                    //         string.Format("{0}", index).PadLeft(3));

                    //     string postlude = string.Format("{0} {1} {2} {3}",
                    //         testKey,
                    //         Enum.GetName(typeof(StrongWeakType), bilevelChains[index].StrongWeak).PadLeft(6),
                    //         EncodeListOfStrongWeakElements(bilevelChains[index]),
                    //         EncodeStrongWeakList(bilevelChains[index], cellLinkXs));
                    //     JWriteLine(string.Format("{0}{1}", prelude, postlude));
                    {
                        string prelude = string.Format("sortedBilevelChain[{0}] ",
                            string.Format("{0}", ii).PadLeft(3));

                        string postlude = string.Format("{0} {1} {2} {3} {4} {5} {6}",
                            bilevelChains[ii].Count,
                            string.Format("{0}", ii).PadLeft(4),
                            string.Format("{0}", index).PadLeft(4),
                            string.Format("{0}", bilevelChains[ii].Inuse).PadLeft(5),
                            Enum.GetName(typeof(StrongWeakType), bilevelChains[index].StrongWeak).PadLeft(6),
                            EncodeListOfStrongWeakElements(bilevelChains[ii]),
                            EncodeStrongWeakList(bilevelChains[ii], cellLinkXs));
                        //JWriteLine(string.Format("{0}{1}", prelude, postlude));40 100 139  53
                        JWriteLine(string.Format("{0}", postlude));

                        if ((bilevelChains[ii].Count == 4) && (ii == 12))
                        {
                        }


                        if (IsContradictionInStrongWeakList(bilevelChains[ii]))
                        {
                            JWriteLine(string.Format("{0}{1}",
                                new string(' ', prelude.Length),
                                EncodeContradictions(bilevelChains[ii].Contradictions)));
                        }
                    }
                }
                JWriteLine("\nListBilevelChainsSorted End\n");
            }
        }
    }
}
