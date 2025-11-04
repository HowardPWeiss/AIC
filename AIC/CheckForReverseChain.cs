#define TRACK_CALL
//#define DEBUG_CONTAINS_KEY

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public static bool bTellCRC = false;

        // An attempt to speed up AIC
        // Observatopn - contradiction chains are always odd in length
        // The algorithm finds both the forward and the backward chain
        //
        // For WXYZwing Exemplar 1, the algorithm find the following chains
        //
        // First execution of AIC
        //
        // 139 129 132 166 264 410 412 401 341 336 157  S not8-[B6-B3]-8-[B3-B3]-not0-[B3-B9]-0-[B9-C7]-not0-[C7-F7]-0-[F7-F8]-not0-[F8-F8]-1-[F8-F6]-not1-[F6-D6]-1-[D6-D6]-not8-[D6-B6]-8
        // Contradictions: Cell [B6] Value 7
        // 156 337 340 400 413 411 265 167 133 128 138  S not8-[B6-D6]-8-[D6-D6]-not1-[D6-F6]-1-[F6-F8]-not1-[F8-F8]-0-[F8-F7]-not0-[F7-C7]-0-[C7-B9]-not0-[B9-B3]-0-[B3-B3]-not8-[B3-B6]-8
        // Contradictions: Cell [B6] Value 7
        // 156 337 340 400 413 411 265 167 160 149 146  S not8-[B6-D6]-8-[D6-D6]-not1-[D6-F6]-1-[F6-F8]-not1-[F8-F8]-0-[F8-F7]-not0-[F7-C7]-0-[C7-B9]-not0-[B9-B9]-7-[B9-B6]-not7-[B6-B6]-8
        // Contradictions: Cell [B6] Value 7  
        //
        // Second execution of AIC
        //
        // 404 490 496 259 233 223 234 338 398  S not3-[G5-I5]-3-[I5-I5]-not4-[I5-I6]-4-[I6-D6]-not4-[D6-D2]-4-[D2-D2]-not0-[D2-G2]-0-[G2-G5]-not0-[G5-G5]-3
        // Contradictions: Cell [G5] Value 0 

#if DEBUG_CRC
        int[] indices01 = new int[] { 139, 129, 132, 166, 264, 410, 412, 401, 341, 336, 157 };
        int[] indices02 = new int[] { 156, 337, 340, 400, 413, 411, 265, 167, 133, 128, 138 };     
#endif
        private StrongWeakList? CheckForReverseChains(List<StrongWeakList> strongWeakLists, List<CellLinkX> cellLinkXs)
        {
#if TRACK_CALL
            TrackCall("CheckForReverseChains");
#endif
        
#if DEBUG_CRC
            StringBuilder sb1 = new StringBuilder();
            for (int ii = 0; ii < indices01.Length; ii++)
            {
                sb1.Append(string.Format(" {0}", indices01[ii]));
            }
            JWriteLine(string.Format("indices01 {0}", sb1.ToString()));
            sb1.Clear();
            for (int ii = indices01.Length - 1; ii >= 0;  ii--)
            {
                sb1.Append(string.Format(" {0}", (indices01[ii] ^ 1)));
            }
            JWriteLine(string.Format("indices01 reverse {0}", sb1.ToString()));
            sb1.Clear();
            for (int ii = 0; ii < indices02.Length; ii++)
            {
                sb1.Append(string.Format(" {0}", indices02[ii]));
            }
            JWriteLine(string.Format("indices02 {0}", sb1.ToString()));
            sb1.Clear();
            for (int ii = indices02.Length - 1; ii >= 0;  ii--)
            {
                sb1.Append(string.Format(" {0}", (indices02[ii] ^ 1)));
            }
            JWriteLine(string.Format("indices02 reverse {0}", sb1.ToString()));
#endif

#if DEBUG_CRC
            var timerReverseChains = new System.Diagnostics.Stopwatch();
            timerReverseChains.Start();
            // generate a reverse dictionary of all chains
            // key is the index of the last CellLInkX
            // value is the index of the strong weak link ending in that CellLinkX
#endif            
            Dictionary<StrongWeakElement, List<int>> reverseDictionary = new Dictionary<StrongWeakElement, List<int>>();
            for (int ii = 0; ii < strongWeakLists.Count; ii++)
            {
                int index = strongWeakLists[ii].Count - 1;

#if DEBUG_CRC
                bool bMatch0 = true;
                bool bMatch1 = true;
                bool bMatch2 = true;
                bool bMatch3 = true;
                for (int jj = 0;
                     (jj < strongWeakLists[ii].Count) && (bMatch0 || bMatch1 || bMatch2 || bMatch3);
                     jj++)
                {
                    bMatch0 = (strongWeakLists[ii][jj].Value == indices01[jj]);
                    // Debug Code
                    // if ((ii == 154) || (ii == 172) || (ii == 274))
                    // {
                    //     JWriteLine(string.Format("strongWeakList[{0}] bMatch0 {1} source index value {2} {3} target {4} {5}",
                    //         string.Format("{0}", ii).PadLeft(4),
                    //         bMatch0,
                    //         jj,
                    //         strongWeakLists[ii][jj].Value,
                    //         jj,
                    //         indices01[jj]));
                    // }
                    if (jj < strongWeakLists[ii].Count - 1)
                    {
                        bMatch1 = (strongWeakLists[ii][strongWeakLists[ii].Count - jj - 1].Value == (indices01[jj] ^ 1));
                        // Debug code
                        // if ((ii == 154) || (ii == 172) || (ii == 274))
                        // {
                        //     JWriteLine(string.Format("strongWeakList[{0}] bMatch1 {1} source index value {2} {3} target {4} {5}",
                        //         string.Format("{0}", ii).PadLeft(4),
                        //         bMatch1,
                        //         strongWeakLists[ii].Count - jj - 1,
                        //         strongWeakLists[ii][strongWeakLists[ii].Count - jj - 1].Value,
                        //         jj,
                        //         (indices01[jj] ^ 1)));
                        // }
                    }
                    bMatch2 = (strongWeakLists[ii][jj].Value == indices02[jj]);
                    // Debug code
                    // if ((ii == 154) || (ii == 172) || (ii == 274))
                    // {
                    //     JWriteLine(string.Format("strongWeakList[{0}] bMatch2 {1} source index value {2} {3} target {4} {5}",
                    //         string.Format("{0}", ii).PadLeft(4),
                    //         bMatch2,
                    //         jj,
                    //         strongWeakLists[ii][jj].Value,
                    //         jj,
                    //         indices02[jj]));
                    // }

                    if (jj < strongWeakLists[ii].Count - 1)
                    {
                        bMatch3 = (strongWeakLists[ii][strongWeakLists[ii].Count - jj - 1].Value == (indices02[jj] ^ 1));
                        // Debug code
                        // if ((ii == 154) || (ii == 172) || (ii == 274))
                        // {
                        //     JWriteLine(string.Format("strongWeakList[{0}] bMatch3 {1} source index value {2} {3} target {4} {5}",
                        //         string.Format("{0}", ii).PadLeft(4),
                        //         bMatch3,
                        //         strongWeakLists[ii].Count - jj - 1,
                        //         strongWeakLists[ii][strongWeakLists[ii].Count - jj - 1].Value,
                        //         jj,
                        //         (indices02[jj] ^ 1)));
                        // }
                    }
                }

                if (bMatch0)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int jj = 0; jj < strongWeakLists[ii].Count; jj++)
                    {
                        sb.Append(string.Format(" {0}", indices01[jj]));
                    }
                    JWriteLine(string.Format(
                        "strongWeakList[{0}] {1} matches indices01 {2}",
                        string.Format("{0}", ii).PadLeft(4),
                        EncodeListOfStrongWeakElements(strongWeakLists[ii]),
                        sb.ToString()));
                }
                if (bMatch1)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int jj = 0; jj < strongWeakLists[ii].Count - 1; jj++)
                    {
                        sb.Append(string.Format(" {0}", indices01[jj] ^ 1));
                    }
                    JWriteLine(string.Format(
                        "strongWeakLists[{0}] {1} matches indices01 reverse {2}",
                        string.Format("{0}", ii).PadLeft(4),
                        EncodeListOfStrongWeakElements(strongWeakLists[ii]),
                        sb.ToString()));
                }
                if (bMatch2)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int jj = 0; jj < strongWeakLists[ii].Count; jj++)
                    {
                        sb.Append(string.Format(" {0}", indices02[jj]));
                    }
                    JWriteLine(string.Format(
                        "stringWeakList[{0}] {1} matches indices02 {1}",
                        string.Format("{0}", ii).PadLeft(4),
                        EncodeListOfStrongWeakElements(strongWeakLists[ii]),
                        sb.ToString()));
                }
                if (bMatch3)
                {
                    StringBuilder sb = new StringBuilder();
                    for (int jj = 0; jj < strongWeakLists[ii].Count - 1; jj++)
                    {
                        sb.Append(string.Format(" {0}", indices02[jj] ^ 1));
                    }
                    JWriteLine(string.Format(
                        "strongWeakList[{0}] {1} matches indices02 reverse {2}",
                        string.Format("{0}", ii).PadLeft(4),
                        EncodeListOfStrongWeakElements(strongWeakLists[ii]),
                        sb.ToString()));
                }
#endif

                StrongWeakElement lastStrongWeakElement = strongWeakLists[ii][index];
#if QUEUE_ELEMENTS                
                lastStrongWeakElement.Index = -1; // match is StrongWeakList Index independent
#endif                
                if (!reverseDictionary.ContainsKey(lastStrongWeakElement))
                {
                    reverseDictionary.Add(lastStrongWeakElement, new List<int>());
                }
                reverseDictionary[lastStrongWeakElement].Add(ii);
            }

#if DEBUG_CRC
            timerReverseChains.Stop();
            TimeSpan timerElapsedReverseChains = timerReverseChains.Elapsed;
            JWriteLine(string.Format("CreateReverseChains {0} microseconds", timerElapsedReverseChains.TotalMicroseconds));
            JWriteLine(string.Format("strongWealList has {0} entries", strongWeakLists.Count));
            JWriteLine(string.Format("reverseDictionary has {0} entries", reverseDictionary.Count));
#endif
            int total = 0;

#if DEBUG_CRC
            double doubleDigits = Math.Log10(reverseDictionary.Count);
            int digits = (int)doubleDigits;
            digits++;
            int count = 0;
           

            double doubleCellLinkXdigits = Math.Log10(cellLinkXs.Count);
            int digitsCellLinkXs = (int)doubleCellLinkXdigits;
            digitsCellLinkXs++;

            foreach (KeyValuePair<StrongWeakElement, List<int>> kvp in reverseDictionary)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(string.Format("reverseDictionary[{0}]", string.Format("{0}", count++).PadLeft(digits)));
                sb.Append(string.Format(" lastCellIndex {0} {1} {2} {3}",
                    string.Format("{0}", kvp.Key.Value).PadLeft(digitsCellLinkXs),
                    EncodeStrongWeakElement(kvp.Key, cellLinkXs),
                    kvp.Key.Value,
                    Enum.GetName(typeof(StrongWeakType), kvp.Key.StrongWeak)));
                total += kvp.Value.Count;
                for (int ii = 0; ii < kvp.Value.Count; ii++)
                {
                    sb.Append(string.Format(" {0}",
                        string.Format("{0}", kvp.Value[ii]).PadLeft(digitsCellLinkXs)));
                }
                JWriteLine(sb.ToString());
            }
#endif            
#if !DEBUG_CRC
            foreach (KeyValuePair<StrongWeakElement, List<int>> kvp in reverseDictionary)
            {
                total += kvp.Value.Count;
            }
#endif
#if DEBUG_CRC
            JWriteLine(string.Format("{0} strongWeakLists in reverseDictionary", total));
#endif
            foreach (StrongWeakList strongWeakList in strongWeakLists)
            {
                // does this list end in a StrongWeakElement which is the mate to
                // an entry in the reverseDictionary
                StrongWeakElement lastStrongWeakElement = strongWeakList[strongWeakList.Count - 1];
                // what does the mate look like
                // it has the same StrongWeak Type as the element we are looking for
                // its Value (cellLinKX index) is the opposite evenness of the first link
                // in the chain
                int chainLinkXIndex = lastStrongWeakElement.Value;
                int mateLinkXIndex = chainLinkXIndex ^ 1;

                // Not Parallel - use new vs ListAndList.GetStrongweakElement
                StrongWeakElement mateStrongWeakElement =
#if !QUEUE_ELEMENTS
                    // StrongWeakElements are precreated
                    GetStrongWeakElementFromDictionary(mateLinkXIndex, lastStrongWeakElement.StrongWeak);

#endif
#if QUEUE_ELEMENTS
                    new StrongWeakElement(
                        //GetStrongWeakElement(
                        -1,        // match is StrongWeakList Index independent
                        mateLinkXIndex,
                        lastStrongWeakElement.StrongWeak);
#endif


#if DEBUG_CONTAINS_KEY
                JWriteLine(string.Format("\n**** mateStrongWeakElement {0} ****\n", EncodeStrongWeakElement(mateStrongWeakElement, cellLinkXs)));
#endif
#if DEBUG_CRC
                if ((lastStrongWeakElement.Value == 410) && reverseDictionary.ContainsKey(mateStrongWeakElement))
                {
#endif
#if !DEBUG_CRC
#if DEBUG_CONTAINS_KEY
                foreach (KeyValuePair<StrongWeakElement, List<int>> kvp1 in reverseDictionary)
                {
                    JWriteLine(string.Format(
                        "mate: Index {0} Value {1} SW {2} Inuse {3} key; Index {4} Value {5} SW {6} Innuse {7} equal? V&SP {8} {9}",
                        mateStrongWeakElement.Index,
                        mateStrongWeakElement.Value,
                        mateStrongWeakElement.StrongWeak,
                        mateStrongWeakElement.Inuse,
                        kvp1.Key.Index,
                        kvp1.Key.Value,
                        kvp1.Key.StrongWeak,
                        kvp1.Key.Inuse,
                        (mateStrongWeakElement.Value == kvp1.Key.Value) && (mateStrongWeakElement.StrongWeak == kvp1.Key.StrongWeak),
                        mateStrongWeakElement == kvp1.Key));
                }  
#endif
                if (reverseDictionary.ContainsKey(mateStrongWeakElement))
#endif
                {
#if DEBUG_CRC                    
                    JWriteLine(string.Format("mate to index {0} StrongWeakElement {1} is index {2} StrongWeakElement {3}",
                        chainLinkXIndex, EncodeStrongWeakElement(lastStrongWeakElement, cellLinkXs),
                        mateLinkXIndex, EncodeStrongWeakElement(mateStrongWeakElement, cellLinkXs)));
                    JWriteLine(string.Format("StrongWeakList {0} {1} ends in {2} {3} {4} mate ends in {5} {6} {7}",
                        EncodeListOfStrongWeakElements(strongWeakList),
                        EncodeStrongWeakList(strongWeakList, cellLinkXs),
                        EncodeStrongWeakElement(lastStrongWeakElement, cellLinkXs),
                        lastStrongWeakElement.Value,
                        Enum.GetName(typeof(StrongWeakType), lastStrongWeakElement.StrongWeak),
                        EncodeStrongWeakElement(mateStrongWeakElement, cellLinkXs),
                        mateStrongWeakElement.Value,
                        Enum.GetName(typeof(StrongWeakType), mateStrongWeakElement.StrongWeak)));
                    JWriteLine(string.Format("Found Mate in reverse dictionary"));
#endif

                    List<int> strongWeakListIndices = reverseDictionary[mateStrongWeakElement];

#if DEBUG_CRC
                    JWriteLine(string.Format("{0} strongWeakLinks ending in {1}",
                        strongWeakListIndices.Count,
                        EncodeStrongWeakElement(mateStrongWeakElement, cellLinkXs)));

                    for (int jj = 0; jj < strongWeakListIndices.Count; jj++)
                    {
                        JWriteLine(string.Format("strongWeakList[{0}] {1} {2}",
                            strongWeakListIndices[jj],
                            EncodeListOfStrongWeakElements(strongWeakLists[strongWeakListIndices[jj]]),
                            EncodeStrongWeakList(strongWeakLists[strongWeakListIndices[jj]], cellLinkXs)));

                    }
#endif
                    for (int ii = 0; ii < strongWeakListIndices.Count; ii++)
                    {
                        int strongWeakListIndex = strongWeakListIndices[ii];
                        int firstCellIndexSource = FirstCellFromCellLinkX(cellLinkXs[strongWeakList[0].Value]).Location;
                        int firstCellIndexTarget = FirstCellFromCellLinkX(cellLinkXs[strongWeakLists[strongWeakListIndices[ii]][0].Value]).Location;
                        int firstValueFromFirstCellSource = FirstValueFromCellLinkX(cellLinkXs[strongWeakList[0].Value]);
                        int firstValueFromFirstCellTarget = FirstValueFromCellLinkX(cellLinkXs[strongWeakLists[strongWeakListIndices[ii]][0].Value]);

                        // is this a loop of a contradiction
                        // value 0f the first cell in target is different => loop
                        // value 0f the first cell in target is the same => contradiction

#if DEBUG_CRC
                        if (firstCellIndexSource == firstCellIndexTarget)
                        {
                            string result = (firstValueFromFirstCellSource == firstValueFromFirstCellTarget) ? "Contradiction" : "Loop";

                            JWriteLine(string.Format("{0} FirstCellInSource {1} {2} Value {3} FirstCellInTarget {4} {5} Value {6}",
                                result.PadLeft("Contradiction".Length),
                                firstCellIndexSource, _cells[firstCellIndexSource].RowAndCol, firstValueFromFirstCellSource,
                                firstCellIndexTarget, _cells[firstCellIndexTarget].RowAndCol, firstValueFromFirstCellTarget));
                        }
#endif

                        if ((firstCellIndexSource == firstCellIndexTarget) &&
                                (firstValueFromFirstCellSource == firstValueFromFirstCellTarget))
                        {
                            //#if DEBUG_CRC
                            JWriteLine(string.Format("Index {0} TargetAndSource both begin with {1} {2}",
                                ii, firstCellIndexSource, _cells[firstCellIndexSource].RowAndCol));
                            //#endif
                            // create a concatenation of the Source and Target
                            // copy the source
                            StrongWeakList together = new StrongWeakList(strongWeakList.StrongWeak);
                            for (int jj = 0; jj < strongWeakList.Count; jj++)
                            {
#if DEBUG_CRC
                                JWriteLine(string.Format(" [{0}] Add from Source {1} {2}",
                                    together.Count,
                                    strongWeakList[jj].Value,
                                    Enum.GetName(typeof(StrongWeakType), strongWeakList[jj].StrongWeak)));
#endif
                                together.Add(strongWeakList[jj]);
                            }
                            for (int jj = strongWeakLists[ii].Count - 2; jj >= 0; jj--)
                            {

                                bool bIsStrong = ((together.Count & 1) == 0);
                                StrongWeakElement toAdd =
                                    new StrongWeakElement(
                                        //GetStrongWeakElement(
                                        strongWeakLists[strongWeakListIndex][jj].Value ^ 1,
                                        bIsStrong ? StrongWeakType.Strong : StrongWeakType.Weak);

#if DEBUG_CRC
                                JWriteLine(string.Format(" Target[{0}] {1} {2}",
                                    jj, strongWeakLists[strongWeakListIndex][jj].Value,
                                    Enum.GetName(typeof(StrongWeakType), strongWeakLists[ii][jj].StrongWeak)));

                                JWriteLine(string.Format(" [{0}] Add from Target {1} {2}",
                                    together.Count,
                                    toAdd.Value,
                                    Enum.GetName(typeof(StrongWeakType), toAdd.StrongWeak)));
#endif
                                together.Add(toAdd);
                            }

#if DEBUG_CRC
                            // verify strong/weak alternation
                            for (int jj = 0; jj < together.Count; jj++)
                            {
                                StrongWeakType theType = together[jj].StrongWeak;
                                StrongWeakType shouldBe = ((jj & 1) == 0) ? StrongWeakType.Strong : StrongWeakType.Weak;
                                if (theType != shouldBe)
                                {
                                    JWriteLine(string.Format("Alternation error {0}", jj));

                                }
                            }
#endif
                            List<Contradiction> contradictions = new List<Contradiction>();
                            int valueToKeep = ValueFromCellLinkX(cellLinkXs[strongWeakList[0].Value]);
                            for (int vv = 0; vv < 9; vv++)
                            {
                                if ((vv != valueToKeep) && (_cells[firstCellIndexSource].Maybe[vv]))
                                {
                                    contradictions.Add(new Contradiction(firstCellIndexSource, vv));
                                }
                            }
                            together.Contradictions = contradictions;

                            JWriteLine(string.Format("together has {0} elements", together.Count));
                            JWriteLine(string.Format("{0} {1}\n{2}",
                                EncodeListOfStrongWeakElements(together),
                                EncodeStrongWeakList(together, cellLinkXs),
                                EncodeContradictions(together.Contradictions)));

                            return together;
                        }
                    }
                }
            }
            return null; 
        }   
    }
}
