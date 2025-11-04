#define USE_DOTELLO
#define USE_DOTELLFPL
#define USE_DOTELLCB

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {

#if USE_DOTELLFPL
        private static bool bDoTellFPL = false;
#endif

#if USE_CHAIN_BACKWARDS_MAX_DEPTH
        public static int ChainBackwardsMaxDepth;
#endif
#if USE_CHAIN_BACKWARDS_INVOCATIONS
        public static int ChainBackwardsInvocations = 0;
#endif
#if USE_LOCAL_TIMER
        public static double ChainBackwardsTotalTime = 0;
#endif        

#if USE_DOTELLCB
        private static bool bDoTellCB = false;
#endif   
        // extend each chain to end before trying to eliminate a value
        private List<int> FindPreviousLinks(
            int depth, 
            int cellIndex,
            int cellValue,
            List<CellLink> bilevelStrongLinks
        )           
        {
            string stringDepth = EncodeDepth(depth);
#if USE_CHAIN_BACKWARDS_INVOCATIONS
            ChainBackwardsInvocations++;
#endif
#if USE_CHAIN_BACKWARDS_MAX_DEPTH
            if (depth > ChainBackwardsMaxDepth)
            {
                ChainBackwardsMaxDepth = depth;
            }
#endif            
           
#if USE_LOCAL_TIMER
            LocalTimer localTimer = new LocalTimer(depth);
            localTimer.Reset();
            localTimer.Start("Enter FindPreviousLinks");
#endif            

            Cell firstCell = _cells[cellIndex];
            // determine the value of the cell at the start of the chain
            int firstCellValue1 = -1;
            int firstCellValue2 = -1;
            bool bFirstCellHasTwoValues = ObtainBilevelValues(firstCell, ref firstCellValue1, ref firstCellValue2);
            // the first link has a value
            // the first cell has two values
            // one of these is used in the link
            // the other is the value of the cell
            int firstCellValue = (firstCellValue1 == cellValue) ? firstCellValue2 : firstCellValue1;
            //int firstCellValue = cellValue;

#if USE_DOTELLFPL
            if (bDoTellFPL)
            {
                Debug.WriteLine(string.Format("{0}firstCell {1} firstCellValue {2} cellValue {3} firstCellValue1 {4} firstCellValue2 {5}",
                    stringDepth, firstCell.RowAndCol, firstCellValue, cellValue, firstCellValue1, firstCellValue2));
            }
#endif
            List<int> backwardLinkIndices = new List<int>();
            // create a list of all strong links which precede the first link in the current chain
            for (int kk = 0; kk < bilevelStrongLinks.Count; kk++)
            {
                CellLink testLink = bilevelStrongLinks[kk];
                // find a bilevel strong link which has the first cell of the current first link
                // as its second cell and has the same value as the first cell in the link

#if USE_DOTELLFPL
                if (bDoTellFPL)
                {
                      if ((testLink.Value == firstCellValue) || 
                        (testLink.SecondCell.Location == firstCell.Location))
                    {
                        Debug.WriteLine(string.Format("{0}[{1}] firstCellValue {2} {3} firstCell.Location {4} {5} testlink {6}",
                            stringDepth,
                            kk,
                            firstCellValue,
                            testLink.Value == firstCellValue,
                            firstCell.Location,
                            testLink.SecondCell.Location == firstCell.Location,
                            EncodeBilevelCellLink(testLink)));
                    }
                }
#endif                


                if ((testLink.Value == firstCellValue) && 
                    (testLink.SecondCell.Location == firstCell.Location))
                {
                    // this is a candidate link
                    // however, it is not allowed if the first cell in the link
                    // already appears in the chain because the chain would then 
                    // be circular
                    bool bCellInChain = false;
                    // for (int cc = 0; cc < (chain.LinkIndices.Count) && !bFirstCellInChain; cc++)
                    // {
                    //     CellLink linkInChain = bilevelStrongLinks[chain.LinkIndices[cc]];
                    //     bCellInChain = testLink.FirstCell.Location = linkInChain.FirstCell.Location;
                    // }
                    
                    if (!bCellInChain)
                    {
                        // this link points to the first cell in the chain with
                        // the correct value AND it does not already appear in the chain
                        backwardLinkIndices.Add(kk);
                    }
                }
            }

#if USE_DOTELLO
            if (bDoTellO)
            {
                StringBuilder sb = new StringBuilder();
                try
                {
                    sb.AppendLine(string.Format("{0}FirstLinkInChain Value {1} {2}",
                        stringDepth, cellIndex, EncodeBilevelCellLink(bilevelStrongLinks[cellIndex])));
                }
                catch (Exception e)
                {
                    Debug.Write(EncodeCellsAsText(depth, _cells)); 
                    Debug.WriteLine(string.Format(
                        "{0}FindPreviousLinks(depth {1}, cellIndex {2}, cellValue {3}, bilevelStrongLinks.Count {4})",
                        stringDepth, depth, cellIndex, cellValue, bilevelStrongLinks.Count));
                }

                for (int ii = 0; ii < backwardLinkIndices.Count; ii++)
                {
                    sb.AppendLine(string.Format("{0} BackLinkIndices[{1}] {2}",
                        stringDepth, string.Format("{0}", ii).PadLeft(3),
                        EncodeBilevelCellLink(bilevelStrongLinks[backwardLinkIndices[ii]])));
                }

                Debug.Write(sb.ToString());
            }
#endif            

#if USE_LOCAL_TIMER
            localTimer.Finish("Exit ChainBackwardsClean");
            ChainBackwardsTotalTime += localTimer.Elapsed;
            localTimer.Reset();
#endif
            return backwardLinkIndices;
        }

        // return true if XYChain is true; false otherwise
        private bool ChainBackwards(
            int depth, 
            Chain chain,
            List<CellLink> bilevelStrongLinks,
            int targetIndex,
            int targetValue,
            List<TargetCell> targetCells,
            int targetCellsIndex,
            ref string chainDescription,
            ref Chain reverseChain
        )           
        {
            string stringDepth = EncodeDepth(depth);
#if USE_DOTELLCB            
            if (bDoTellCB)
            {
                Debug.WriteLine(stringDepth);
                Debug.WriteLine(string.Format("{0}ChainBackwards depth {1}", stringDepth, depth));
            } 
#endif                      

#if USE_CHAIN_BACKWARDS_INVOCATIONS
            ChainBackwardsInvocations++;
#endif
#if USE_CHAIN_BACKWARDS_MAX_DEPTH
            if (depth > ChainBackwardsMaxDepth)
            {
                ChainBackwardsMaxDepth = depth;
            }
#endif
#if USE_DOTELLO
            if (bDoTellO)
            {
                string hashKey = chain.CreateHashKey(bilevelStrongLinks);
                Debug.WriteLine(string.Format("{0}{1}", stringDepth, hashKey));
            }
#endif            

#if USE_DOTELLO
            if (bDoTellO)
            {
                Debug.WriteLine(string.Format("{0}Enter ChainBackwards({1})", stringDepth, depth));
            }
#endif            
           
#if USE_LOCAL_TIMER
            LocalTimer localTimer = new LocalTimer(depth);
            localTimer.Reset();
            localTimer.Start("Enter FindPreviousLinks");
#endif
            CellLink firstLink = bilevelStrongLinks[chain.LinkIndices[0]];
            Cell firstCell = firstLink.FirstCell;
#if USE_DOTELLCB            
            if (bDoTellCB)
            {
                Debug.WriteLine(string.Format("{0}FirstCell {1}", stringDepth, firstCell.RowAndCol));
            }
#endif            

            //determine the value of the cell at the start of the chain
            int firstCellValue1 = -1;
            int firstCellValue2 = -1;
            bool bFirstCellHasTwoValues = ObtainBilevelValues(firstCell, ref firstCellValue1, ref firstCellValue2);
            // the first link has a value
            // the first cell has two values
            // one of these is used in the link
            // the other is the value of the cell
            int firstCellValue = (firstCellValue1 == firstLink.Value) ? firstCellValue2 : firstCellValue1;
            
            // // we are chaining backwards
            // // the value of the first cell is the value of the link
            // int firstCellValue = firstLink.Value;

#if USE_DOTELLCB
            if (bDoTellCB)
            {
                int ll = 0;
                for (int kk = 0; kk < bilevelStrongLinks.Count; kk++)
                {
                    if (bilevelStrongLinks[kk].SecondCell.Location == firstCell.Location)
                    {
                        Debug.WriteLine(string.Format("{0}CandidateLink[{1}] Index {2} {3}",
                            stringDepth, ll++, kk, EncodeBilevelCellLink(bilevelStrongLinks[kk])));
                    }
                }
            }
#endif            

            List<int> backwardLinkIndices = new List<int>();
            // create a ist of all strong links which precede the first link in the current chain
            for (int kk = 0; kk < bilevelStrongLinks.Count; kk++)
            {
                CellLink testLink = bilevelStrongLinks[kk];

                // find a bilevel strong link which has the first cell of the current first link
                // as its second cell and has the same value as the first cell in the link
#if USE_DOTELLCB                
                if (bDoTellCB)
                {
                    if ((testLink.SecondCell.Location == firstCell.Location))
                    {
                        Debug.WriteLine(string.Format(
                            "{0}bilevelStrongLinks[{1}] {2} testLink.Value {3} firstCellValue {4} testLink.SecondCell.Location {5} firstCell.Location {6}",
                            stringDepth, kk, EncodeBilevelCellLink(bilevelStrongLinks[kk]), testLink.Value,
                            firstCellValue, testLink.SecondCell.Location, firstCell.Location));
                    }
                }
#endif                
       
                if ((testLink.Value == firstCellValue) && 
                    (testLink.SecondCell.Location == firstCell.Location))
                {
#if USE_DOTELLCB
                    if (bDoTellCB)
                    {
                        Debug.WriteLine(string.Format(
                            "{0}*** (testLink.Value == firstCellValue) && (testLink.SecondCell.Location == firstCell.Location",
                            stringDepth));
                    }
#endif
                    // this is a candidate link
                    // however, it is not allowed if the first cell in the link
                    // already appears in the chain because the chain would then 
                    // be circular
                    // NB: The last cell in the last link is implicitly in the chain

                    int indexLastCellInChain = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.Location;
                    int indexOfFirstCellInCandidateLink = bilevelStrongLinks[kk].FirstCell.Location;
                    bool bCellInChain = (indexLastCellInChain == indexOfFirstCellInCandidateLink);

#if USE_DOTELLCB
                    if (bDoTellCB)
                    {
                        Debug.WriteLine(string.Format("{0}{1} {2} == {3}", 
                            stringDepth, bCellInChain, indexLastCellInChain, indexOfFirstCellInCandidateLink));
                    
                        if (bCellInChain)
                        {
                            Debug.WriteLine(string.Format("{0}Candidate Link {1}",
                                stringDepth, EncodeBilevelCellLink(bilevelStrongLinks[kk])));
                            Debug.WriteLine(string.Format("{0}Cell Location {1} Name {2}",
                                stringDepth,
                                bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol,
                                indexLastCellInChain));
                        }
                    }
#endif                    

                    for (int cc = 0; cc < (chain.LinkIndices.Count) && !bCellInChain; cc++)
                    {
                        CellLink linkInChain = bilevelStrongLinks[chain.LinkIndices[cc]];
                        bCellInChain = (testLink.FirstCell.Location == linkInChain.FirstCell.Location);
                    }

                    if (!bCellInChain)
                    {
#if USE_DOTELLCB
                        if (bDoTellCB)
                        {
                            Debug.WriteLine(string.Format("{0}Add link {1} {2}",
                                stringDepth, kk, EncodeBilevelCellLink(bilevelStrongLinks[kk])));
                        }
#endif                        
                        // this link points to the first cell in the chain with
                        // the correct value AND it does not already appear in the chain
                        backwardLinkIndices.Add(kk);
                    }
                }
            }

#if USE_DOTELLO
           if (bDoTellO)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("{0}FirstLinkInChain Value {1} {2}",
                    stringDepth, chain.LinkIndices[0], 
                    EncodeBilevelCellLink(bilevelStrongLinks[chain.LinkIndices[0]])));

                for (int ii = 0; ii < backwardLinkIndices.Count; ii++)
                {
                    sb.AppendLine(string.Format("{0} BackLinkIndices[{1}] {2}",
                        stringDepth, string.Format("{0}", ii).PadLeft(3),
                        EncodeBilevelCellLink(bilevelStrongLinks[backwardLinkIndices[ii]])));
                }

                Debug.Write(sb.ToString());
            }
#endif            

            // set to true when we detect an XYchain
            bool bXYChainSeen = false;

            for (int ii = 0; ii < (backwardLinkIndices.Count) && !bXYChainSeen; ii++)
            {
#if USE_DOTELLCB
                if (bDoTellCB)
                {
                    Debug.WriteLine(string.Format("{0}>>> Test backwardLinkIndices[{1}] {2} {3} <<<",
                        stringDepth, ii, 
                        backwardLinkIndices[ii],
                        EncodeBilevelCellLink(bilevelStrongLinks[backwardLinkIndices[ii]])));
                }
#endif                
                Chain tempChain = new Chain(chain.CommonValue);
                tempChain.LinkIndices.Add(backwardLinkIndices[ii]);
                for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
                {
                    tempChain.LinkIndices.Add(chain.LinkIndices[cc]);
                }                

                if (bilevelStrongLinks[tempChain.LinkIndices[0]].FirstCell.Location == targetIndex)
                {
                    int value1 = -1;
                    int value2 = -1;
                    bool bFirstLinkHasTwoValues = ObtainBilevelValues(
                        bilevelStrongLinks[tempChain.LinkIndices[0]].FirstCell,
                        ref value1, ref value2);
                    // int valueOfFirstCell = (value1 == bilevelStrongLinks[tempChain.LinkIndices[0]].Value) ?
                    //     value2 : value1;
                    int valueOfFirstCell = bilevelStrongLinks[tempChain.LinkIndices[0]].Value;

                    // we have a complete backwards chain
                    // does it work forward
                    if (targetValue == valueOfFirstCell)
                    {
#if USE_DOTELLCB
                        if (bDoTellCB)
                        {
                            DisplayBilevelChain(depth, tempChain, bilevelStrongLinks);
                        }
#endif                        
                        List<int> candidate1ValueList = CellValues(value1, tempChain, bilevelStrongLinks);
                        List<int> candidate2ValueList = CellValues(value2, tempChain, bilevelStrongLinks);

                        int valueOfFirstCellGoingForward = candidate2ValueList[0];
                        int valueOfLastCellGoingBackward = candidate1ValueList[candidate2ValueList.Count - 1];

                        int valueOfFirstCellGoingForwardAlternate = candidate1ValueList[0];
                        int valueOfLastCellGoingBackwardAlternate = candidate2ValueList[candidate2ValueList.Count - 1];

                        
                        StringBuilder sb = new StringBuilder();
                        string hashKey2 = tempChain.CreateHashKey(bilevelStrongLinks);
                        sb.Append(string.Format("{0}", hashKey2));
#if USE_DOTELLCB
                       
                        if (bDoTellCB)
                        {
                            sb.AppendLine(string.Format("{0}Values of {1} are {2} {3}",
                                stringDepth, 
                                bilevelStrongLinks[tempChain.LinkIndices[0]].FirstCell.RowAndCol,
                                value1, value2));
                        }
#endif                        

                        for (int cc = 0; cc < candidate1ValueList.Count; cc++)
                        {
                            sb.Append(string.Format(" {0}", candidate1ValueList[cc]));
                        }
                        sb.Append(" |");
                        
                        for (int cc = 0; cc < candidate2ValueList.Count; cc++)
                        {
                            sb.Append(string.Format(" {0}", candidate2ValueList[cc]));
                        }
                        
                        bool bXYChain = (valueOfFirstCellGoingForward == valueOfLastCellGoingBackward) ||
                                        (valueOfFirstCellGoingForwardAlternate == valueOfLastCellGoingBackwardAlternate);                        ;

                        if (bXYChain)
                        {
                            bXYChainSeen = true;
                            sb.Append(" XYChain");
                            chainDescription = sb.ToString();

                            string labeledDescription = string.Format("{0}{1} {2}",
                                stringDepth.PadRight(25),
                                string.Format("{0}", xychainCount).PadLeft(6),
                                chainDescription);

                            xychainCount++;

                            Cell firstCellX  = bilevelStrongLinks[tempChain.LinkIndices[0]].FirstCell;
                            Cell lastCellX  = bilevelStrongLinks[tempChain.LinkIndices[tempChain.LinkIndices.Count - 1]].SecondCell;
                            
                            for (int tt = 0; tt < targetCells.Count; tt++)
                            {
                                int cell1Index = targetCells[tt].Cell1Index;
                                int cell2Index = targetCells[tt].Cell2Index;
                                if ((firstCellX.Location == targetCells[tt].Cell1Index) &&
                                    (lastCellX.Location == targetCells[tt].Cell2Index))
                                {
                                    string why = "";

                                    bool bValidChain = ValidateChain(
                                        tempChain, 
                                        bilevelStrongLinks, 
                                        candidate1ValueList,
                                        candidate2ValueList,
                                        ref why);
                
                                    if (bValidChain)
                                    {
#if USE_DOTELLTC                                        
                                        if (bDoTellTC)
                                        {
                                            Debug.WriteLine(string.Format("{0}VALID {1}",
                                                stringDepth.PadRight(25),
                                                labeledDescription));
                                        }
#endif                                        
                                        targetCells[targetCellsIndex].Valid = true;

#if USE_DOTELLTC
                                        if (bDoTellTC)
                                        {
                                            Debug.WriteLine(string.Format("{0}depth {1} index {2} {3} xychainCount {4} tt {5}",
                                                stringDepth.PadRight(25),
                                                depth,
                                                targetCellsIndex,
                                                EncodeTargetCell(0, targetCellsIndex, targetCells),
                                                xychainCount,
                                                tt));                 
                    
                                        }
#endif                                        
                                        reverseChain = tempChain;
#if USE_DOTELLTC                                        
                                        if (bDoTellTC)
                                        {
                                            Debug.WriteLine(string.Format("{0}ReverseChain Indices {1}",
                                                stringDepth, tempChain.LinkIndices.Count));
                                        }
#endif                                        
                                    }
                                }
                            }
                        }
                    }
                } 
                else
                {
                    bXYChainSeen = ChainBackwards(
                        depth + 1,
                        tempChain,
                        bilevelStrongLinks,
                        targetIndex,
                        targetValue,
                        targetCells,
                        targetCellsIndex,
                        ref chainDescription,
                        ref reverseChain);
                }
            }

#if USE_LOCAL_TIMER
            localTimer.Finish("Exit ChainBackwards");
            ChainBackwardsTotalTime += localTimer.Elapsed;
            localTimer.Reset();
#endif            

#if USE_DOTELLO
            if (bDoTellO)
            {
                Debug.WriteLine(string.Format("{0} Exit ChainBackwards({1})", stringDepth, depth));
            }
#endif            

            return bXYChainSeen;
        }

        private string EncodeChainAndValues(
            Chain chain,
            List<CellLink> bilevelStrongLinks)
        {
            int value1 = -1;
            int value2 = -1;
            bool bFirstLinkHasTwoValues = ObtainBilevelValues(
                bilevelStrongLinks[chain.LinkIndices[0]].FirstCell,
                ref value1, ref value2);
            int valueOfFirstCell = bilevelStrongLinks[chain.LinkIndices[0]].Value;

            List<int> candidate1ValueList = CellValues(value1, chain, bilevelStrongLinks);
            List<int> candidate2ValueList = CellValues(value2, chain, bilevelStrongLinks);

            int valueOfFirstCellGoingForward = candidate2ValueList[0];
            int valueOfLastCellGoingBackward = candidate1ValueList[candidate2ValueList.Count - 1];

            StringBuilder sb = new StringBuilder();
            string hashKey2 = chain.CreateHashKey(bilevelStrongLinks);
            sb.Append(string.Format("{0}", hashKey2));
            
            for (int cc = 0; cc < candidate1ValueList.Count; cc++)
            {
                sb.Append(string.Format(" {0}", candidate1ValueList[cc]));
            }
            sb.Append(" |");
            
            for (int cc = 0; cc < candidate2ValueList.Count; cc++)
            {
                sb.Append(string.Format(" {0}", candidate2ValueList[cc]));
            }
            
            bool bXYChain = valueOfFirstCellGoingForward == valueOfLastCellGoingBackward;

            if (bXYChain)
            {
                sb.Append(" XYChain");
            }
            return sb.ToString();
        }
    }
}
