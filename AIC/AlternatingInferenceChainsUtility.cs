//#define TRACK_CALL
//#define DIAGNOSE_1
//#define DIAGNOSE
//#define ALL_CELLS_UNIQUE

using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private static bool bCheckSameCellDifferentValueInChain = false;
        private static bool bCheckBilevelForContradiction = false;
        private static bool bFCN2 = false;
        public static bool bDoTellEBCV210 = false;     // display add bilevel chain
        public static bool bDoTellEBCV2 = false;       // list StrongWeakList when added  
        public static bool bDoTellEBC3 = true;     // ListBilevelChains
        public static bool bDoTellEBC6 = false;     // debug KeyForChainOfChains
        private static bool bDisplayContradictions = false; // display contradictions when found
        private List<StrongWeakList> bilevelChains = new List<StrongWeakList>();
#if OLD_BILEVEL_CHAINS
        Dictionary<string, ListCount> uniqueBilevelChains = new Dictionary<string, ListCount>();
#endif
#if !OLD_BILEVEL_CHAINS
        HashSet<string> uniqueBilevelChains = new HashSet<string>();
#endif        
        private class IndexFirstCell
        {
            private int _index;
            private int _firstCellIndex;
            public IndexFirstCell(int index, int firstCellIndex)
            {
                _index = index;
                _firstCellIndex = firstCellIndex;
            }
            public int Index { get { return _index; } }
            public int FirstCellIndex { get { return _firstCellIndex; } }
        }

#if OLD_BILEVEL_CHAINS
        private class ListCount
        {
            StrongWeakList _strongWeakList;
            int _count;
            public ListCount(StrongWeakList strongWeakList)
            {
                _strongWeakList = strongWeakList;
                _count = 0;
            }
            public StrongWeakList StrongWeakList { get { return _strongWeakList; } }
            public int Count { get { return _count; } set { _count = value; } }
        }
#endif


        private class YesNoValue
        {
            private int _value;
            private bool _bYesNo;
            private int _cellLinkXIndex;
            public YesNoValue(int value, bool bYesNo, int cellLinkXIndex)
            {
                _value = value;
                _bYesNo = bYesNo;
                _cellLinkXIndex = cellLinkXIndex;
            }
            public int Value { get { return _value; } set { _value = value; } }
            public bool YesNo { get { return _bYesNo; } set { _bYesNo = value; } }
            public int CellLinkIndex { get { return _cellLinkXIndex; } set { _cellLinkXIndex = value; } }
        }

        private string EncodeContradiction(Contradiction theContradiction)
        {
#if TRACK_CALL
            TrackCall("EncodeContradiction");
#endif            
            if (theContradiction.bIsContradiction)
            {
                return string.Format(" Cell {0} Value {1}",
                    _cells[theContradiction.CellIndex].RowAndCol,
                    theContradiction.Value);
            }
            return string.Format("No Contradiction");
        }

        private string EncodeContradictions(List<Contradiction> contradictions)
        {
#if TRACK_CALL
            TrackCall("EncodeContradictions");
#endif                       
            StringBuilder sb = new StringBuilder();
            int contradictionCount = 0;
            for (int ii = 0; ii < contradictions.Count; ii++)
            {
                if (contradictions[ii].bIsContradiction)
                {
                    if (contradictionCount == 0)
                    {
                        sb.Append("Contradictions:");
                    }
                    sb.Append(EncodeContradiction(contradictions[ii]));
                    contradictionCount++;
                }
            }
            if (contradictionCount != 0)
            {
                return sb.ToString();
            }
            return string.Format("No Contradictions");
        }

        private string EncodeCellLinkXByDirection(CellLinkX cellLinkX)
        {
#if TRACK_CALL
            TrackCall("EncodeCellLinkXByDirection");
#endif
            StringBuilder sb = new StringBuilder();
            int firstCellLocation = FirstCellFromCellLinkX(cellLinkX).Location;
            int lastCellLocation = CellFromCellLinkX(cellLinkX).Location;
            int firstValue = FirstValueFromCellLinkX(cellLinkX);
            int lastValue = ValueFromCellLinkX(cellLinkX);
            sb.Append(string.Format("From {0} {1} ", firstCellLocation, _cells[firstCellLocation].RowAndCol));
            sb.Append(string.Format("To {0} {1} ", lastCellLocation, _cells[lastCellLocation].RowAndCol));
            sb.Append(string.Format("First Value1 {0} Last Value2 {1} ", firstValue, lastValue));
            sb.Append(string.Format("{0} {1} {2} ",
                Enum.GetName(typeof(CellLinkType), cellLinkX.CellLinkType),
                Enum.GetName(typeof(BilocationLinkType), cellLinkX.BilocationLinkType),
                Enum.GetName(typeof(CellLinkClass), cellLinkX.CellLinkClass)));
            return sb.ToString();
        }


        private bool IsStrongWeak(StrongWeakElement strongWeakElement)
        {
            bool bIsStrongWeak = (strongWeakElement.StrongWeak == StrongWeakType.Strong);
            return bIsStrongWeak;
        }


        private string EncodeStrongWeakElement(StrongWeakElement strongWeakElement, List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("EncodeCellLinkXElement");
#endif
            StringBuilder sb = new StringBuilder();
            CellLinkX cellLinkX = cellLinkXs[strongWeakElement.Value];
            int firstCellLocation = FirstCellFromCellLinkX(cellLinkX).Location;
            int lastCellLocation = CellFromCellLinkX(cellLinkX).Location;
            int firstValue = FirstValueFromCellLinkX(cellLinkX);
            int lastValue = ValueFromCellLinkX(cellLinkX);

            if (IsStrongWeak(strongWeakElement))
            {
                sb.Append("not");
            }
            sb.Append(string.Format("{0}", firstValue));
            sb.Append("-[");
            sb.Append(_cells[firstCellLocation].RowAndCol.Substring(1, 2));
            sb.Append("-");
            sb.Append(_cells[lastCellLocation].RowAndCol.Substring(1, 2));
            sb.Append("]-");
            if (!IsStrongWeak(strongWeakElement))
            {
                sb.Append("not");
            }
            sb.Append(string.Format("{0}", lastValue));
            return sb.ToString();
        }

        private int CountBilevelChainsWithContradictions()
        {
            int bilevelChainsWithContradictions = 0;
            for (int ii = 0; ii < bilevelChains.Count; ii++)
            {
                if (IsContradictionInStrongWeakList(bilevelChains[ii]))
                {
                    bilevelChainsWithContradictions++;
                }
            }
            return bilevelChainsWithContradictions;
        }
        // look at all contradiction entries in a StrongWeakList and
        // return true if any entry is a contradiction
        private bool IsContradictionInStrongWeakList(StrongWeakList strongWeakList)
        {
#if TRACK_CALL
            TrackCall("IsContradictionInStrongWeakList");
#endif
            for (int ii = 0; ii < strongWeakList.Contradictions.Count; ii++)
            {
                if (strongWeakList.Contradictions[ii].bIsContradiction)
                {
                    return true;
                }
            }
            return false;
        }

        // Test for a contradiction in the specified StrongWeakList
        // this routine does NOT assume that the firstCell == lastCell is bilevel
        // If there is a contradiction, then we want to eliminate all values 
        // in the cell which are not the contradiction value
        private List<Contradiction> FindContradictionsInList(
            StrongWeakList strongWeakList,
            List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("FindContradictionsInList");
#endif

            // bool bOfInterest = false;
            // if (strongWeakList.Count == 10)
            // {
            //     bOfInterest =
            //         (strongWeakList[0].Value == 1105) &&
            //         (strongWeakList[1].Value == 1100) &&
            //         (strongWeakList[2].Value == 1097) &&
            //         (strongWeakList[3].Value == 941) &&
            //         (strongWeakList[4].Value == 938) &&
            //         (strongWeakList[5].Value == 947) &&
            //         (strongWeakList[6].Value == 954) &&
            //         (strongWeakList[7].Value == 889) &&
            //         (strongWeakList[8].Value == 882) &&
            //         (strongWeakList[9].Value == 1060);
            // }
            // if (bOfInterest)
            // {
            //     JWriteLine(string.Format("FindContradictionsInList {0} {1}",
            //         EncodeListOfStrongWeakElements(strongWeakList),
            //         EncodeStrongWeakList(strongWeakList, cellLinkXs)));

            // }
            string stringDepth = "";
            CellLinkX firstCellLinkX = cellLinkXs[strongWeakList[0].Value];
            int firstCellIndex = FirstCellFromCellLinkX(firstCellLinkX).Location;
            int firstValue = FirstValueFromCellLinkX(firstCellLinkX);
            CellLinkX lastCellLinkX = cellLinkXs[strongWeakList[strongWeakList.Count - 1].Value];
            int lastCellIndex = CellFromCellLinkX(lastCellLinkX).Location;
            int lastValue = ValueFromCellLinkX(lastCellLinkX);
            // this next test if unnecessary if we know that the StrongWeakList is a loop
            if (firstCellIndex != lastCellIndex)
            {
                return new List<Contradiction>();
            }

            // test for contradiction
            // first and last cells are the same
            //
            // both links are Strong or both links are weak
            // link1 Strong notv-[C-*]-v and link2 Strong notv-[*-C]-v, v contradicts not v
            // link1 Weak   v-[C-*]-notv and link2 Weak   v-[*-C]-notv, not-v contradicts v
            //
            // one Strong and one weak link
            //
            // link1 Strong notv-[C-*]-v and link2 Weak   w-[*-C]-notw
            // link1 Weak   v-[C-*]-notv and link2 Strong notw-[*-C]-w
            //
            // if C is a bilevel cell, with values v and w, then notw == v so there is a 
            // contradiction
            // if C is not bilevel then we do not know whether notw == v 

            bool bBothLinksSameStrongWeak =
                (strongWeakList[0].StrongWeak == strongWeakList[strongWeakList.Count - 1].StrongWeak);

            bool bContradiction = false;
            if (bBothLinksSameStrongWeak)
            {
                bContradiction = (firstValue == lastValue);
            }
            else
            {
                if (_cells[firstCellIndex].ValueCount == 2)
                {
                    // cell can only have 2 possible values, so there is a contradiction
                    // if the values are equal
                    if (bCheckBilevelForContradiction)
                    {
                        JWriteLine(string.Format("{0}bCheckBilevelForContradictiont {1} {2}",
                            stringDepth,
                            EncodeListOfStrongWeakElements(strongWeakList),
                            EncodeStrongWeakList(strongWeakList, cellLinkXs)));

                        bContradiction = true;
                    }
                }
            }

            // is there a contradiction
            if (bContradiction)
            {
                // yes

                List<Contradiction> contradictions = new List<Contradiction>();
                for (int vv = 0; vv < 9; vv++)
                {
                    if ((vv != firstValue) && (_cells[firstCellIndex].Maybe[vv]))
                    {
                        contradictions.Add(new Contradiction(firstCellIndex, vv));
                    }
                }
                if (bDisplayContradictions)
                {
                    JWriteLine(string.Format("{0}FoundContradiction In {1} {2}\n {3}",
                        stringDepth,
                        EncodeListOfStrongWeakElements(strongWeakList),
                        EncodeStrongWeakList(strongWeakList, cellLinkXs),
                        EncodeContradictions(contradictions)));
                }
                return contradictions;
            }
            return new List<Contradiction>();
        }

        // cannot have two occurences of the same cell in a StrongWeakList except
        // for the first and last cell
        private bool AllCellsUnique(
            string stringDepth,
            StrongWeakList strongWeakList,
            List<CellLinkX> cellLinkXs,
            Stopwatch masterStopwatch,
            List<ParallelEvent> events,
            ref int eventCount,
            Dictionary<int, List<YesNoValue>> preallocatedFoundCellsDictionary
#if !NO_LIST_YESNOVALUE
            ,
            ListAndList listAndList
#endif
           )
        {
#if TRACK_CALL
            TrackCall("AllCellsUnique");
#endif
#if ALL_CELLS_UNIQUE
            RecordEvent(listAndList, masterStopwatch.Elapsed, 40, ref eventCount);

            //Dictionary<int, List<YesNoValue>> foundCells = new Dictionary<int, List<YesNoValue>>();
            // use existing FoundCellsDictionary
            Dictionary<int, List<YesNoValue>> foundCells = preallocatedFoundCellsDictionary;
            foundCells.Clear();
#if !NO_LIST_YESNOVALUE
            // Needed to double size of _queueOfListsOfYesNoValues to support both
            // ConvertStrongWeakListToFoundCells and previous code
            ConvertStrongWeakListToFoundCells(listAndList, foundCells, strongWeakList);
            // clear foundCells for Debugging
            foundCells.Clear();
#endif
            RecordEvent(listAndList, masterStopwatch.Elapsed, 41, ref eventCount);
        
            StrongWeakType initialStrongWeak = strongWeakList.StrongWeak;

            Cell firstCell = FirstCellFromCellLinkX(cellLinkXs[strongWeakList[0].Value]);
            string firstCellRowAndCol = firstCell.RowAndCol;

            // hash the initial value (first value in first cell)

            CellLinkX cellLinkX1 = cellLinkXs[strongWeakList[0].Value];
            int cellIndex1 = FirstCellFromCellLinkX(cellLinkX1).Location;
            int cellValue1 = FirstValueFromCellLinkX(cellLinkX1);
            // the "index" of the first cell is effectively -1
            // the YesNo state of the cell is the opposite of the
            //  Strong/Weak state of the strong Weak
            bool bCellYesNo1 = (initialStrongWeak == StrongWeakType.Weak);

            // foundCells Dictionary is empty
#if !NO_LIST_YESNOVALUE
           
            List<YesNoValue> theList = listAndList.GetListOfYesNoValue();
            theList.Clear();
            // JWriteLine(string.Format("\nlistAndList.GetListOfYesNoValue() Key {0} List has {1} Entries\n",
            //     cellIndex1, theList.Count));
            foundCells.Add(cellIndex1, theList);
            //foundCells.Add(cellIndex1, listAndList.GetListOfYesNoValue());
#endif
#if NO_LIST_YESNOVALUE
            foundCells.Add(cellIndex1, new List<YesNoValue>());
#endif
            foundCells[cellIndex1].Add(new YesNoValue(cellValue1, bCellYesNo1, -1));
            MaxFoundCells(foundCells.Count);
            // do not hash initial value (first value in first cell) 
            for (int ii = 0; ii < strongWeakList.Count; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[strongWeakList[ii].Value];
                int cellIndex = CellFromCellLinkX(cellLinkX).Location;
                int cellValue = ValueFromCellLinkX(cellLinkX);
                bool bCellYesNo = ((ii % 2) == 0)
                     ? (initialStrongWeak == StrongWeakType.Strong)
                     : (initialStrongWeak == StrongWeakType.Weak);

                RecordEvent(listAndList, masterStopwatch.Elapsed, 42, ref eventCount);
#if DIAGNOSE
                StringBuilder sDiagnose = new StringBuilder();
                string tell1 = string.Format("\nDIAGNOSE {0} Thread {1} - New FoundCellsDictionary {2}{3}",
                    ii,
                    Thread.CurrentThread.ManagedThreadId,
                    EncodeListOfStrongWeakElements(strongWeakList),
                    EncodeStrongWeakList(strongWeakList, cellLinkXs));
                sDiagnose.AppendLine(tell1);
                int kvpCount = 0;
                foreach (KeyValuePair<int, List<YesNoValue>> entry in foundCells)
                {
                    sDiagnose.Append(string.Format("KVP[{0}] Key {1} {2} Value Length {3}",
                         string.Format("{0}", kvpCount++).PadLeft(3),
                         string.Format("{0}", entry.Key).PadLeft(2),
                         _cells[entry.Key].RowAndCol,
                         entry.Value.Count));
                    for (int nn = 0; nn < entry.Value.Count; nn++)
                    {
                        YesNoValue ynv = entry.Value[nn];
                        sDiagnose.Append(string.Format(" {0}{1}", ynv.YesNo ? "" : "not", ynv.Value));
                    }
                    sDiagnose.AppendLine("");
                }
                Console.Write(sDiagnose.ToString());
                if (Nthreads == 1)
                {
                    JWrite(sDiagnose.ToString());
                }
#endif                

                foreach (KeyValuePair<int, List<YesNoValue>> entry in foundCells)
                {
                    RecordEvent(listAndList, masterStopwatch.Elapsed, 50, ref eventCount);

                    for (int jj = 0; jj < entry.Value.Count; jj++)
                    {
                        YesNoValue yesNoValue = entry.Value[jj];
                        // does this cell see a cell we have found
                        if (CanSeeEachOther(cellIndex, entry.Key))
                        {

                            // yes - we have two cells in the same hand
                            // do they have the same value

                            // TBD:
                            // if both values are positive, then we definitely have two
                            // cells with the same value that can see each other
                            // what if both values are negative
                            // - if the cell is bilevel, then again we have two cells with
                            //   the same value that can see each other
                            // - if the cell is multilevel, this requires some thought
                            //   if the cell has values v1, v2, v3, etc
                            //   and the value is not v1
                            //   the the cell could be v2, or v3, or ...
                            //   so it is possible that two instances of a multivalue cell
                            //   which are of the value not v1, could have different values
                            //   can this be resolved:
                            //   hypothesis:
                            //     look at the subsequent CellLinkX
                            //     a multilevel CellLinkX is weak so the subsequent CellLinkX is strong
                            //     it goes from not v -> v
                            //   hence the value of the multilevel cell must be not v
                            //   and we can use this to determione what value the multilevel cell
                            //   is not

                            // are we testing the last cell
                            bool bIsLastCell = (ii == strongWeakList.Count - 1);

                            // are we comparing to the first cell
                            bool bIsCompareToFirstCell = (yesNoValue.CellLinkIndex == -1);

                            // ignore comparison if we are comparing the last cell
                            // to the first cell

                            if (!(bIsLastCell && bIsCompareToFirstCell))
                            {
                                if ((cellValue == yesNoValue.Value) && (bCellYesNo == yesNoValue.YesNo))
                                {
                                    if (bCellYesNo)
                                    {
                                        // we have 2 cells in the same hand with the same positive value
                                        
                                        return false;
                                    }
                                    else
                                    {
                                        // we have 2 cells in the same hand with the same positive value

                                        // this only violates uniqueness if both cells are bilevel
                                        // if C is bilevel, with values v1 and v2, then not v1 must be v2
                                        // if C is not bilevel, with values v1, v2. and v3
                                        // then not v1 could be v2 or v3

                                        // how to determine if the not values are the same
                                        // look at the next link?

                                        if ((_cells[entry.Key].ValueCount == 2) & (_cells[cellIndex].ValueCount == 2))
                                        {

                                            return false;
                                        }
                                    }
                                }
                            }
                            else
                            {
                                // for debugging purposes prove that we ignore such
                                // comparing first and last cells
                                if ((cellValue == yesNoValue.Value) && (bCellYesNo == yesNoValue.YesNo))
                                {
                                }
                            }
                        }
                    }
                }
                //  this cell does not match a cell we have already seen
                // add it to the list for future comparison

                RecordEvent(listAndList, masterStopwatch.Elapsed, 43, ref eventCount);


                if (!foundCells.ContainsKey(cellIndex))
                {
                    foundCells.Add(cellIndex, new List<YesNoValue>());
                    MaxFoundCells(foundCells.Count);

                }
                RecordEvent(listAndList, masterStopwatch.Elapsed, 44, ref eventCount);

                foundCells[cellIndex].Add(new YesNoValue(
                    cellValue,
                    bCellYesNo,
                    strongWeakList[ii].Value));
                RecordEvent(listAndList, masterStopwatch.Elapsed, 45, ref eventCount);
            }
#endif            
            return true;
        }

        private string KeyForChainOfChains(
            List<int> chainOfStrongWeakLists,
            List<StrongWeakList> strongWeakLists,
            List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("KeyForChainOfChains");
#endif
            int firstChainIndex = chainOfStrongWeakLists[0];
            StrongWeakList firstBilevelChain = bilevelChains[firstChainIndex];
            if (bDoTellEBC6)
            {
                JWriteLine(string.Format("-- firstBilevelChain Count {0} {1}",
                    firstBilevelChain.Count,
                    EncodeListOfStrongWeakElements(firstBilevelChain)));
            }
            int firstChainFirstCellLinkXIndex = firstBilevelChain[0].Value;
            CellLinkX firstChainFirstCellLinkX = cellLinkXs[firstChainFirstCellLinkXIndex];
            int firstCellIndex = FirstCellFromCellLinkX(firstChainFirstCellLinkX).Location;
            if (bDoTellEBC6)
            {
                JWriteLine(string.Format("-- firstChainFirstCellLinkXIndex {0} {1}",
                    firstChainFirstCellLinkXIndex,
                    EncodeCellLinkX(cellLinkXs[firstChainFirstCellLinkXIndex])));
            }

            int lastChainIndex = chainOfStrongWeakLists[chainOfStrongWeakLists.Count - 1];
            StrongWeakList lastBilevelChain = bilevelChains[lastChainIndex];
            if (bDoTellEBC6)
            {
                JWriteLine(string.Format("--  lastBilevelChain Count {0} {1}",
                    lastBilevelChain.Count,
                    EncodeListOfStrongWeakElements(lastBilevelChain)));
            }
            int lastChainLastCellLinkXIndex = lastBilevelChain[lastBilevelChain.Count - 1].Value;
            CellLinkX lastChainLastCellLinkX = cellLinkXs[lastChainLastCellLinkXIndex];
            int lastCellIndex = CellFromCellLinkX(lastChainLastCellLinkX).Location;
            if (bDoTellEBC6)
            {
                JWriteLine(string.Format("-- lastChainLastCellLinkXIndex {0} {1}",
                    lastChainLastCellLinkXIndex,
                    EncodeCellLinkX(cellLinkXs[lastChainLastCellLinkXIndex])));
            }

            StrongWeakType firstStrongWeak = StrongWeakTypeFromStrongWeakList(firstBilevelChain, 0);
            StrongWeakType lastStrongWeak = StrongWeakTypeFromStrongWeakList(lastBilevelChain, lastBilevelChain.Count - 1);
            int firstCellValue = FirstValueFromCellLinkX(firstChainFirstCellLinkX);
            int lastCellValue = ValueFromCellLinkX(lastChainLastCellLinkX);

            string chainKey = string.Format("{0} {1}-{2} {3}-{4} {5}",
                (firstStrongWeak == StrongWeakType.Strong) ? "S" : "W",
                firstCellValue,
                _cells[firstCellIndex].RowAndCol,
                _cells[lastCellIndex].RowAndCol,
                lastCellValue,
                (lastStrongWeak == StrongWeakType.Strong) ? "S" : "W");

            return chainKey;
        }



        private void ListBilevelChainsSorted(List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("ListBilevelChainsSorted");
#endif
            if (bDoTellEBC3)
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
                    List<int> tempChainOfChains = new List<int>();
                    tempChainOfChains.Add(indexFirstCellSorted[ii].Index);
                    string testKey = KeyForChainOfChains(tempChainOfChains, bilevelChains, cellLinkXs);
                    bool bDisplayBilevelChains = IsKeyOfInterest(testKey);
                    if (bDisplayBilevelChains)
                    {
                        string prelude = string.Format("BilevelChain[{0}] ",
                            string.Format("{0}", index).PadLeft(3));

                        string postlude = string.Format("{0} {1} {2} {3}",
                            testKey,
                            Enum.GetName(typeof(StrongWeakType), bilevelChains[index].StrongWeak).PadLeft(6),
                            EncodeListOfStrongWeakElements(bilevelChains[index]),
                            EncodeStrongWeakList(bilevelChains[index], cellLinkXs));
                        JWriteLine(string.Format("{0}{1}", prelude, postlude));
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



        private void NewBilevelChains()
        {
#if TRACK_CALL
            TrackCall("NewBilevelChains");
#endif
            bilevelChains = new List<StrongWeakList>();
#if OLD_BILEVEL_CHAINS
            uniqueBilevelChains = new Dictionary<string, ListCount>();
#endif
#if !OLD_BILEVEL_CHAINS
            uniqueBilevelChains = new HashSet<string>();
#endif            
        }

        private void AddToBilevelChains(StrongWeakList cellLinkXChain, List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("AddToBilevelChains");
#endif
            if (bDoTellEBCV2)
            {
                string testKey1 = EncodeStrongWeakList(cellLinkXChain, cellLinkXs).Substring(1);
                string testKey = testKey1.Replace("not", "");
                bool bReportBilevelChains = (IsKeyOfInterest(testKey) && bDoTellEBCV210);
                if (bReportBilevelChains)
                {
                    JWriteLine(string.Format("Add bilevelChains[{0}] {1} {2}",
                        string.Format("{0}", bilevelChains.Count).PadLeft(4),
                        EncodeListOfStrongWeakElements(cellLinkXChain),
                        EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));
                }
            }

#if OLD_BILEVEL_CHAINS
            bilevelChains.Add(cellLinkXChain);
            string description = EncodeStrongWeakList(cellLinkXChain, cellLinkXs);


            // test whether StrongWeakList exist by checking hash of
            // descriptions
            //
            // of description exists, increment count for that list
            // in Dictionary
            //
            // if not, add description to hash of desciptions
            // and create dictiio0nary entry for StrongWeakList
            //
            // we could do this with just a dictionary but we would need 
            // an integer hash code but there is no obvious way to create 
            // a hashcode from a string 

            if (uniqueBilevelChains.ContainsKey(description))
            {
                uniqueBilevelChains[description].Count++;
            }
            else
            {
                uniqueBilevelChains.Add(description, new ListCount(cellLinkXChain));
            }
#endif
#if !OLD_BILEVEL_CHAINS
            // do not check uniqueness
            bilevelChains.Add(cellLinkXChain);

#endif
        }

        private bool IsChainUnique(StrongWeakList cellLinkXChain, List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("IsChainUnique");
#endif
#if UNIQUENESS_FROM_DESCRIPTION
            // use description as a key until we come up with something better
            string description = EncodeStrongWeakList(cellLinkXChain, cellLinkXs);
#endif
#if !UNIQUENESS_FROM_DESCRIPTION
            // use CellLinkX list for uniqueness
            string description = EncodeListOfStrongWeakElements(cellLinkXChain);
#endif
            // test whether StrongWeakList is unique by checking hash of
            // if the description is not in the hashset, add the description and return true
            // if the descriptiom is nit in the hashset, return false
            bool bIsUnique = !uniqueBilevelChains.Contains(description);
            if (bIsUnique)
            {
                uniqueBilevelChains.Add(description);
                return true;
            }
            return false;
        }

#if ALL_CELLS_UNIQUE
#if !NO_LIST_YESNOVALUE
        private void ConvertStrongWeakListToFoundCells(
            ListAndList listAndList,
            Dictionary<int, List<YesNoValue>> foundCells,
            StrongWeakList strongWeakList)
        {
            StrongWeakType initialStrongWeak = strongWeakList.StrongWeak;
            CellLinkX cellLinkX1 = cellLinkXs[strongWeakList[0].Value];
            int cellIndex1 = FirstCellFromCellLinkX(cellLinkX1).Location;
            int cellValue1 = FirstValueFromCellLinkX(cellLinkX1);
            // the "index" of the first cell is effectively -1
            // the YesNo state of the cell is the opposite of the
            //  Strong/Weak state of the strong Weak
            bool bCellYesNo1 = (initialStrongWeak == StrongWeakType.Weak);
            List<YesNoValue> theList = listAndList.GetListOfYesNoValue();
            theList.Clear();
            // JWriteLine(string.Format("\nlistAndList.GetListOfYesNoValue() Key {0} List has {1} Entries\n",
            //     cellIndex1, theList.Count));
            foundCells.Add(cellIndex1, theList);
            foundCells[cellIndex1].Add(new YesNoValue(cellValue1, bCellYesNo1, -1));

            // We want to check whether the last YesNo for the last cell in StrongWeakList
            // matches the YesNo for any of the previous cells
            // e.g.
            // if the list we are testing has 4 CellLinkX StrongWeakElements
            // then the string has 5 cells
            // we want to compare YesNo for the fifth cell to the YesNo for each
            // of the first fourth cells
            //
            // we have already added the first cell in the first CellLinkX to the dictionary
            // we need the add the info the second cell in each of the subsequent CellLinkX
            // except for the last CellLinkX in the chain 
            for (int ii = 0; ii < strongWeakList.Count - 1; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[strongWeakList[ii].Value];
                int cellIndex = CellFromCellLinkX(cellLinkX).Location;
                int cellValue = ValueFromCellLinkX(cellLinkX);
                bool bCellYesNo = ((ii % 2) == 0)
                     ? (initialStrongWeak == StrongWeakType.Strong)
                     : (initialStrongWeak == StrongWeakType.Weak);

                if (!foundCells.ContainsKey(cellIndex))
                {
                    foundCells.Add(cellIndex, new List<YesNoValue>());
                    MaxFoundCells(foundCells.Count);

                }
                foundCells[cellIndex].Add(new YesNoValue(
                    cellValue,
                    bCellYesNo,
                    strongWeakList[ii].Value));
            }


#if DIAGNOSE_1
            StringBuilder sb = new StringBuilder();
            string tell = string.Format("\nDIAGNOSE_1 Thread {0}- New FoundCellsDictionary {1}{2}",
            Thread.CurrentThread.ManagedThreadId,
                EncodeListOfStrongWeakElements(strongWeakList),
                EncodeStrongWeakList(strongWeakList, cellLinkXs));
            sb.AppendLine(tell);
            int kvpCount = 0;
            foreach (KeyValuePair<int, List<YesNoValue>> entry in foundCells)
            {
                sb.Append(string.Format("KVP[{0}] Key {1} {2} Value Length {3}",
                    string.Format("{0}", kvpCount++).PadLeft(3),
                    string.Format("{0}", entry.Key).PadLeft(2),
                    _cells[entry.Key].RowAndCol,
                    entry.Value.Count));
                for (int nn = 0; nn < entry.Value.Count; nn++)
                {
                    YesNoValue ynv = entry.Value[nn];
                    sb.Append(string.Format(" {0}{1}", ynv.YesNo ? "" : "not", ynv.Value));
                }
                sb.AppendLine("");
            }
            Console.Write(sb.ToString());
            if (Nthreads == 1)
            {
                JWrite(sb.ToString());
            }
#endif
        }
#endif
#endif

        List<string> keysOfInterest = new List<string>();

        // List<string> keysOfInterest = new List<string>(){
        //     "S 4-[H7",
        //     "W 4-[H7",
        //     "S 0-[H7",
        //     "W 0-[H7"
        // };

        // List<string> keysOfInterest = new List<string>{
        //     "S 7-[I7"
        // };

        // List<string> keysOfInterest = new List<string>{
        //     // "S 7-[D4",
        //     "S 5-[D4",
        //     "W 5-[D4", 
        //     // "W 7-[D4",
        //     // "W 4-[I7", 
        //     // "S 4-[I7",
        //     // "W 7-[I7", 
        //     // "S 7-[I7"
        // };

        // List<string> keysOfInterest = new List<string>();

        private bool bForceKeyOfInterest = false;

        private void ForceKeyOfInterestTrue()
        {
#if TRACK_CALL
            TrackCall("ForceKeyOfInterestTrue");
#endif
            bForceKeyOfInterest = true;
        }

        private void ForceKeyOfInterestUnTrue()
        {
#if TRACK_CALL
            TrackCall("ForceKeyOfInterestUnTrue");
#endif
            bForceKeyOfInterest = false;
        }
        private bool IsKeyOfInterest(string keyString)
        {
#if TRACK_CALL
            TrackCall("IsKeyOfInterest");
#endif
            if (bForceKeyOfInterest)
            {
                return true;
            }
            for (int ii = 0; ii < keysOfInterest.Count; ii++)
            {
                if (keyString.Substring(0, 7) == keysOfInterest[ii].Substring(0, 7))
                {
                    return true;
                }
            }
            return false;
        }

        private void DisplayKeysOfInterest()
        {
#if TRACK_CALL
            TrackCall("DisplayKeysOfInterest");
#endif
            for (int ii = 0; ii < keysOfInterest.Count; ii++)
            {
                JWriteLine(string.Format("KeyOfInterest[{0}] {1}", ii, keysOfInterest[ii]));
            }
        }

        static int maxFoundCells = -1;
        private static void MaxFoundCells(int foundCellsCount)
        {
            if (foundCellsCount > maxFoundCells)
            {
                maxFoundCells = foundCellsCount;
            }
        }
    }
}
