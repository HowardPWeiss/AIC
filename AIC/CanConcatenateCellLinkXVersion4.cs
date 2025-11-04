#define CHAIN_BACKWARDS
#define TRACK_CALL
//#define CHAIN_BACKWARDS_PROCESS
//#define SINGLE_LINK_CHAINS

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

//  tbd - need to propagate when chaining backwards

namespace Hello.Presentation
{
    public partial class Actions

    {
        // we want to add to the current chain
        // bilevel and multilevel cells are opportunities to transition
        //
        // if the previous link was strong (not v -> v), then the current value of the cell
        // is strong (v)
        //
        // choices as follows:
        // - add a weak link starting v, the current value of the cell
        // - add a strong link starting with not x, where v is the current value of the cell
        //   and x is one of the other possible values for the cell
        // (if the cell has possible values v1, v2, v3, ...) and the current value is v1
        //  then we could add a strong link starting with not v2, not v3, etc)
        //
        // similarly, if previous link was weak (v -> not v), then current value of the cell 
        // is weak (not v)
        //
        // choices are
        //
        // - add a strong link startng with value not v, the current value of the cell
        // - add a weak link starting with x,  where of v of the cell and x is one of the other
        //   possible values of the cell
        private List<StrongWeakElement> CanConcatentateCellXVersion4(
            string stringDepth,
            CellLinkX testCellLinkX,
            StrongWeakList strongWeakList,
            int testCellLinkXIndex,
            Cell cellToMatch,
            int valueToMatch,
            Stopwatch masterStopwatch,
            List<ParallelEvent> events,
            ref int eventCount,
            List<StrongWeakElement> preallocatedStrongWeakElementsToConcatenate,
#if MATCH_STATES_LIST
            List<StrongWeakType> preallocatedMatchStates
#endif
#if !MATCH_STATES_LIST
            MatchStatesArray preallocatedMatchStates
#endif                        
#if !NO_LIST_YESNOVALUE
            ,
            ListAndList listAndList
#endif
            )
        {
#if TRACK_CALL            
            TrackCall("CanConcatentateCellXVersion4");
#endif            

            // list possible extensions of last cell in strongWeakList

            // CellLinkX finalCellLinkX = cellLinkXs[strongWeakList[strongWeakList.Count -1].Value];

            // if (FirstCellFromCellLinkX(testCellLinkX).RowAndCol == CellFromCellLinkX(finalCellLinkX).RowAndCol)
            // {
            //     JWriteLine(string.Format("CanConcatentateCellXVersion4 testCellLinkXIndex {0} {1}",
            //         string.Format("{0}",testCellLinkXIndex).PadLeft(4),
            //         EncodeCellLinkXByDirection(testCellLinkX)));
            //     //bDoTellAICC8 =  (FirstCellFromCellLinkX(testCellLinkX).RowAndCol ==  CellFromCellLinkX(testCellLinkX).RowAndCol);                
            // };

            if (bDoTellAICC8)
            {
                StrongWeakElement lastStrongWeakElementA = strongWeakList[strongWeakList.Count - 1];
                StrongWeakElement testLinkXStrongWeakA =
                    //new StrongWeakElement(
                    strongWeakList.ListAndList.GetStrongWeakElement(
                        testCellLinkXIndex,
                        (lastStrongWeakElementA.StrongWeak == StrongWeakType.Strong)
                            ? StrongWeakType.Weak : StrongWeakType.Strong);

                JWriteLine(string.Format("{0}  CanConcatentateCellXVersion4 {0} {1} {2} {3} {4}",
                    stringDepth,
                    testCellLinkXIndex,
                    EncodeStrongWeakElement(testLinkXStrongWeakA, cellLinkXs),
                    EncodeListOfStrongWeakElements(strongWeakList),
                    EncodeStrongWeakList(strongWeakList, cellLinkXs)));
            }

            RecordEvent(listAndList, masterStopwatch.Elapsed, 16, ref eventCount);

            //List<StrongWeakElement> strongWeakElementsToConcatentate = new List<StrongWeakElement>();
            List<StrongWeakElement> strongWeakElementsToConcatentate = preallocatedStrongWeakElementsToConcatenate;
            strongWeakElementsToConcatentate.Clear();
            RecordEvent(listAndList, masterStopwatch.Elapsed, 17, ref eventCount);
        
            // first check if the testLinkX specifies a cell already in the list
            // if the two cells in the CellLinkX are different
            bool bSameCells = (FirstCellFromCellLinkX(testCellLinkX).RowAndCol == CellFromCellLinkX(testCellLinkX).RowAndCol);

            bool bCellAlreadyInList = false;
            if (!bSameCells)
            {
                RecordEvent(listAndList, masterStopwatch.Elapsed, 20, ref eventCount);
        
                bCellAlreadyInList = FoundCellInChainVersion4(
                    CellFromCellLinkX(testCellLinkX).Location,
                    strongWeakList,
                    cellLinkXs);
                RecordEvent(listAndList, masterStopwatch.Elapsed, 21, ref eventCount);
        

            }

            if (bCellAlreadyInList)
            {
                // already in list - cannot be added
                if (bDoTellAICC8)
                {
                    JWriteLine(string.Format("{0}  Cell {1} already in Chain",
                        stringDepth,
                        CellFromCellLinkX(testCellLinkX).RowAndCol
                        ));
                }
                return strongWeakElementsToConcatentate;
            }


            StrongWeakElement lastStrongWeakElement = strongWeakList[strongWeakList.Count - 1];
            bool bLastLinkStrong = IsStrongWeak(lastStrongWeakElement);

            // try to match bilocation CellLInkX as strong or weak
            // try to match weak CellLinkX as weak

            RecordEvent(listAndList, masterStopwatch.Elapsed, 18, ref eventCount);
        
#if MATCH_STATES_ARRAY
            List<StrongWeakType> matchStates = preallocatedMatchStates;

            // Return any match states previously allocated
            int wasMatchStatesCount = matchStates.Count;
            matchStates.Clear();
            if (wasMatchStatesCount != 0)
            {
            }
#endif
#if !MATCH_STATES_ARRAY
            MatchStatesArray matchStates = preallocatedMatchStates;
            matchStates.Used = 0;
#endif            
            RecordEvent(listAndList, masterStopwatch.Elapsed, 19, ref eventCount);
        

            if (testCellLinkX.CellLinkClass == CellLinkClass.Bilevel)
            {
#if MATCH_STATES_LIST
                matchStates.Add(StrongWeakType.Strong);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Strong;
#endif                                
                RecordEvent(listAndList, masterStopwatch.Elapsed, 29, ref eventCount);
        
#if MATCH_STATES_LIST
                matchStates.Add(StrongWeakType.Weak);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Weak;
#endif      

                RecordEvent(listAndList, masterStopwatch.Elapsed, 30, ref eventCount);
        
            }
            else if (testCellLinkX.CellLinkClass == CellLinkClass.Bilocation)
            {
                RecordEvent(listAndList, masterStopwatch.Elapsed, 31, ref eventCount);
        
#if MATCH_STATES_LIST                
                matchStates.Add(StrongWeakType.Strong);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Strong;
#endif                      
                RecordEvent(listAndList, masterStopwatch.Elapsed, 25, ref eventCount);
        
#if MATCH_STATES_LIST
                matchStates.Add(StrongWeakType.Weak);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Weak;
#endif      
                RecordEvent(listAndList, masterStopwatch.Elapsed, 26, ref eventCount);
        
            }
            else if (testCellLinkX.CellLinkClass == CellLinkClass.Weak)
            {
#if MATCH_STATES_LIST
                matchStates.Add(StrongWeakType.Weak);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Weak;
#endif                      
                RecordEvent(listAndList, masterStopwatch.Elapsed, 27, ref eventCount);
        
            }
            else if (testCellLinkX.CellLinkClass == CellLinkClass.Multilevel)
            {
#if MATCH_STATES_LIST                
                matchStates.Add(StrongWeakType.Weak);
#endif
#if !MATCH_STATES_LIST
                matchStates.StrongWeakTypes[matchStates.Used++] = StrongWeakType.Weak;
#endif                      
                RecordEvent(listAndList, masterStopwatch.Elapsed, 29, ref eventCount);
        
            }

            if (bDoTellAICC8)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append("MatchStates");
#if MATCH_STATES_LIST
                for (int jj = 0; jj < matchStates.Count; jj++)
                {
                    sb.Append(string.Format(" {0}",
                        Enum.GetName(typeof(StrongWeakType), matchStates[jj])));
                }
#endif
#if !MATCH_STATES_LIST
                for (int jj = 0; jj < matchStates.Used; jj++)
                {
                    sb.Append(string.Format(" {0}",
                        Enum.GetName(typeof(StrongWeakType), matchStates.StrongWeakTypes[jj])));
                }
#endif                
                JWriteLine(string.Format("{0}  {1}", stringDepth, sb.ToString()));
            }
                RecordEvent(listAndList, masterStopwatch.Elapsed, 24, ref eventCount);
        

#if MATCH_STATES_LIST
            for (int jj = 0; jj < matchStates.Count; jj++)
#endif
#if !MATCH_STATES_LIST
            for (int jj = 0; jj < matchStates.Used; jj++)
#endif            
            {
                if (bDoTellAICC8)
                {
                    JWriteLine(string.Format("{0}  matchState {1}",
                        stringDepth,
#if MATCH_STATES_LIST
                        Enum.GetName(typeof(StrongWeakType), matchStates[jj])));
#endif
#if !MATCH_STATES_LIST
                        Enum.GetName(typeof(StrongWeakType), matchStates.StrongWeakTypes[jj])));
#endif
                }
                StrongWeakElement testLinkXStrongWeak;
                if (strongWeakList.ListAndList == null)
                {
#if MATCH_STATES_LIST
                    testLinkXStrongWeak = new StrongWeakElement(testCellLinkXIndex, matchStates[jj]);
#endif
#if !MATCH_STATES_LIST
#if !QUEUE_ELEMENTS
                    // StrongWeakElements are precreated
                    testLinkXStrongWeak = GetStrongWeakElementFromDictionary(testCellLinkXIndex, matchStates.StrongWeakTypes[jj]);
#endif
#if QUEUE_ElEMENTS
                    testLinkXStrongWeak = new StrongWeakElement(testCellLinkXIndex, matchStates.StrongWeakTypes[jj]);
#endif                    
#endif                    
                }
                else
                {
#if MATCH_STATES_LIST
                    testLinkXStrongWeak = strongWeakList.ListAndList.GetStrongWeakElement(testCellLinkXIndex, matchStates[jj]);
#endif
#if !MATCH_STATES_LIST
                    testLinkXStrongWeak = strongWeakList.ListAndList.GetStrongWeakElement(
                        testCellLinkXIndex,
                        matchStates.StrongWeakTypes[jj]);
#endif                    
                }
                // first check if we have a match between the last cell of the lastCellLinkX and the
                // first cell of the testCellLinkX

                int firstCellIndexTestCellLinkX = FirstCellFromCellLinkX(testCellLinkX).Location;
                int lastCellIndexLastStrongWeakElement = CellFromCellLinkX(cellLinkXs[lastStrongWeakElement.Value]).Location;
                bool bCellsMatch = firstCellIndexTestCellLinkX == lastCellIndexLastStrongWeakElement;


                if (bDoTellAICC11 && bCellsMatch)
                {
                    JWriteLine(string.Format("{0}  {1} firstCellIndexTestCellLinkX {2} {3} == lastCellIndexLastStrongWeakElement {4} {5}",
                        stringDepth,
                        bCellsMatch,
                        firstCellIndexTestCellLinkX, _cells[firstCellIndexTestCellLinkX].RowAndCol,
                        lastCellIndexLastStrongWeakElement, _cells[lastCellIndexLastStrongWeakElement].RowAndCol));

                    string encodeLastStrongWeakElement = EncodeStrongWeakElement(lastStrongWeakElement, cellLinkXs);
                    string encodeTestLinkXStrongWeak = EncodeStrongWeakElement(testLinkXStrongWeak, cellLinkXs);
                    JWriteLine(string.Format("{0}  {1} Last Element CellLinkX[{2}] {3} TestElement CellLinkX[{4}] {5}",
                        stringDepth,
                        bCellsMatch,
                        lastStrongWeakElement.Value,
                        encodeLastStrongWeakElement,
                        testCellLinkXIndex,
                        encodeTestLinkXStrongWeak));
                }

                if (bCellsMatch)
                {
                    // same cell - we can concatentate the testCellLinkX
                    // are we concatenating to strong or weak link
                    StrongWeakType notmatchStrongWeak = (bLastLinkStrong)
                        ? StrongWeakType.Strong
                        : StrongWeakType.Weak;
                    StrongWeakType matchStrongWeak = (bLastLinkStrong)
                        ? StrongWeakType.Weak
                        : StrongWeakType.Strong;

                    // matchStrongWealk and notmatchStrongWeak specifies whether we are looking for
                    //  a weak or a strong link
                    // branch depending upon whether testLinkXStrongWeak matches 

                    if ((int)testLinkXStrongWeak.StrongWeak == (int)matchStrongWeak)
                    {
                        // testStrongLinkStrongWeak.StrongWeak matches matchStrongWeak
                        if (FirstValueFromCellLinkX(testCellLinkX) == valueToMatch)
                        {
                            bool bCanExtend = true;

                            // are we lookingfor a strong link
                            // if so, then the link must be bilocation or bilevel
                            if (matchStrongWeak == StrongWeakType.Strong)
                            {
                                bCanExtend = (testCellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                                             (testCellLinkX.CellLinkClass == CellLinkClass.Bilevel);
                            }
                            if (bCanExtend)
                            {
                                RecordEvent(listAndList, masterStopwatch.Elapsed, 23, ref eventCount);
        
                                bool bIsAllowed = IsAllowedVersion4(stringDepth, strongWeakList, testLinkXStrongWeak, cellLinkXs);
                                RecordEvent(listAndList, masterStopwatch.Elapsed, 24, ref eventCount);
        
                                if (bIsAllowed)
                                {
                                    // strongWeakElementsToConcatentate.Add(
                                    //     new StrongWeakElement(testCellLinkXIndex, matchStrongWeak));
                                    strongWeakElementsToConcatentate.Add(testLinkXStrongWeak);

                                    if (bDoTellAICC8)
                                    {
                                        JWriteLine(string.Format("{0}    Match {1}",
                                            stringDepth,
                                            EncodeStrongWeakElement(
                                                strongWeakElementsToConcatentate[strongWeakElementsToConcatentate.Count - 1],
                                                cellLinkXs)));
                                    }
                                }
                            }
                        }
                    }
                    else  //if ((int) testLinkXStrongWeak.StrongWeak == (int) notmatchStrongWeak)
                    {
                        // testStrongLinkStrongWeak.StrongWeak matches notmatchStrongWeak
                        for (int vv = 0; vv < 9; vv++)
                        {
                            if (FirstCellFromCellLinkX(testCellLinkX).Maybe[vv])
                            {
                                // does the first cell met nonmatch criteria
                                // that is
                                // -  the value is a possibe for a non matching cell
                                //    namely the value of the testCellLinkX is a non
                                //    matching value of the cell
                                if ((vv != valueToMatch) && (vv == FirstValueFromCellLinkX(testCellLinkX)))
                                {
                                    // are we lookingfor a strong link
                                    // if so, then the link must be bilocation or bilevel
                                    bool bCanExtend = true;
                                    if (notmatchStrongWeak == StrongWeakType.Strong)
                                    {
                                        bCanExtend = (testCellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                                                     (testCellLinkX.CellLinkClass == CellLinkClass.Bilevel);
                                    }
                                    if (bCanExtend)
                                    {
                                        if (IsAllowedVersion4(stringDepth, strongWeakList, testLinkXStrongWeak, cellLinkXs))
                                        {
                                            // strongWeakElementsToConcatentate.Add(
                                            //     new StrongWeakElement(testCellLinkXIndex, notmatchStrongWeak));
                                            strongWeakElementsToConcatentate.Add(testLinkXStrongWeak);

                                            if (bDoTellAICC8)
                                            {
                                                JWriteLine(string.Format("{0} No Match {1}",
                                                    stringDepth,
                                                    EncodeStrongWeakElement(
                                                        strongWeakElementsToConcatentate[strongWeakElementsToConcatentate.Count - 1],
                                                        cellLinkXs)));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            RecordEvent(listAndList, masterStopwatch.Elapsed, 22, ref eventCount);
        
            return strongWeakElementsToConcatentate;
        }

        private bool IsAllowedVersion4(
            string stringDepth,
            StrongWeakList strongWeakList,
            StrongWeakElement strongWeakElement,
            List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL            
            TrackCall("IsAllowedVersion4");
#endif            

            StringBuilder sb = new StringBuilder();
            if (bDoTellAICC8)
            {
                sb.Append(stringDepth);

                sb.Append("  IsAllowed");
                for (int ii = 0; ii < strongWeakList.Count; ii++)
                {
                    sb.Append(string.Format(" {0} {1}",
                        strongWeakList[ii].Value,
                        Enum.GetName(typeof(StrongWeakType), strongWeakList[ii].StrongWeak)));
                }
                sb.Append(string.Format(" {0}", EncodeStrongWeakList(strongWeakList, cellLinkXs)));
                sb.Append(string.Format(" {0} {1}",
                    Enum.GetName(typeof(StrongWeakType), strongWeakElement.StrongWeak),
                    EncodeStrongWeakElement(strongWeakElement, cellLinkXs)));
            }

            bool bStrongWeak =
                ((strongWeakList[strongWeakList.Count - 1].StrongWeak == StrongWeakType.Strong) &&
                 (strongWeakElement.StrongWeak == StrongWeakType.Weak));

            bool bWeakStrong =
                ((strongWeakList[strongWeakList.Count - 1].StrongWeak == StrongWeakType.Weak) &&
                 (strongWeakElement.StrongWeak == StrongWeakType.Strong));

            return bWeakStrong || bStrongWeak;
        }

        // returns true if the cell was found as the second cell of
        // any CellLinkX in the chain
        private bool FoundCellInChainVersion4(
            int cellIndex,
            StrongWeakList strongWeakList,
            List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("FoundCellInChainVersion4");
#endif            
            // do not compare testCellLinkX to firstCellLinkX
            for (int ii = 0; ii < strongWeakList.Count; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[strongWeakList[ii].Value];
                if (cellIndex == CellFromCellLinkX(cellLinkX).Location)
                {
                    return true;
                }
            }
            return false;
        }
    }
}

