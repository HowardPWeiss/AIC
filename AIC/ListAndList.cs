//#define REPORT_EVENTS
//#define REPORT_EVENTS_2
//#define NOT_USE_RESERVOIR
// used to recycle ListAndList Objects
//#define USE_LINKED_LIST
// each ListAndList instance maintains a queue of StrongWeakLists for that instance
//#define USE_SWL_QUEUE
// each ListAndList instance maintains a linkedlist of StrongWeakLists for that instance
#define USE_SWL_LINKED_LIST
#define SHOW_EXCEPTION_ON_CONSOLE
//#define SEE_ALLOCATIONS
#define REPORT_ERRORS
//#define NEW_RATHER_THAN_CLEAR
#define INVESTIGATE_SLOWNESS_THREADS


using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Globalization;
using System.Dynamic;
using System.ComponentModel;


namespace Hello.Presentation
{
    public partial class Actions
    {

        public class ThreadTimers
        {
            TimeSpan _threadProcessingTime;
            TimeSpan _setupTime;
            TimeSpan _preAddToCell;
            TimeSpan _postAddToCell;
            TimeSpan _durationSum;
            TimeSpan _beginAtTime;
            TimeSpan _endAtTime;
            public ThreadTimers()
            {
                ZeroThreadTimers();
            }

            public void ZeroThreadTimers()
            {
                ThreadProcessingTime = TimeSpan.Zero;
                SetupTime = TimeSpan.Zero;
                PreAddToCell = TimeSpan.Zero;
                PostAddToCell = TimeSpan.Zero;
                DurationSum = TimeSpan.Zero;
                BeginAtTime = TimeSpan.Zero;
                EndAtTime = TimeSpan.Zero;
            } 

            public TimeSpan ThreadProcessingTime { get { return _threadProcessingTime;  } set { _threadProcessingTime = value; } }
            public TimeSpan SetupTime { get { return _setupTime; } set { _setupTime = value; } }
            public TimeSpan PreAddToCell { get { return _preAddToCell; } set { _preAddToCell = value; } }
            public TimeSpan PostAddToCell { get { return _postAddToCell; } set { _postAddToCell = value; } }
            public TimeSpan DurationSum { get { return _durationSum; } set { _durationSum = value; } }
            public TimeSpan BeginAtTime { get { return _beginAtTime; } set { _beginAtTime = value; } }
            public TimeSpan EndAtTime { get { return _endAtTime; } set { _endAtTime = value; } }
        }
        private class ParallelEvent
        {
            TimeSpan _when;
            int _id;
            public ParallelEvent(TimeSpan when, int id)
            {
                _when = when;
                _id = id;
            }
            public TimeSpan When { get { return _when; } set { _when = value; } }
            public int Id { get { return _id; } set { _id = value; } }

#if USE_LINKED_LIST
            public override bool Equals(Object obj)
            {
                bool ret = Equals(obj as ParallelEvent);
                return ret;
            }

            public bool Equals(ParallelEvent obj)
            {
                bool ret = obj != null;
                ret &= obj.When == this.When;
                ret &= obj.Id == this.Id;
                return ret;
            }

            public static bool operator ==(ParallelEvent parallelEvent1, ParallelEvent parallelEvent2)
            {
                return parallelEvent1.Equals(parallelEvent2);
            }

            public static bool operator !=(ParallelEvent parallelEvent1, ParallelEvent parallelEvent2)
            {
                return !parallelEvent1.Equals(parallelEvent2);
            }

            // no hashcode => cannot use Parallelevent as Index in Dictionary 
#endif            
        }

#if !MATCH_STATES_LIST
        private const int NStrongWeakTypes = 12;
        private class MatchStatesArray
        {
            StrongWeakType[] _strongWeakTypes; //= new StrongWeakTypes[NStrongWeakTypes];
            int _used;
            public MatchStatesArray()
            {
                _strongWeakTypes = new StrongWeakType[NStrongWeakTypes];
                _used = 0;
            }
            public StrongWeakType[] StrongWeakTypes { get { return _strongWeakTypes; } }
            public int Used { get { return _used; } set { _used = value; } }
        }
#endif        

#if QUEUE_ELEMENTS
        private const int NStrongWeakElements = 12; //100;
#endif        
        private const int NStrongWeakLists = 12; //100;
#if !NO_LIST_YESNOVALUE
        private const int NListYesNoValue = 12;
#endif
#if REPORT_ERRORS 
        private const int NEvents = 1000;
#endif
#if !REPORT_ERRORS
    private const int NEvents = 1;
#endif

        // for the purpose of Adding a ListAndList Object to a LinkedList<ListAndList>
        // create a LinkedListNode<ListAndList> as a member of the ListAndList
        // this is accessed as ListAndList.theLinkedListNode

        private const int NLists = 1000;
        private const int OriginalCapacity = 16;

        private class ListAndList
        {
            private string _threadName;
            private int _batchId;
#if INVESTIGATE_SLOWNESS_THREADS
            // For Each ListAndList record the begin and end times from the master lock
            // when the thread begins and the thread ends
            // allow up to NLists StrongWeakLists per ListAndList
            TimeSpan[] beginAtTimes = new TimeSpan[NLists];
            TimeSpan[] endAtTimes = new TimeSpan[NLists];
            int[] batchIds = new int[NLists];
            int atTimesUsed = 0;
#endif
            ThreadTimers _threadTimers = new ThreadTimers();

#if USE_LINKED_LIST
            private LinkedListNode<ListAndList> _linkedListNode;
#endif
            private StrongWeakList? _strongWeakList;
            private List<StrongWeakList> _extendedStrongWeakList; // = new List<StrongWeakList>();
#if USE_SWL_QUEUE
            private Queue<StrongWeakList> _queueStrongWeakLists; //=  new Queue<StrongWeakList>();
#endif
#if USE_SWL_LINKED_LIST
            private LinkedList<StrongWeakList> _linkedlistStrongWeakListsInuse; // = new LinkedList<StrongWeakList>();
            private LinkedList<StrongWeakList> _linkedlistStrongWeakListsFree; // = new LinkedList<StrongWeakList>();
#endif
            private List<StrongWeakList> _listStrongWeakLists; // = new List<StrongWeakList>();
#if QUEUE_ELEMENTS
            private List<StrongWeakElement> _listStrongWeakElements; // = new List<StrongWeakElement>();
            private Queue<StrongWeakElement> _queueStrongWeakElements; // =  new Queue<StrongWeakElement>();
#endif
#if !NO_LIST_YESNOVALUE
            public List<List<YesNoValue>> _listOfListOfYesNoValues;
            public Queue<List<YesNoValue>> _queueOfListOfYesNoValues;
#endif

#if !MATCH_STATES_LIST
            MatchStatesArray _matchStatesArray = new MatchStatesArray();
#endif


            // preallocate OriginalCandidates List
            // this prevents destruction of list when originalCandidates is reassigned
            private List<StrongWeakElement> _preallocatedOriginalCandidates = new List<StrongWeakElement>(OriginalCapacity);
            private List<StrongWeakElement> _preallocatedstrongWeakElementsToConcatentate = new List<StrongWeakElement>(OriginalCapacity);
            private List<StrongWeakList> _preallocatedTempChains = new List<StrongWeakList>(OriginalCapacity);
            private List<StrongWeakElement> _preallocatedCandidates1 = new List<StrongWeakElement>(OriginalCapacity);
            private List<int> _preallocatedCellLinkXIndices = new List<int>(OriginalCapacity);
            private List<Contradiction> _preallocatedContradictions = new List<Contradiction>(OriginalCapacity);
            private List<StrongWeakElement> _preallocatedCandidates2 = new List<StrongWeakElement>(OriginalCapacity);
            private Dictionary<int, List<YesNoValue>> _preallocatedFoundCellsDictionary = new Dictionary<int, List<YesNoValue>>(OriginalCapacity);
#if MATCH_STATES_LIST
            private List<StrongWeakType> _preallocatedMatchStates = new List<StrongWeakType>(OriginalCapacity);
#endif
            private int _index;
            private TimeSpan _beginAt;
            private TimeSpan _endAt;
            private int _threadId;
            private List<ParallelEvent> _events = new List<ParallelEvent>(NEvents);
            private int _eventCount;
#if QUEUE_ELEMENTS
            private int _minQueueStrongWeakElements;
#endif
#if USE_SWL_QUEUE
            private int _minQueueStrongWeakLists;
#endif
#if USE_SWL_LINKED_LIST
            private int _minLinkedlistStrongWeakLists;
#endif            
#if !NO_LIST_YESNOVALUE
            private int _minQueueOfListOfYesNoValues;
            private bool _inuse;
#endif
            public ListAndList()
            {
#if INVESTIGATE_SLOWNESS_THREADS
                // For Each ListAndList record the begin and end times from the master lock
                // when the thread begins and the thread ends
                // allow up to NLists StrongWeakLists per ListAndList
                TimeSpan[] beginAtTimes = new TimeSpan[NLists];
                TimeSpan[] endAtTimes = new TimeSpan[NLists];
                int atTimesUsed = 0;
#endif
#if USE_LINKED_LIST
                _linkedListNode = new LinkedListNode<ListAndList>(this);
#endif
                _extendedStrongWeakList = new List<StrongWeakList>();
                _listStrongWeakLists = new List<StrongWeakList>();
#if USE_SWL_QUEUE                
                _queueStrongWeakLists = new Queue<StrongWeakList>();
#endif
#if USE_SWL_LINKED_LIST
                _linkedlistStrongWeakListsInuse = new LinkedList<StrongWeakList>();
                _linkedlistStrongWeakListsFree = new LinkedList<StrongWeakList>();
#endif

#if QUEUE_ELEMENTS
                _listStrongWeakElements = new List<StrongWeakElement>();
                _queueStrongWeakElements = new Queue<StrongWeakElement>();
#endif
#if !NO_LIST_YESNOVALUE
                _listOfListOfYesNoValues = new List<List<YesNoValue>>();
                _queueOfListOfYesNoValues = new Queue<List<YesNoValue>>();
#endif
                InitializeListsAndQueues(
                    NStrongWeakLists
#if QUEUE_ELEMENTS
                    ,                    
                    NStrongWeakElements
#endif                    
#if !NO_LIST_YESNOVALUE
                    ,
                    NListYesNoValue
#endif
                );
            }
            public ListAndList(int index, StrongWeakList strongWeakList)
            {
#if USE_LINKED_LIST
                _linkedListNode = new LinkedListNode<ListAndList>(this);
#endif

                _extendedStrongWeakList = new List<StrongWeakList>();
                _listStrongWeakLists = new List<StrongWeakList>();
#if USE_SWL_QUEUE                
                _queueStrongWeakLists = new Queue<StrongWeakList>();
#endif
#if USE_SWL_LINKED_LIST
                _linkedlistStrongWeakListsInuse = new LinkedList<StrongWeakList>();
                _linkedlistStrongWeakListsFree = new LinkedList<StrongWeakList>();
#endif                
#if QUEUE_ELEMENTS
                _listStrongWeakElements = new List<StrongWeakElement>();
                _queueStrongWeakElements = new Queue<StrongWeakElement>();
#endif
#if !NO_LIST_YESNOVALUE
                _listOfListOfYesNoValues = new List<List<YesNoValue>>();
                _queueOfListOfYesNoValues = new Queue<List<YesNoValue>>();
#endif
                InitializeListAndList(index, strongWeakList);
                InitializeListsAndQueues(
                    NStrongWeakLists
#if QUEUE_ELEMENTS
                    ,                    
                    NStrongWeakElements
#endif                    
#if !NO_LIST_YESNOVALUE
                    ,
                    NListYesNoValue
#endif
                );

            }


            public void InitializeListAndList(int index, StrongWeakList strongWeakList)
            {
                _index = index;
                _strongWeakList = strongWeakList;
            }

            private void InitializeListsAndQueues(
                int numStrongWeakLists
#if QUEUE_ELEMENTS
                ,
                int numStrongWeakElements
#endif                
#if !NO_LIST_YESNOVALUE
                ,
                int numListOfYesNoValues
#endif
                )
            {

                for (int ii = 0; ii < NEvents; ii++)
                {
                    _events.Add(new ParallelEvent(TimeSpan.Zero, -1));
                }

#if QUEUE_ELEMENTS
                _minQueueStrongWeakElements = numStrongWeakElements;
#endif
#if USE_SWL_QUEUE              
                _minQueueStrongWeakLists = numStrongWeakLists;
#endif
#if USE_SWL_LINKED_LIST
                _minLinkedlistStrongWeakLists = numStrongWeakLists;
#endif                
#if !NO_LIST_YESNOVALUE
                _minQueueOfListOfYesNoValues = numListOfYesNoValues;
#endif
#if QUEUE_ELEMENTS
                for (int ii = 0; ii < numStrongWeakElements; ii++)
                {
                    StrongWeakElement swe = new StrongWeakElement(ii, -1, StrongWeakType.Strong);
                    _listStrongWeakElements.Add(swe);
                    _queueStrongWeakElements.Enqueue(swe);_listStrongWeakLists.Add
                }
#endif                

                for (int ii = 0; ii < numStrongWeakLists; ii++)
                {
#if NOT_USE_RESERVOIR
                    StrongWeakList swl = new StrongWeakList(this, ii, StrongWeakType.Strong);
#endif
#if !NOT_USE_RESERVOIR
                    StrongWeakList swl = Reservoir.GetStrongWeakListFromReservoir(this, ii, StrongWeakType.Strong);
#endif
                    swl.Capacity = 10;
                    _listStrongWeakLists.Add(swl);
#if USE_SWL_QUEUE
                    // enqueue swl (at end of queue)                  
                    _queueStrongWeakLists.Enqueue(swl);
#endif
#if USE_SWL_LINKED_LIST
                    // add swl to end of LinkedList and remember associated LinkedListNode<StrongWeakList>
                    _linkedlistStrongWeakListsFree.AddLast(swl);
                    LinkedListNode<StrongWeakList> theListAndListNode = _linkedlistStrongWeakListsFree.Last;
                    swl.theLinkedListAndListNode = theListAndListNode;
#endif                    
                }

#if !NO_LIST_YESNOVALUE
                for (int ii = 0; ii < 2 * numListOfYesNoValues; ii++)
                {
                    List<YesNoValue> lynv = new List<YesNoValue>();
                    _listOfListOfYesNoValues.Add(lynv);
                    _queueOfListOfYesNoValues.Enqueue(lynv);
                }
#endif
                _inuse = false;
            }

            private void InitializeListOfYesNoValues()
            {

            }



            public void ResetListAndList(StrongWeakList strongWeakList)
            {
                int neededFreeLists = Reservoir.MinFreeListThreshold - _linkedlistStrongWeakListsFree.Count;
                _strongWeakList = strongWeakList;
#if SEE_ALLOCATIONS
                string tell = string.Format(
                    "Thread {0}" +
                    " _listStrongWeakLists.Count {1}" +
                    " _linkedlistStrongWeakListsInuse.Count {2}" +
                    " _linkedlistStrongWeakListsFree.Count {3}" +
                    " neededFreeLists {4}",
                    Thread.CurrentThread.ManagedThreadId,
                    _listStrongWeakLists.Count,
                    _linkedlistStrongWeakListsInuse.Count,
                    _linkedlistStrongWeakListsFree.Count,
                    neededFreeLists);
                Console.WriteLine(tell);
                if (Nthreads == 1)
                {
                    JWriteLine(tell);
                }
#endif                

                if (neededFreeLists > 0)
                {
                    Reservoir.TopUpFreeLists(this);
                }

#if SEE_ALLOCATIONS
                string tell1 = string.Format(
                    "Thread {0}" +
                    " _listStrongWeakLists.Count {1}" +
                    " _linkedlistStrongWeakListsInuse.Count {2}" +
                    " _linkedlistStrongWeakListsFree.Count {3}",
                    Thread.CurrentThread.ManagedThreadId,
                    _listStrongWeakLists.Count,
                    _linkedlistStrongWeakListsInuse.Count,
                    _linkedlistStrongWeakListsFree.Count);
                Console.WriteLine(tell1);
                if (Nthreads == 1)
                {   
                    JWriteLine(tell1);
                }
#endif                


                ResetListsAndQueues(theReservoir.Iteration);

            }

            public void ResetListsAndQueues(int iteration)
            {
#if QUEUE_ELEMENTS
                _minQueueStrongWeakElements = NStrongWeakElements;
#endif
#if USE_SWL_QUEUE               
                _minQueueStrongWeakLists = NStrongWeakLists;
#endif
#if USE_SWL_LINKED_LIST
                _minLinkedlistStrongWeakLists = NStrongWeakLists;
#endif             
#if !NO_LIST_YESNOVALUE
                _minQueueOfListOfYesNoValues = NListYesNoValue;
#endif
#if !NO_LIST_YESNOVALUE
                _queueOfListOfYesNoValues.Clear();
                for (int ii = 0; ii < _listOfListOfYesNoValues.Count; ii++)
                {
                    List<YesNoValue> lynv = _listOfListOfYesNoValues[ii];
                    _queueOfListOfYesNoValues.Enqueue(lynv);
                }
#endif

#if NEW_RATHER_THAN_CLEAR
                _preallocatedOriginalCandidates = new List<StrongWeakElement>();
                _preallocatedTempChains = new List<StrongWeakList>();
                _preallocatedCandidates1 = new List<StrongWeakElement>();
                _preallocatedCellLinkXIndices = new List<int>();
                _preallocatedContradictions = new List<Contradiction>();
                _preallocatedCandidates2 = new List<StrongWeakElement>();
                _preallocatedFoundCellsDictionary = new Dictionary<int, List<YesNoValue>>();
                _preallocatedStrongWeakElementsToConcatentate = new List<StrongWeakElement>();
#if MATCH_STATES_LIST
                _preallocatedMatchStates = new List<StrongWeakType>();
#endif
#endif
#if !NEW_RATHER_THAN_CLEAR
                _preallocatedOriginalCandidates.Clear();
                _preallocatedTempChains.Clear();
                _preallocatedCandidates1.Clear();
                _preallocatedCellLinkXIndices.Clear();
                _preallocatedContradictions.Clear();
                _preallocatedCandidates2.Clear();
                _preallocatedFoundCellsDictionary.Clear();
                _preallocatedstrongWeakElementsToConcatentate.Clear();
#if MATCH_STATES_LIST
                _preallocatedMatchStates.Clear();
#endif
#endif

                _inuse = false;
            }
            public bool Inuse { get { return _inuse; } set { _inuse = value; } }
            public StrongWeakList StrongWeakList { get { return _strongWeakList; } set { _strongWeakList = value; } }
            public List<StrongWeakList> ExtendedStrongWeakList
            {
                get { return _extendedStrongWeakList; }
                set { _extendedStrongWeakList = value; }
            }
            public int Index { get { return _index; } }
            public TimeSpan BeginAt { get { return _beginAt; } set { _beginAt = value; } }
            public TimeSpan EndAt { get { return _endAt; } set { _endAt = value; } }
            public int ThreadId { get { return _threadId; } set { _threadId = value; } }

#if QUEUE_ELEMENTS
            public StrongWeakElement GetStrongWeakElement()
            {
                StrongWeakElement swe = _queueStrongWeakElements.Dequeue();
                if (_queueStrongWeakElements.Count < _minQueueStrongWeakElements)
                {
                    _minQueueStrongWeakElements = _queueStrongWeakElements.Count;
                }
                swe.Allocated = true;
                return swe;
            }
#endif            

            public StrongWeakList GetStrongWeakList()
            {
#if USE_SWL_QUEUE                
                StrongWeakList swl = _queueStrongWeakLists.Dequeue();
                if (_queueStrongWeakLists.Count < _minQueueStrongWeakLists)
                {
                    _minQueueStrongWeakLists = _queueStrongWeakLists.Count;
                }
#endif
#if USE_SWL_LINKED_LIST
                //  move StrongWeakList from Free list to Inuse List   
                LinkedListNode<StrongWeakList> theLinkedListAndListNode = _linkedlistStrongWeakListsFree.First;
                _linkedlistStrongWeakListsFree.RemoveFirst();
                _linkedlistStrongWeakListsInuse.AddLast(theLinkedListAndListNode);
                StrongWeakList swl = theLinkedListAndListNode.Value;
                swl.AllocatedListAndList = true;
#endif                            
                swl.Allocated = true;
                return swl;
            }
            public StrongWeakList GetStrongWeakList(StrongWeakType initialType)
            {
#if USE_SWL_QUEUE                
                StrongWeakList swl = _queueStrongWeakLists.Dequeue();
                if (_queueStrongWeakLists.Count < _minQueueStrongWeakLists)
                {
                    _minQueueStrongWeakLists = _queueStrongWeakLists.Count;
                }
#endif
#if USE_SWL_LINKED_LIST
                //  move StrongWeakList from Free list to Inuse List   
                LinkedListNode<StrongWeakList> theLinkedNode = _linkedlistStrongWeakListsFree.First;
                _linkedlistStrongWeakListsFree.RemoveFirst();
                _linkedlistStrongWeakListsInuse.AddLast(theLinkedNode);
                StrongWeakList swl = theLinkedNode.Value;
                swl.AllocatedListAndList = true;
#endif
                swl.StrongWeak = initialType;
                return swl;
            }


            public void ReturnStrongWeakList(StrongWeakList swl)
            {
                // reset the list
                // return all elements
                // clear the list
                // reset the original type
#if QUEUE_ELEMENTS                
                for (int ii = 0; ii < swl.Count; ii++)
                {
                    ReturnStrongWeakElement(swl[ii]);
                }
#endif                
                swl.Clear();
                StrongWeakList.StrongWeak = StrongWeakType.Strong;
                swl.Allocated = false;
#if USE_SWL_QUEUE
                _queueStrongWeakLists.Enqueue(swl);
#endif
#if USE_LINKED_LIST
                // remove node from inuse
                try
                {
#if SPECIAL_CASE_FIRST_AND_LAST
                    if (swl.theLinkedListAndListNode.Previous == null)
                    {
                        // Console.WriteLine("ReturnStrongWeakListToReservoir Remove First");
                        LinkedListNode<StrongWeakList> headNode = _linkedlistStrongWeakListsInuse.First;
                        _linkedlistStrongWeakListInuse.RemoveFirst();
                        _linkedlistStrongWeakListFree.AddLast(headNode);
                    }
                    else if (swl.theLinkedListAndListNode.Next == null)
                    {
                        // Console.WriteLine("ReturnStrongWeakListToReservoir Remove Last");
                        LinkedListNode<StrongWeakList> tailNode = _linkedlistStrongWeakListInuse.Last;
                        _linkedlistStrongWeakListInuse.RemoveLast();
                        _linkedlistStrongWeakListFree.AddLast(tailNode);
                    }
                    else
#endif                    
                    {
                        _linkedlistStrongWeakListInuse.Remove(strongWeakList.theLinkedListAndListNode);
                        // add node to free
                        _linkedlistStrongWeakListFree.AddLast(strongWeakList.theLinkedListAndListNode);
                    }
                }
                catch (Exception ex)
                {
#if SHOW_EXCEPTION_ON_CONSOLE                    
                    MainViewModel mvm = MainViewModel.MainViewModelInstance;
                    Console.WriteLine(string.Format("StrongWeakList {0} {1}",
                        mvm.theActions.EncodeListOfStrongWeakElements(strongWeakList),
                        mvm.theActions.EncodeStrongWeakList(strongWeakList, theReservoir.CellLinkXs)));
                    if (strongWeakList.theLinkedListAndListNode.Previous != null)
                    {
                        Console.WriteLine(string.Format("theLinkedNode.Previous {0}", strongWeakList.theLinkedListAndNode.Previous));
                    }
                    if (strongWeakList.theLinkedListAndListNode.Next != null)
                    {
                        Console.WriteLine(string.Format("theLinkedNode.Next {0}", strongWeakList.theLinkedListAndListNode.Next));
                    }
                    Console.WriteLine(ex.Message);
                    Console.WriteLine(ex.StackTrace);
#endif                    
                }
#endif                
            }


            public StrongWeakElement GetStrongWeakElement(int value, StrongWeakType strongWeak)
            {
#if !QUEUE_ELEMENTS
                return GetStrongWeakElementFromDictionary(value, strongWeak);
            }
#endif
#if QUEUE_ELEMENTS
                Console.WriteLine(string.Format(
                    "GetStrongWeakElement Start listAndList[{0}] listListsCount {1} queueListsCount {2} listElementsCount {3} queueElementsCount {4} {5} matchStatesCount {6}",
                    string.Format("{0}", this.Index).PadLeft(3),
                    this.ListListsCount,
                    this.QueueListsCount,
                    this.ListElementsCount,
                    this.QueueElementsCount,
                    _queueStrongWeakElements.Count,
                    this.MatchStatesCount));

                //StrongWeakElement swe = _queueStrongWeakElements.Dequeue();
                StrongWeakElement? swe = null;
                try
                {
                    swe = _queueStrongWeakElements.Dequeue();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(string.Format(
                        "GetStrongWeakElement Exception listAndList[{0}] listListsCount {1} queueListsCount {2} listElementsCount {3} queueElementsCount {4} {5} matchStatesCount {6}",
                        string.Format("{0}", this.Index).PadLeft(3),
                        this.ListListsCount,
                        this.QueueListsCount,
                        this.ListElementsCount,
                        this.QueueElementsCount,
                        _queueStrongWeakElements.Count,
                        this.MatchStatesCount));
                }
                if (_queueStrongWeakElements.Count < _minQueueStrongWeakElements)
                {
                    _minQueueStrongWeakElements = _queueStrongWeakElements.Count;
                }

                if (swe is null)
                {
                }
                swe.Value = value;
                swe.StrongWeak = strongWeak;
                swe.Allocated = true;
                Console.WriteLine(string.Format(
                    "GetStrongWeakElement   End listAndList[{0}] listListsCount {1} queueListsCount {2} listElementsCount {3} queueElementsCount {4} {5} matchStatesCount {6}",
                    string.Format("{0}", this.Index).PadLeft(3),
                    this.ListListsCount,
                    this.QueueListsCount,
                    this.ListElementsCount,
                    this.QueueElementsCount,
                    _queueStrongWeakElements.Count,
                    this.MatchStatesCount));
               

                return swe;
            }

            public void ReturnStrongWeakElement(StrongWeakElement swe)
            {
                swe.Value = -1;
                swe.StrongWeak = StrongWeakType.Strong;
                swe.Inuse = false;
                _queueStrongWeakElements.Enqueue(swe);
            }
#endif

#if !NO_LIST_YESNOVALUE
            public List<YesNoValue> GetListOfYesNoValue()
            {
                List<YesNoValue> lynv = _queueOfListOfYesNoValues.Dequeue();
                if (_queueOfListOfYesNoValues.Count < _minQueueOfListOfYesNoValues)
                {
                    _minQueueOfListOfYesNoValues = _queueOfListOfYesNoValues.Count;
                }
                //swt.Inuse = true;
                return lynv;
            }
            public void ReturnStrongWeakType(List<YesNoValue> lynv)
            {
                _queueOfListOfYesNoValues.Enqueue(lynv);
            }
#endif
            public List<ParallelEvent> Events { get { return _events; } set { _events = value; } }
            public int EventCount { get { return _eventCount; } set { _eventCount = value; } }
#if USE_SWL_QUEUE
            public int UsedStrongWeakLists { get { return _listStrongWeakLists.Count - _minQueueStrongWeakLists; } }
#endif
#if USE_SWL_LINKED_LIST
            public int UsedStrongWeakLists { get { return _listStrongWeakLists.Count - _minLinkedlistStrongWeakLists; } }
#endif            

#if !QUEUE_ELEMENTS
            public int UsedStrongWeakElements { get { return -1; } }
#endif 
#if QUEUE_ELEMENTS
            public int UsedStrongWeakElements { get { return _listStrongWeakElements.Count - _minQueueStrongWeakElements; } }
#endif            
#if !NO_LIST_YESNOVALUE
            public int UsedListOfYesNoValues { get { return _listOfListOfYesNoValues.Count - _minQueueOfListOfYesNoValues; } }
#endif
            // preallocate Lists to avoid new
            public List<StrongWeakElement> PreallocatedOriginalCandidates { get { return _preallocatedOriginalCandidates; } }
            public List<StrongWeakElement> PreallocatedStrongWeakElementsToConcatenate { get { return _preallocatedstrongWeakElementsToConcatentate; } }
            public List<StrongWeakList> PreallocatedTempChains { get { return _preallocatedTempChains; } }
            public List<StrongWeakElement> PreallocatedCandidates1 { get { return _preallocatedCandidates1; } }
            public List<int> PreallocatedCellLinkXIndices { get { return _preallocatedCellLinkXIndices; } }
            public List<Contradiction> PreallocatedContradictions { get { return _preallocatedContradictions; } }
            public List<StrongWeakElement> PreallocatedCandidates2 { get { return _preallocatedCandidates2; } }

            public Dictionary<int, List<YesNoValue>> PreallocatedFoundCellsDictionary { get { return _preallocatedFoundCellsDictionary; } }
#if MATCH_STATES_LIST
            public List<StrongWeakType> PreallocatedMatchStates { get { return _preallocatedMatchStates; } }
#endif
#if !MATCH_STATES_LIST
            public MatchStatesArray PreallocatedMatchStates { get { return _matchStatesArray; } }
#endif
            public int ListListsCount { get { return _listStrongWeakLists.Count; } }
#if USE_SWL_QUEUE
            public int QueueListsCount { get { return _queueStrongWeakLists.Count; } }
#endif            
#if !QUEUE_ELEMENTS
            public int ListElementsCount { get { return -1; } }
            public int QueueElementsCount { get { return -1; } }
#endif
#if QUEUE_ELEMENTS
            public int ListElementsCount { get { return _listStrongWeakElements.Count; } }
            public int QueueElementsCount { get { return _queueStrongWeakElements.Count; } }  
#endif

            public int MatchStatesCount { get { return _matchStatesArray.Used; } set { _matchStatesArray.Used = 0; } }
#if USE_LINKED_LIST
            public LinkedListNode<ListAndList> theLinkedListAndListNode { get { return _linkedListAndListNode; } set { _linkedListAndListNode = value; } }
#endif
            public LinkedList<StrongWeakList> LinkedlistStrongWeakListsInuse { get { return _linkedlistStrongWeakListsInuse; } }
            public LinkedList<StrongWeakList> LinkedlistStrongWeakListsFree { get { return _linkedlistStrongWeakListsFree; } }
            public List<StrongWeakList> ListStrongWeakLists { get { return _listStrongWeakLists; } }
            public int AtTimesUsed { get { return atTimesUsed; } set { atTimesUsed = value; } }
            public ThreadTimers ThreadTimes { get { return _threadTimers; } }

            // declare public arrays of TimeSpan instances to record Begin and End Times for each thread
            public TimeSpan[] BeginAtTimes { get { return beginAtTimes; } }
            public TimeSpan[] EndAtTimes { get { return endAtTimes; } }
            public int[] BatchIds { get { return batchIds; }}
            public int BatchID { get { return _batchId; } set { _batchId = value; } }            
            public string ThreadName { get { return _threadName; } set { _threadName = value; } }           
        }

        private static void RecordEvent(ListAndList listAndList, TimeSpan when, int eventCode, ref int eventCount)
        {
#if REPORT_EVENTS || REPORT_EVENTS_2 
            try
            {
                listAndList.Events[eventCount].When = when;
                listAndList.Events[eventCount++].Id = eventCode;
            }
            catch (Exception ex)
            {
            }
#endif
        }
    }
}
