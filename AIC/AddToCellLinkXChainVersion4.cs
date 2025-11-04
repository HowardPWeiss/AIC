//#define TRACK_CALL
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        // Encapsulate the link and whether the link is strong or weak
        private List<StrongWeakList> AddToCellLinkXChainVersion4(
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
#if TRACK_CALL            
            TrackCall("AddToCellLinkXChainVersion4");
#endif

            List<StrongWeakElement> test1 = preallocatedOriginalCandidates;
            List<StrongWeakList> test2 = preallocatedTempChains;
            List<StrongWeakElement> test3 = preallocatedCandidates1;
            List<int> test4 = preallocatedCellLinkXIndices;
            List<Contradiction> test5 = preallocatedContradictions;
            List<StrongWeakElement> test6 = preallocatedCandidates2;
            Dictionary<int, List<YesNoValue>> test8 = preallocatedFoundCellsDictionary;
          
            string stringDepth = EncodeDepth(depth);
            eventCount = 0;

           

            // JWriteLine(string.Format("{0}AddToCellLinkXChainVersion4 Recurse {1} {2} {3}",
            //     stringDepth,
            //     bRecurse,
            //     EncodeListOfStrongWeakElements(cellLinkXChain),
            //     EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));


            RecordEvent(listAndList, masterStopwatch.Elapsed, 1, ref eventCount);
            List<StrongWeakList> preserveTempXChains = preallocatedTempChains;  // new List<StrongWeakList>();
            RecordEvent(listAndList, masterStopwatch.Elapsed, 2, ref eventCount);

      
            string testKey1 = EncodeStrongWeakList(cellLinkXChain, cellLinkXs).Substring(1);
            string testKey = testKey1.Replace("not", "");
            // enable report of chain extension and details of chain extension
            bDoTellAICC4 = IsKeyOfInterest(testKey);
            // disable report of details of chain extension
            bDoTellAICC4 = false;
            //bDoTellAICC4 = true;

#if DEBUG_CHAIN
#if SHOW_CHAIN_FORMATION_IN_DETAIL
            bDoTellAICC4 = true;
            bDoTellAICC10 = true;      // turn off display candidates
            bDoTellAICC11 = true;
#endif

            // C7
            // int [] desiredLinks = {72, 165, 127, 11, 4, 28};
            // I7
            // int [] desiredLinks = {Candidates to extend231, 85, 80, 190, 208};
            // D4
            // int [] desiredLinks = {80, 190, 201, 95, 77};
            // D4
            // int [] desiredLinks = {84, 230, 209, 191, 81};
            // H7
            // int [] desiredLinks = {793, 707, 702, 663, 658};
            // Exemplar 3 with bilevel and multilevel

            // strongWeakList[988]  1105 1100 1097 941 938 947 954 889 882 979  S 
            // not4-[H7-H6]-4-[H6-H6]-not7-[H6-H4]-7-[H4-F4]-not7-[F4-F6]-7-[F6-F6]-not0-[F6-F8]-0-[F8-E9]-not0-[E9-G9]-0-[G9-G2]-not0
            int [] desiredLinks = {1105, 1100, 1097, 941, 938, 947, 954, 889, 882, 1060};

            int linksToTest = cellLinkXChain.Count;
            if (linksToTest > desiredLinks.Length)
            {
                linksToTest = desiredLinks.Length;
            }

            for (int ii = 0; ii < linksToTest; ii++)
            {
                if (cellLinkXChain[ii].Value != desiredLinks[ii])
                {
                    // JWriteLine(string.Format("{0}cellLinkXChains[{1}] {2} != desiredLinks[{1}] {3}",
                    //     stringDepth, ii, cellLinkXChain[ii].Value, desiredLinks[ii]));
                    return preserveTempXChains;
                }
            }

            StringBuilder linksTested = new StringBuilder();
            for (int ii = 0; ii < linksToTest; ii++)
            {
                linksTested.Append(string.Format(" {0}", desiredLinks[ii]));
            }
            JWriteLine(string.Format("{0}MatchLinks {1} links {2}", stringDepth, linksToTest, linksTested.ToString()));

            bDoTellAICC10 = false;
            if (linksToTest >= 9)
            {
                bDoTellAICC10 = true;
            }
#endif

            if (bDoTellAICC4 || bDoTellAICC10)
            {
                JWriteLine(string.Format("\n{0}AddToCellLinkXChain {1} {2}",
                    stringDepth,
                    EncodeListOfStrongWeakElements(cellLinkXChain),
                    EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));
            }

            if (bDoTellAICC4)
            {
                JWriteLine(string.Format("{0} AddToCellLinkXChain - Current Chain", stringDepth));
                for (int ii = 0; ii < cellLinkXChain.Count; ii++)
                {
                    JWriteLine(string.Format("{0} Link[{1}] CellLinkX[{2}] {3}",
                        stringDepth,
                        ii,
                        cellLinkXChain[ii].Value,
                        EncodeStrongWeakElement(cellLinkXChain[ii], cellLinkXs)));
                }
            }

            StrongWeakElement lastCellLinkXElement = cellLinkXChain[cellLinkXChain.Count - 1];
            CellLinkX lastCellLinkX = cellLinkXs[lastCellLinkXElement.Value];
            Cell cellToMatch = CellFromCellLinkX(lastCellLinkX);
            int valueToMatch = ValueFromCellLinkX(lastCellLinkX);

            if (bDoTellAICC8)
            {
                JWriteLine(string.Format("{0}  cellLinkXChainStrongWeak[{1}] {2}",
                    stringDepth, cellLinkXChain.Count, EncodeStrongWeakElement(lastCellLinkXElement, cellLinkXs)));

                JWriteLine(string.Format("{0}  cell to match {1} {2} Value {3} StrongWeak {4}",
                    stringDepth,
                    cellToMatch.Location,
                    cellToMatch.RowAndCol,
                    valueToMatch,
                    EncodeStrongWeakType(lastCellLinkXElement.StrongWeak)));
            }

            List<StrongWeakElement> candidates = preallocatedCandidates1;  //new List<StrongWeakElement>();
            RecordEvent(listAndList, masterStopwatch.Elapsed, 3, ref eventCount);
        

            // a candidate link has a first (direction =+ 0) or second cell (direction == 1) matching the last cell of the current link
            // if the last link was strong, then the candidate is weak (NB: strong links are "surrogate weak links")
            // if the last link was weak, then the next link must be strong

            // key in cellLinkXDictionary is 2 * (9 * cellIndex + cellValue) + kk
            //  where StrongWeakType strongWeakType = (kk == 0) ? StrongWeakType.Strong : StrongWeakType.Weak;
            //
            //  cellIndex == cellToMatch.Location
            //  cellValue == valueToMatch
            //  kk = StrongWeakType comes from last element in cellLinkXChain (a StrongWeakElement)

            // StrongWeakType of next link is opposite of StrongWeakType of last link
            StrongWeakType lastStrongWeak = cellLinkXChain[cellLinkXChain.Count - 1].StrongWeak;
            StrongWeakType nextStrongWeak = (lastStrongWeak == StrongWeakType.Strong)
                ? StrongWeakType.Weak
                : StrongWeakType.Strong;

            int dictionaryKey =
                2 * (9 * cellToMatch.Location + valueToMatch) + (int)nextStrongWeak;
            List<int> cellLinkXIndices = preallocatedCellLinkXIndices;  //new List<int>();
           
            RecordEvent(listAndList, masterStopwatch.Elapsed, 4, ref eventCount);        
            try
            {
                RecordEvent(listAndList, masterStopwatch.Elapsed, 14, ref eventCount);
                cellLinkXIndices = cellLinkXDictionary[dictionaryKey];
                RecordEvent(listAndList, masterStopwatch.Elapsed, 15, ref eventCount);
            }
            catch (Exception ex)
            {
                JWriteLine(string.Format(
                    "{0}Could not find dictionaryKey {1} cellIndex {2} cellValue {3} StrongWeak {4} {5}",
                    stringDepth,
                    dictionaryKey,
                    cellToMatch.Location,
                    valueToMatch,
                    (int)nextStrongWeak,
                    Enum.GetName(typeof(StrongWeakType), nextStrongWeak)));
                return preserveTempXChains;
            }
 
            if (bDebugVersion4)
            {
                JWriteLine(string.Format(
                    "{0}dictionaryKey {1} cellIndex {2} cellValue {3} StrongWeak {4} {5}",
                    stringDepth,
                    dictionaryKey,
                    cellToMatch.Location,
                    valueToMatch,
                    (int)nextStrongWeak,
                    Enum.GetName(typeof(StrongWeakType), nextStrongWeak)));

                JWriteLine(string.Format("{0} cellLinkXs.Count {1} cellLinkIndices.Count {2}",
                    stringDepth,
                    cellLinkXs.Count,
                    cellLinkXIndices.Count));

                JWriteLine(string.Format("{0}cellToMatch {1} {2} valueToMatch {3} StrongWeak {4} {5}",
                    stringDepth,
                    cellToMatch.Location,
                    cellToMatch.RowAndCol,
                    valueToMatch,
                    nextStrongWeak,
                    Enum.GetName(typeof(StrongWeakType), nextStrongWeak)));

                for (int iii = 0; iii < cellLinkXIndices.Count; iii++)
                {
                    JWriteLine(string.Format("{0}cellLinkIndices[{1}] cellLinkX[{2}] {3}",
                        stringDepth,
                        string.Format("{0}", iii).PadLeft(3),
                        cellLinkXIndices[iii],
                        EncodeCellLinkXByDirection(cellLinkXs[cellLinkXIndices[iii]])));
                }
            }

            //for (int ii = 0; ii < cellLinkXs.Count; ii++)
            //{

            for (int iii = 0; iii < cellLinkXIndices.Count; iii++)
            {
                int ii = cellLinkXIndices[iii];
                CellLinkX testCellLinkX = cellLinkXs[ii];

                if (bDebugVersion4)
                {
                    JWriteLine(string.Format("{0}testCellLInkX = cellLinkIndices[{1}] cellLinkX[{2}] {3}",
                        stringDepth,
                        string.Format("{0}", iii).PadLeft(3),
                        ii,
                        EncodeCellLinkXByDirection(cellLinkXs[ii])));
                }

                RecordEvent(listAndList, masterStopwatch.Elapsed, 5, ref eventCount);


                List<StrongWeakElement> strongWeakElementsToConcatenate = CanConcatentateCellXVersion4(
                    stringDepth,
                    testCellLinkX,
                    cellLinkXChain,
                    ii,
                    cellToMatch,
                    valueToMatch,
                    masterStopwatch,
                    events,
                    ref eventCount,
                    preallocatedStrongWeakElementsToConcatenate,
                    preallocatedMatchStates
#if !NO_LIST_YESNOVALUE
                    ,
                    listAndList
#endif
                   );

                RecordEvent(listAndList, masterStopwatch.Elapsed, 6, ref eventCount);



                for (int jj = 0; jj < strongWeakElementsToConcatenate.Count; jj++)
                {
                    if (bDoTellAICC8)
                    {
                        JWriteLine(string.Format("{0}  strongWeakElementsToConcatentate[{1}] {2}",
                            stringDepth,
                            jj,
                            EncodeStrongWeakElement(strongWeakElementsToConcatenate[jj], cellLinkXs)));
                    }
                    candidates.Add(strongWeakElementsToConcatenate[jj]);
                }
                RecordEvent(listAndList, masterStopwatch.Elapsed, 7, ref eventCount);
        
            }

            // List candidates
            if (bDoTellAICC10)
            {
                JWriteLine(string.Format("{0}  {1} Candidates to extend chain before removal {2} {3}",
                    stringDepth,
                    candidates.Count,
                    EncodeListOfStrongWeakElements(cellLinkXChain),
                    EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));

                for (int ii = 0; ii < candidates.Count; ii++)
                {
                    string encodeAddCandidate = EncodeAddCandidateVersion4(
                        lastCellLinkXElement,
                        candidates,
                        ii,
                        cellLinkXs);

                    JWriteLine(string.Format("{0}  {1}", stringDepth, encodeAddCandidate));
                }
            }
            RecordEvent(listAndList, masterStopwatch.Elapsed, 8, ref eventCount);
        
            List<StrongWeakElement> originalCandidates = preallocatedOriginalCandidates; //,new List<StrongWeakElement>();
            for (int ii = 0; ii < candidates.Count; ii++)
            {
                originalCandidates.Add(candidates[ii]);
            }
            RecordEvent(listAndList, masterStopwatch.Elapsed, 9, ref eventCount);


            // remove non-unique links
            candidates = preallocatedCandidates2;  //new List<StrongWeakElement>();

            if (bDoTellAICC4)
            {
                JWriteLine(string.Format("{0}  Remove equivalent links", stringDepth));
            }

            RecordEvent(listAndList, masterStopwatch.Elapsed, 10, ref eventCount);
            
            for (int ii = 0; ii < originalCandidates.Count; ii++)
            {
                bool bAlreadyInChain =
                    CellLinkXAlreadyInChain(
                        depth,
                        originalCandidates[ii].Value,
                        cellLinkXChain,
                        cellLinkXs);

                if (bDoTellAICC10)
                {
                    JWriteLine(string.Format("{0}bAlreadyInChain {1} = CellLinkXAlreadyInChain(depth, originalCandidates[{2}].Value {3}\n{0}  cellLinkXChain {3} {4}\n{0} cellLinkXs)",
                        stringDepth,
                        bAlreadyInChain,
                        ii,
                        originalCandidates[ii].Value,
                        EncodeListOfStrongWeakElements(cellLinkXChain),
                        EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));
                }

                if (bCheckSameCellDifferentValueInChain)
                {
                    bAlreadyInChain |= SameCellDifferentValueInChain(
                        depth,
                        originalCandidates[ii].Value,
                        cellLinkXChain,
                        cellLinkXs);
                }

                if (!bAlreadyInChain)
                {
                    candidates.Add(originalCandidates[ii]);
                }
            }

            RecordEvent(listAndList, masterStopwatch.Elapsed, 11, ref eventCount);
                    
            // List candidates

            if (bDoTellAICC10)
            {
                JWriteLine(string.Format("{0}  {1} Candidates to extend chain after removal", stringDepth, candidates.Count));
                for (int ii = 0; ii < candidates.Count; ii++)
                {
                    string encodeAddCandidate = EncodeAddCandidateVersion4(
                        lastCellLinkXElement,
                        candidates,
                        ii,
                        cellLinkXs);

                    JWriteLine(string.Format("{0}{1}",
                        stringDepth,
                        encodeAddCandidate));
                }
            }

            RecordEvent(listAndList, masterStopwatch.Elapsed, 12, ref eventCount);

            // Add candidates one at a time
            for (int ii = 0; ii < candidates.Count; ii++)
            {

                RecordEvent(listAndList, masterStopwatch.Elapsed, 32, ref eventCount);


                StrongWeakList tempCellLinkXChain;
                if (cellLinkXChain.ListAndList is null)
                {
                    tempCellLinkXChain = new StrongWeakList(cellLinkXChain.StrongWeak);
                }
                else
                {
                    tempCellLinkXChain = cellLinkXChain.ListAndList.GetStrongWeakList(cellLinkXChain.StrongWeak);
                }

                RecordEvent(listAndList, masterStopwatch.Elapsed, 33, ref eventCount);



                // JWriteLine(string.Format("StrongWeakList {0} {1}",
                //         EncodeListOfStrongWeakElements(tempCellLinkXChain),
                //         EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));

                // tempCellLinkXChain.Capacity = cellLinkXChain.Count + 1;

                // attach List<Contradiction> to StrongWeakList created when candidate is 
                // added to the list
                tempCellLinkXChain.Contradictions = preallocatedContradictions;  //new List<Contradiction>();

                RecordEvent(listAndList, masterStopwatch.Elapsed, 34, ref eventCount);


                for (int jj = 0; jj < cellLinkXChain.Count; jj++)
                {

                    tempCellLinkXChain.Add(cellLinkXChain[jj]);
                }

                RecordEvent(listAndList, masterStopwatch.Elapsed, 35, ref eventCount);




                // JWriteLine(string.Format("StrongWeakList {0} {1}",
                //     EncodeListOfStrongWeakElements(tempCellLinkXChain),
                //     EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));


                // JWriteLine(string.Format("{0}tempCellLinkXChain Count {1} Capacity {2}",
                //     stringDepth,
                //     tempCellLinkXChain.Count,
                //     tempCellLinkXChain.Capacity));

#if DEBUG_CHAINS
                bool bOfInterest = false;
                if (tempCellLinkXChain.Count >= 9)
                {
                    bOfInterest =
                        (tempCellLinkXChain[0].Value == 1105) &&
                        (tempCellLinkXChain[1].Value == 1100) &&
                        (tempCellLinkXChain[2].Value == 1097) &&
                        (tempCellLinkXChain[3].Value == 941) &&
                        (tempCellLinkXChain[4].Value == 938) &&
                        (tempCellLinkXChain[5].Value == 947) &&
                        (tempCellLinkXChain[6].Value == 954) &&
                        (tempCellLinkXChain[7].Value == 889) &&
                        (tempCellLinkXChain[8].Value == 882);

                    if (tempCellLinkXChain.Count > 9)
                    {
                        bOfInterest &= (tempCellLinkXChain[9].Value == 1060);
                    }
                }
                if (bOfInterest)
                {
                    JWriteLine(string.Format("{0}Before Add tempCellLinkXChain {1} {2}",
                        stringDepth,
                        EncodeListOfStrongWeakElements(tempCellLinkXChain),
                        EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));
                }
                if (bDoTellAICC4 || bOfInterest)
#endif
#if !DEBUG_CHAINS
                if (bDoTellAICC4)
#endif                
                {
                    JWriteLine(string.Format("{0}   Add Candidate[{1}] Index {2} {3}",
                        stringDepth,
                        ii,
                        candidates[ii].Value,
                        EncodeStrongWeakElement(candidates[ii], cellLinkXs)));
                }
                tempCellLinkXChain.Add(candidates[ii]);


                bool bTerminateTheChain = false;

                // terminate the chain if there is a contradiction
                bTerminateTheChain = IsContradictionInStrongWeakList(tempCellLinkXChain);
                RecordEvent(listAndList, masterStopwatch.Elapsed, 36, ref eventCount);

                if (bTerminateTheChain)
                {
                    Console.WriteLine(string.Format("AddToCellLinkXChain Terminated Chain Inuse {0} {1} {2}",
                        string.Format("{0}", tempCellLinkXChain.Inuse).PadLeft(5),
                        EncodeListOfStrongWeakElements(tempCellLinkXChain),
                        EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));
                }

                if (bTerminateTheChain)
                    {
                        JWriteLine(string.Format("{0}TerminateChainDueToContradiction", stringDepth));
                        JWriteLine(string.Format("{0} {1} {2}",
                            stringDepth,
                            EncodeListOfStrongWeakElements(tempCellLinkXChain),
                            EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));
                    }

#if DEBUG_CHAINS
                if (bDoTellAICC10)
                {
                    if (tempCellLinkXChain[9].Value == 1060)
                    {
                    }
                }
#endif

      
                RecordEvent(listAndList, masterStopwatch.Elapsed, 37, ref eventCount);

                if (!bTerminateTheChain)
                {
                    // end the chain if it is a loop 
                    // and cell value is the same
                    StrongWeakElement firstElementA = tempCellLinkXChain[0];
                    CellLinkX firstCellLinkXA = cellLinkXs[firstElementA.Value];
                    int firstCellIndexA = FirstCellFromCellLinkX(firstCellLinkXA).Location;
                    int firstCellValueA = FirstValueFromCellLinkX(firstCellLinkXA);

                    StrongWeakElement lastElementA = tempCellLinkXChain[tempCellLinkXChain.Count - 1];
                    CellLinkX lastCellLinkXA = cellLinkXs[lastElementA.Value];
                    int lastCellIndexA = CellFromCellLinkX(lastCellLinkXA).Location;
                    int lastCellValueA = ValueFromCellLinkX(lastCellLinkXA);


                        

                    bTerminateTheChain =
                        (firstCellIndexA == lastCellIndexA) &&
                        (firstCellValueA == lastCellValueA);

                    // Mark unterminated chains in use
                    tempCellLinkXChain.Inuse = !bTerminateTheChain;

                    

                    if (bDoTellAICC10)
                    {
                        JWriteLine(string.Format(
                            "{0}bTerminateTheChain {1} (firstCellIndexA {2} {3}  == lastCellIndexA {4} {5}) && (firstCellValueA {6} == lastCellValueA {7})",
                            stringDepth,
                            bTerminateTheChain,
                            lastCellIndexA,
                            _cells[lastCellIndexA].RowAndCol,
                            firstCellValueA,
                            _cells[firstCellValueA].RowAndCol,
                            firstCellValueA,
                            lastCellValueA));
                    }

                    tempCellLinkXChain.Contradictions = FindContradictionsInList(
                        tempCellLinkXChain, cellLinkXs);
                    if (tempCellLinkXChain.Contradictions.Count != 0)
                    {
                        if (IsChainUnique(tempCellLinkXChain, cellLinkXs))
                        {
                            // JWriteLine(string.Format("Found Contradiction {0} Chain[{1}] {2} {3}",
                            //     string.Format("{0}", uniqueBilevelChains.Count - 1).PadLeft(4),
                            //     string.Format("{0}", bilevelChains.Count).PadLeft(4),
                            //     EncodeListOfStrongWeakElements(cellLinkXChain),
                            //     EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));

                            AddToBilevelChains(tempCellLinkXChain, cellLinkXs);
                        }
                    }
                }

                RecordEvent(listAndList, masterStopwatch.Elapsed, 38, ref eventCount);
 
#if OLD_BILEVEL_CHAINS
                if (bTerminateTheChain)
                {
                    AddToBilevelChains(tempCellLinkXChain, cellLinkXs);
                    totalTerminatedChains++;
                }
#endif

                    // the added cell was not a bilevel cell, try to extend the chain
                    // recursively
                    if (!bTerminateTheChain)
                    {
                        bool bAllCellsUnique = AllCellsUnique(
                            "",
                            tempCellLinkXChain,
                            cellLinkXs,
                            masterStopwatch,
                            events,
                            ref eventCount,
                            preallocatedFoundCellsDictionary
#if !NO_LIST_YESNOVALUE
                            ,
                            listAndList
#endif
                            );

                        if (bAllCellsUnique)
                        {
                            if (bRecurse)
                            {
                                // JWriteLine(string.Format("{0}AddToCellLinkXChainVersion4 Recurse", stringDepth));
                                List<StrongWeakList> notused = AddToCellLinkXChainVersion4(
                                    depth + 1,
                                    tempCellLinkXChain,
                                    // cellXLinksBilevel,
                                    // cellXLinksBilocation,
                                    // cellXLinksWeak,
                                    // cellXLinksMultilevel,
                                    cellLinkXs,
                                    true,
                                    bRecurse,
                                    masterStopwatch,
                                    events,
                                    ref eventCount,
                                    preallocatedOriginalCandidates,
                                    preallocatedTempChains,
                                    preallocatedCandidates1,
                                    preallocatedCellLinkXIndices,
                                    preallocatedContradictions,
                                    preallocatedCandidates2,
                                    preallocatedMatchStates,
                                    preallocatedFoundCellsDictionary,
                                    preallocatedStrongWeakElementsToConcatenate
#if !NO_LIST_YESNOVALUE
                                    ,
                                    listAndList
#endif
                                );
                            }
                            else
                            {
                                // JWriteLine(string.Format("{0}preserveTempXChains[{1}] {2} {3}",
                                //     stringDepth,
                                //     string.Format("{0}", preserveTempXChains.Count).PadLeft(3),
                                //     EncodeListOfStrongWeakElements(tempCellLinkXChain),
                                //     EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));
                                preserveTempXChains.Add(tempCellLinkXChain);
                            }

                            if (bDoTellAICC4)
                            {
                                JWriteLine(string.Format("{0}  AfterAddToCellLinkXChain {1} {2}",
                                    stringDepth,
                                    EncodeListOfStrongWeakElements(tempCellLinkXChain),
                                    EncodeStrongWeakList(tempCellLinkXChain, cellLinkXs)));
                            }
                        }
                    }

                RecordEvent(listAndList, masterStopwatch.Elapsed, 39, ref eventCount);
        
            }

        
            RecordEvent(listAndList, masterStopwatch.Elapsed, 13, ref eventCount);
                    

#if FOUND_CHAIN
            if (candidates.Count == 0)
            {
                foundChainCount++;

                string encoded = EncodeStrongWeakList(cellLinkXChain, cellLinkXs);
                if (bDoTellAICC2)
                {
                    JWriteLine(string.Format("[{0}] {1}", foundChainCount, encoded));
                }

                if (foundChainHash.Contains(encoded))
                {
                    if (bDoTellAICC6)
                    {
                        JWriteLine(string.Format("Duplicate Hash {0}", encoded));
                    }
                }
                else
                {
                    foundChainHash.Add(encoded);
                }

                if (cellLinkXChain.Count > foundChainMaxLength)
                {
                    foundChainMaxLength = cellLinkXChain.Count;
                }
                if (cellLinkXChain.Count < maxLengthHistogramSize - 1)
                {
                    foundChainBySize[cellLinkXChain.Count]++;
                }
                else
                {
                    foundChainBySize[maxLengthHistogramSize - 1]++;
                }

            }
#endif

            if (bDoTellAICC10)
            {
            }
    
            return preserveTempXChains;
        }

        private string EncodeAddCandidateVersion4(
            StrongWeakElement lastCellLinkXElement,
            List<StrongWeakElement> candidates,
            int ii,
            List<CellLinkX> cellLinkXs)
        {
            TrackCall("EncodeAddCandidateVersion4");
            StringBuilder sb = new StringBuilder();
            sb.Append("  ");

            Cell theCell = CellFromCellLinkX(cellLinkXs[lastCellLinkXElement.Value]);

            sb.Append(string.Format("Candidate[{0}] Last {1} Cell {2} Values",
                string.Format("{0}", ii).PadLeft(2),
                EncodeStrongWeakElement(lastCellLinkXElement, cellLinkXs),
                theCell.RowAndCol));

            for (int vv = 0; vv < 9; vv++)
            {
                if (theCell.Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            sb.Append(string.Format(" Concatenate CellLinkX[{0}] {1}",
                string.Format("{0}", candidates[ii].Value).PadLeft(3),
                EncodeStrongWeakElement(candidates[ii], cellLinkXs)));
            return sb.ToString();
        }  
        
                 
    }
}
