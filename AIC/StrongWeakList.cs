#define USE_LINKED_LIST
#define USE_SWL_LINKED_LIST
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
                
        private enum StrongWeakType
        {
            Strong = 0,
            Weak = 1
        }
        

#if !QUEUE_ELEMENTS
        // Each StrongWeakElement has two important properties
        // the link to a CellLinkX instance
        // a StrongWeakTYpe
        // the number of CellLinkX instance is determined.  CellLinkX entries
        // are created from the gameboard and stord in a List<CellLinkX> referred to
        // as cellLinkXs.
        // there are two possible states for StrongWeakTYpe - strong and weak
        // hence, there are at most 2 * cellLinkX.Count possible strong
        // rather than create StrongWeakElements on the fly, it is better to
        // create all possible StrongWeakElements once we have the cellLinks List
        // this is a dictionary where the the key is
        //   2 * cellLinkX List index + StrongWeakTYpe expressed as an integer (0 or 1)
        // Once the elements are created, we can simply request the appropriate StrongWeakElement
        // by calculating its index from the important properties of the StrongWeakElement
        // hence, it is the count of
        private static Dictionary<int, StrongWeakElement>? elementDictionary;
        private static void PopulateElementDictionary(List<CellLinkX> cellLinkXs)
        {
            elementDictionary = new Dictionary<int, StrongWeakElement>();
            for (int ii = 0; ii < cellLinkXs.Count; ii++)
            {
                elementDictionary.Add(2 * ii + (int)StrongWeakType.Strong, new StrongWeakElement(ii, StrongWeakType.Strong));
                elementDictionary.Add(2 * ii + (int)StrongWeakType.Weak, new StrongWeakElement(ii, StrongWeakType.Weak));
            }
        }

        private static StrongWeakElement GetStrongWeakElementFromDictionary(int index, StrongWeakType strongWeakType)
        {
            return elementDictionary[2 * index + (int)strongWeakType];
        }

#endif
        private class StrongWeakElement
        {
            private int _value;
            private StrongWeakType _strongWeak;
#if QUEUE_ELEMENTS
            private int _index;
            private bool _inuse;
#endif            // for Parallel
            public StrongWeakElement(int index, int value, StrongWeakType strongWeak)
            {
                TrackCall("StrongWeakElement Constructor");
                _value = value;
                _strongWeak = strongWeak;
#if QUEUE_ELEMENTS                
                _index = index;
                _inuse = false;
#endif                
            }

            // for non Parallel
            public StrongWeakElement(int value, StrongWeakType strongWeak)
            {
                TrackCall("StrongWeakElement Constructor");
                _value = value;
                _strongWeak = strongWeak;
#if QUEUE_ELEMENTS                
                _index = -1;
                _inuse = false;
#endif                
            }



            public int Value { get { return _value; } set { _value = value; } }
            public StrongWeakType StrongWeak { get { return _strongWeak; } set { _strongWeak = value; } }
#if QUEUE_ELEMENTS
            public int Index { get { return _index; } set { _index = value; } }
            public bool Inuse { get { return _inuse; } set { _inuse = value; } }
#endif            

            public override bool Equals(object obj)
            {
                bool ret = Equals(obj as StrongWeakElement);
                return ret;
            }

            public bool Equals(StrongWeakElement obj)
            {
                bool ret = obj != null;
                ret &= obj.Value == this.Value;
                ret &= obj.StrongWeak == this.StrongWeak;
#if QUEUE_ELEMENTS                
                ret &= obj.Index == this.Index;
#endif                
                return ret;
            }

            public static bool operator ==(StrongWeakElement item1, StrongWeakElement item2)
            {
                if (object.ReferenceEquals(item1, item2)) { return true; }
                if ((object)item1 == null || (object)item2 == null) { return false; }
                return item1.Equals(item2);
            }

            public static bool operator !=(StrongWeakElement item1, StrongWeakElement item2)
            {
                return !(item1 == item2);
            }

            public override int GetHashCode()
            {
#if !QUEUE_ELEMENTS
                int hashCode = 2 * Value + (int)StrongWeak;
#endif                
#if QUEUE_ELEMENTS
                int hashCode = 2 * NStrongWeakElements * Value + 2 * Index + (int)StrongWeak;
#endif
                return hashCode;
            }
        }
        private class StrongWeakList : List<StrongWeakElement>
        {
#if USE_LINKED_LIST
            private LinkedListNode<StrongWeakList>? _linkedListNode;
#endif
#if USE_SWL_LINKED_LIST            
            private LinkedListNode<StrongWeakList>? _linkedListAndListNode;
#endif
            private StrongWeakType _initialType;
            private List<Contradiction> _contradictions;
            private ListAndList? _listAndList;
            private int _index;
            private bool _inuse;
            private bool _allocated;
#if USE_SWL_LINKED_LIST
            private bool _allocatedListAndList;
#endif            

            // Constructor for Parallel
            public StrongWeakList(ListAndList listAndList, int index, StrongWeakType initialType)
            {
                TrackCall("StrongWeakList Constructor 1");

                // _indices = new List<int>();
                _initialType = initialType;
                _contradictions = new List<Contradiction>();
                _listAndList = listAndList;
                _index = index;
                _inuse = false;
                _allocated = false;
#if USE_SWL_LINKED_LIST
                _allocatedListAndList = false;
#endif                
            }

            public void ResetStrongWeakList(ListAndList listAndList, int index, StrongWeakType initialType)
            {
                TrackCall("ResetStrongWeakList 2");
                // _indices = new List<int>();
                _initialType = initialType;
                _contradictions = new List<Contradiction>();
                _listAndList = listAndList;
                _index = index;
                _inuse = false;
                _allocated = false;
#if USE_SWL_LINKED_LIST
                _allocatedListAndList = false;
#endif                   
            }

            // Constructor for Non Parallel
            public StrongWeakList(StrongWeakType initialType)
            {
                TrackCall("StrongWeakList Constructor 1");

                // _indices = new List<int>();
                _initialType = initialType;
                _contradictions = new List<Contradiction>();
                _listAndList = null;
                _index = -1;
                _inuse = false;
                _allocated = false;
#if USE_SWL_LINKED_LIST
                _allocatedListAndList = false;
#endif
            }


            // Constructor for Non Parallel
            public StrongWeakList(List<int> indices)
            {
                TrackCall("StrongWeakList Constructor 2");
                _initialType = StrongWeakType.Strong;
                for (int ii = 0; ii < indices.Count; ii++)
                {
                    AddNewElement(indices[ii]);
                }
                _listAndList = null;
                _index = -1;
                _inuse = false;
                _allocated = false;
#if USE_SWL_LINKED_LIST
                _allocatedListAndList = false;
#endif                
            }

            public StrongWeakType StrongWeakTypeFromIndex(int index)
            {
                TrackCall("StrongWeakList.StrongWeakTypeFromIndex");
                StrongWeakType strongWeakType = _initialType;
                if (index < Count)
                {
                    strongWeakType = this[index].StrongWeak;
                }
                return strongWeakType;
            }
            public StrongWeakType StrongWeak { get { return _initialType; } set { _initialType = value; } }

            public ListAndList ListAndList { get { return _listAndList; } set { _listAndList = value; } }
            public int Index { get { return _index; } set { _index = value; } }
            public bool Inuse { get { return _inuse; } set { _inuse = value; } }
            public bool Allocated { get { return _allocated; } set { _allocated = value; } }
#if USE_SWL_LINKED_LIST
            public bool AllocatedListAndList { get { return _allocatedListAndList; } set { _allocatedListAndList = value; } }
#endif

            public void AddNewElement(int value)
            {
                TrackCall("StrongWeakList.AddNewElement");
                // ListAndList null -> not parallel
                if (ListAndList is null)
                {
                    StrongWeakElement swe =
#if !QUEUE_ELEMENTS
                        GetStrongWeakElementFromDictionary(value, StrongWeakTypeFromIndex(Count));
#endif
#if QUEUE_ELEMENTS
                        new StrongWeakElement(
                            value,
                            StrongWeakTypeFromIndex(Count));
#endif                            
                    Add(swe);
                }
                else
                {
                    StrongWeakElement swe =
                    ListAndList.GetStrongWeakElement(
                        value,
                        StrongWeakTypeFromIndex(Count));
                    Add(swe);
                }
            }
            public void AddExistingElement(StrongWeakElement strongWeakElement)
            {
                TrackCall("StrongWeakList.AddExistineElementElement");
                Add(strongWeakElement);
            }


            public List<Contradiction> Contradictions { get { return _contradictions; } set { _contradictions = value; } }
#if USE_LINKED_LIST
            public LinkedListNode<StrongWeakList> theLinkedListNode { get { return _linkedListNode; } set { _linkedListNode = value; } }            
            public LinkedListNode<StrongWeakList> theLinkedListAndListNode { get { return _linkedListAndListNode; } set { _linkedListAndListNode = value; } }            

#endif
        }

        private void TestStrongWeakList()
        {
            StrongWeakList swlS = new StrongWeakList(StrongWeakType.Strong);
            StrongWeakList swlW = new StrongWeakList(StrongWeakType.Weak); 

            for (int ii = 0; ii < 100; ii++)
            {
                swlS.AddNewElement(ii);
                swlW.AddNewElement(ii + 1000);
            }

            JWriteLine(string.Format("swLS TYpe {0} swlW Type {1}",
                Enum.GetName(typeof(StrongWeakType), swlS.StrongWeak),
                Enum.GetName(typeof(StrongWeakType), swlW.StrongWeak)));
              

            JWriteLine(string.Format("{0} element in swLS", swlS.Count));
            JWriteLine(string.Format("{0} element in swLW", swlW.Count));

            for (int ii = 0; ii < swlS.Count; ii++)
            {
                JWriteLine(string.Format("slwS[{0}] {1} slwW[{0}] {2}", ii, swlS[ii], swlW[ii]));
            }
        }
    }
}
