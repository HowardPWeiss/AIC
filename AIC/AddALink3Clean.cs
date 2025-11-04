using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public static int AddLink3CleanMaxDepth;
        // extend each chain to end before trying to eliminate a value
        private AddALinkStatus2 AddALink3Clean(
            int depth, 
            Chain chain, 
            List<Cell> candidateCells, 
            List<CellLink> bilevelStrongLinks,
            List<DroppedCell> initialDroppedCells
        )           
        {
            string stringDepth = EncodeDepth(depth);
            AddALink3Invocations++;
            if (depth > AddLink3CleanMaxDepth)
            {
                AddLink3CleanMaxDepth = depth;
            }

            AddALinkStatus2 addALinkStatus2 = new AddALinkStatus2();
            addALinkStatus2.bEndOfChain = false;
            addALinkStatus2.bCircularChain = false;
            addALinkStatus2.bExtendsChain = false;

#if USE_LOCAL_TIMER
            LocalTimer localTimer = new LocalTimer(depth);
            localTimer.Reset();
            localTimer.Start("Enter AddALink3");
#endif            

            List<int> branchLinkIndices = new List<int>();
            
            int lastLinkIndex = chain.LinkIndices[chain.LinkIndices.Count - 1];
            List<int> StrongLinksToTest = blc.NextLinks[lastLinkIndex];
            for (int kk = 0; kk < StrongLinksToTest.Count; kk++)
            {
                int ll = StrongLinksToTest[kk];
                AddALinkStatus2 localAddALinkStatus2X = DoesLinkExtendChain(depth, ll, chain, candidateCells, bilevelStrongLinks);
                if (localAddALinkStatus2X.bExtendsChain)
                {
                    branchLinkIndices.Add(ll);
                }
            }
            
            AddALinkStatus2 localAddALinkStatus2 = IsChainCircular(depth, chain, candidateCells, bilevelStrongLinks);
                        
            // is chain circular
            if (localAddALinkStatus2.bCircularChain)
            {
#if USE_DOTELLY                
                // yes - nothing to do
                if (bDoTellY)
                {
                    DisplayIndentedMessage(stringDepth, "Circular Chain");
                }
#endif                
            }
            else
            {
                // chain is not circular
                AddALinkStatus2 localAddALinkStatus2X = EliminateValueInCell(
                    depth,
                    chain,
                    candidateCells,
                    bilevelStrongLinks,
                    initialDroppedCells);

                addALinkStatus2.bEndOfChain = false;
                addALinkStatus2.bExtendsChain = true;
                                   
                if (localAddALinkStatus2X.bEliminatedCellChangedBilevelStatus)
                {
                    addALinkStatus2.bEliminatedCellChangedBilevelStatus = true;
                }                        
            }

            if (branchLinkIndices.Count == 0)
            {
#if USE_LOCAL_TIMER
                localTimer.Finish("No more branch indices");
                AddALink3TotalTime += localTimer.Elapsed;
                localTimer.Reset();
#endif                
                addALinkStatus2.bEndOfChain = true;
                addALinkStatus2.bExtendsChain = false;
                return addALinkStatus2;
            }

            if (addALinkStatus2.bEliminatedCellChangedBilevelStatus)
            {
#if USE_LOCAL_TIMER
                localTimer.Finish("EliminatedCellChangedBilevelStatus");
                AddALink3TotalTime += localTimer.Elapsed;
                localTimer.Reset();
#endif                
                return addALinkStatus2;
            }

            // extend the chain along branch

            for (int ii = 0; ii < branchLinkIndices.Count; ii++)
            {
                //  create tempChain with new last CellLink

                Chain tempChain = new Chain(chain.CommonValue);
                for (int jj = 0; jj < chain.LinkIndices.Count; jj++)
                {
                    tempChain.LinkIndices.Add(chain.LinkIndices[jj]);
                }
                tempChain.LinkIndices.Add(branchLinkIndices[ii]);

                // is there a contradiction - e.g. two dropped cells in rhe same row, col, box retained the same value

                List<DroppedCell> droppedCells = new List<DroppedCell>();

#if USE_LOCAL_TIMER
                localTimer.Finish("PrePropagateChainToCells");
                AddALink3TotalTime += localTimer.Elapsed;
                localTimer.Reset();
                localTimer.Start("PropagateChainToCells Start");
#endif
                bool bProcessThisChain = true;
                AddALinkStatus2 localAddALinkStatus2XX = IsChainCircular(depth, tempChain, candidateCells, bilevelStrongLinks);
                ChecksForCircularity++;
                if (localAddALinkStatus2XX.bCircularChain)
                {
                    CircularChainCount++;
                    bProcessThisChain = false; 
#if USE_DOTELLY                    
                    if (bDoTellY)
                    {                    
                        string tempHash1 = tempChain.CreateHashKey(bilevelStrongLinks);
                        Debug.WriteLine(string.Format("{0}TempChain circular {1}", stringDepth, tempHash1));
                    }
#endif                    
                }
                else
                {
                    NonCircularChainCount ++;
#if USE_DOTELLY                    
                    if (bDoTellY)
                    {
                        string tempHash1 = tempChain.CreateHashKey(bilevelStrongLinks);
                        Debug.WriteLine(string.Format("{0}TempChain non circular {1}", stringDepth, tempHash1));
                    }
#endif                    

                }
                if (bProcessThisChain)
                {
                    List<Cell> bilevelCells =  PropagateChainToCellsCached(                        
                        depth,
                        tempChain, 
                        candidateCells, 
                        bilevelStrongLinks, 
                        ref droppedCells
                    );
                }
         
#if USE_LOCAL_TIMER
                localTimer.Finish("PropagateChainToCells End");
                localTimer.Reset();
                localTimer.Start("Post PropagateChainToCells");
#endif                
                CellLink lastLink = bilevelStrongLinks[tempChain.LinkIndices[tempChain.LinkIndices.Count - 1]];
               
                bool bAnyLinkInvalid  = false;

                for (int cc = 0; (cc < tempChain.LinkIndices.Count) && !bAnyLinkInvalid; cc++)
                {
                    CellLink thisLink = bilevelStrongLinks[tempChain.LinkIndices[cc]];
                    Cell thisCell = thisLink.FirstCell;
                    int thisCellValue = ValueOfFirstCellInLink(cc, tempChain, bilevelStrongLinks);


                    int indexInDroppedCells = -1;
                    
                    // is this cell in the dropped cell list
                    for (int xx = 0; (xx < droppedCells.Count) && (indexInDroppedCells == -1); xx++)
                    {                    
                        //ifPropagateChainToCellsCached( (IsSameCellRefLocation(ref droppedCells[xx].Cell, ref thisCell))
                        Cell cellA = droppedCells[xx].Cell;
                        bool bInDroppedCellList = IsSameCellRefLocation(ref cellA, ref thisCell);

                        if (bInDroppedCellList) 
                        {
                            indexInDroppedCells = xx;
                            
                        }
                    }

                    if (indexInDroppedCells != -1)
                    { 
                        // yes
                        // does the cell value match the droppedCell value
                        
                        bAnyLinkInvalid = thisCellValue != droppedCells[indexInDroppedCells].ValueRetained;
                        
                        if (bAnyLinkInvalid)
                        {
#if USE_DOTELLI
                            if (bDoTellI)
                            {
                                List<DroppedCell> sortedList = droppedCells.OrderBy(o => o.Cell.RowAndCol).ToList();
                                for (int kk = 0; kk < sortedList.Count; kk++)
                                {
                                    Debug.WriteLine(string.Format("{0}sortedList[{1}] {2} Dropped {3} Retained {4}",
                                        stringDepth,
                                        kk,
                                        EncodeBilevelCell(sortedList[kk].Cell),
                                        sortedList[kk].ValueDropped,
                                        sortedList[kk].ValueRetained));
                                }
                            }
#endif

#if USE_DOTELLI
                            if (bDoTellI)
                            {
                                DisplayBilevelChain(depth, tempChain, bilevelStrongLinks);
                            }
#endif                            

#if USE_DOTELLI
                            if (bDoTellI)
                            {
                                Debug.WriteLine(string.Format("{0}Cell contradiction value Cell {1} at {2} thisCellValue {3} retainedValue {4}",
                                    stringDepth, 
                                    EncodeBilevelCell(droppedCells[indexInDroppedCells].Cell),
                                    indexInDroppedCells,
                                    thisCellValue, 
                                    droppedCells[indexInDroppedCells].ValueRetained));
                            }
#endif                            
                        }
                    }
                }

                bool bInvalid = false;

                if (!bAnyLinkInvalid)
                {
                    System.Diagnostics.Stopwatch timerAnyLinkValid = new System.Diagnostics.Stopwatch();
                    timerAnyLinkValid.Restart();
                    for (int jj = 0; (jj < droppedCells.Count - 1) && !bInvalid; jj++)
                    { 
                        for (int kk = jj + 1; (kk < droppedCells.Count) && !bInvalid; kk++)                        {
                            // do cells see each other?
                            if ((droppedCells[jj].Cell.Row == droppedCells[kk].Cell.Row) ||
                                (droppedCells[jj].Cell.Column == droppedCells[kk].Cell.Column) ||
                                (droppedCells[jj].Cell.Box == droppedCells[kk].Cell.Box))
                            {
                                bInvalid = droppedCells[jj].ValueRetained == droppedCells[kk].ValueRetained;

#if USE_DOTELLI
                                if (bDoTellI)
                                {
                                    DisplayBilevelChain(depth, tempChain, bilevelStrongLinks);
                                        Debug.WriteLine(string.Format(
                                        "{0}bInvalid {1} = droppedCells[jj {2} ] {3} .ValueRetained {4} == droppedCells[kk {5}] {6} .ValueRetained {7}",
                                        stringDepth,
                                        bInvalid,
                                        jj, 
                                        EncodeBilevelCell(droppedCells[jj].Cell),
                                        droppedCells[jj].ValueRetained,
                                        kk,
                                        EncodeBilevelCell(droppedCells[kk].Cell),
                                        droppedCells[kk].ValueRetained
                                        ));
                                }
#endif                                


                            }
                        }
                    }
                    timerAnyLinkValid.Stop();
                    TimeSpan elapsedAnyLinkValid = timerAnyLinkValid.Elapsed;
                    double microsecondAnyLinkValid = elapsedAnyLinkValid.TotalMicroseconds;
                    
                    timerAnyLinkValidInvocations++;
                    timerAnyLinkValidTotalTime += microsecondAnyLinkValid;
                }

                if (!bInvalid && !bAnyLinkInvalid)              
                {
                    // Try to extend the chain

                    int dropCount = droppedCells.Count;

#if USE_DOTELLY
                    if (bDoTellY)
                    {
                        Debug.Write(stringDepth);
                        Debug.WriteLine(string.Format("call AddALink3Clean"));
                    }
#endif                    
                    
#if USE_LOCAL_TIMER
                    localTimer.Finish("Start Recursion");
                    AddALink3TotalTime += localTimer.Elapsed;
                    localTimer.Reset();
#endif                    
                    
                    AddALinkStatus2 localAddALinkStatus2X = AddALink3Clean(
                        depth + 1, 
                        tempChain, 
                        candidateCells, 
                        bilevelStrongLinks,
                        droppedCells
                    );

#if USE_LOCAL_TIMER
                    localTimer.Reset();
                    localTimer.Start("End Recursion");
#endif
                    tempChain.Terminal = !localAddALinkStatus2X.bExtendsChain;
          
                    // if chain is circular, walk back down the chain until
                    // we reach a level wiEncodeBilevelth another branch
                    if (localAddALinkStatus2X.bCircularChain)
                    {
                        addALinkStatus2.bCircularChain = true;
#if USE_LOCAL_TIMER                        
                        localTimer.Finish("Circular Chain");
                        AddALink3TotalTime += localTimer.Elapsed;
                        localTimer.Reset();
#endif                        
                        return addALinkStatus2;
                    }

                    if (localAddALinkStatus2X.bEliminatedCellChangedBilevelStatus)
                    {
                        addALinkStatus2.bEliminatedCellChangedBilevelStatus = true;
                        break;
                    }
                }
                else
                {
                    AddALinkStatus2 localAddALinkStatus2X = EliminateValueInCell(
                        depth,
                        chain,
                        candidateCells,
                        bilevelStrongLinks,
                        initialDroppedCells);

                    if (localAddALinkStatus2X.bEliminatedCellChangedBilevelStatus)
                    {
                        addALinkStatus2.bEliminatedCellChangedBilevelStatus = true;
                    }                        

                
                    addALinkStatus2.bEndOfChain = true;
                    addALinkStatus2.bExtendsChain = false;
                    break;
                }
            }

#if USE_LOCAL_TIMER
            localTimer.Finish("Exit AddALink3Clean");
            AddALink3TotalTime += localTimer.Elapsed;
            localTimer.Reset();
#endif
            return addALinkStatus2;
        }
    }
}
