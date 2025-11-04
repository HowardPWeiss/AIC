using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

// PropagateChainToCells returns List<Cell> bilevel cells which is no longer used

namespace Hello.Presentation
{
    public partial class Actions
    {
        // true to display cache summary
        private bool bSummarizeCaches = false;
       
     
        public class PropagateCache
        {
            string _chainHash;
            List<DroppedCell> _droppedCells;
            int _count;

            public PropagateCache()
            {
                _chainHash = "";
                _droppedCells = new List<DroppedCell>();  
                _count = 0;
            }

            public string ChainHash
            {
                get
                {
                    return _chainHash;
                }
                set
                { 
                    _chainHash = value;
                }
            }

            public List<DroppedCell> DroppedCells
            {
                get
                {
                    return _droppedCells;
                }
                set
                {
                    _droppedCells = value;
                }
            }

            public int Count
            {
                get
                {
                    return _count;  
                }
                set
                {
                    _count = value;
                }
            }
        }
        public static Dictionary<string, PropagateCache> caches = new Dictionary<string, PropagateCache>();

        private void SummarizeCaches()
        {
            if (bSummarizeCaches)
            {
                Debug.WriteLine("Summary of Caches");
                Debug.WriteLine(string.Format("Number of entries {0}", caches.Count));
                int count = 0;
                foreach (PropagateCache cache in caches.Values)
                {
                    if (cache.Count > 1)
                    {
                        Debug.WriteLine(string.Format("[{0}] entry {1} count {2} list size {3}",
                            ++count, cache.ChainHash, cache.Count, cache.DroppedCells.Count));
                    }

                }
            }
        }

        private List<DroppedCell> PropagateCellValueDroppedCached(
            int depth, 
            DroppedCell cellDropped,
            List<Cell> bivalueCells)
        {
            string stringDepth = EncodeDepth(depth);

#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
            PropagateCellValueDroppedDepth[depth]++;
#endif            
 
#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}PropagateCellValueDropped", stringDepth));
                Debug.WriteLine(string.Format("{0}cellDropped {1}", stringDepth, cellDropped.Cell.RowAndCol));
    
                //DisplaySinglelevelCells(depth, singlelevelCells);
            }
#endif            

            
            System.Diagnostics.Stopwatch timerPropagateCellValueDroppedOuter = new System.Diagnostics.Stopwatch();
            timerPropagateCellValueDroppedOuter.Restart();
          
#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format(
                    "Start PropagateCellValueDropped cellDropped {0} Dropped {1} Retained {2}",
                    EncodeBilevelCell(cellDropped.Cell), cellDropped.ValueDropped, cellDropped.ValueRetained));
            }
#endif            
            List<DroppedCell> droppedCells = new List<DroppedCell>();

            double totalMicrosecondPropagateCellValueDroppedInner = 0;

#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}{1} bivalueCells", stringDepth, bivalueCells.Count));
                for (int ii = 0; ii < bivalueCells.Count; ii++)
                {
                    Debug.WriteLine(string.Format("{0}bivalueCells[{1}] {2}",
                        stringDepth, ii, bivalueCells[ii].RowAndCol));
                }
            }
#endif            
            
            for (int cc = 0; cc < bivalueCells.Count; cc++)
            {
                // has this cell been dropped?
                Cell cellA1 = bivalueCells[cc];
                Cell cellA2 = cellDropped.Cell;
                bool bDroppedCell = IsSameCellRefLocation(ref cellA1, ref cellA2);

                for (int dd = 0; (dd < droppedCells.Count) && (!bDroppedCell); dd++)
                {
                    Cell cellB1 = bivalueCells[cc];
                    Cell cellB2 = droppedCells[dd].Cell;
                    bDroppedCell = IsSameCellRefLocation(ref cellB1, ref cellB2);
                }

                // if bDroppedCell then cell was dropped ignore it
                if (bDroppedCell)
                {
                    continue;
                }

                // does this cell see the cell that was dropped?
                if ((bivalueCells[cc].Row == cellDropped.Cell.Row) ||
                    (bivalueCells[cc].Column == cellDropped.Cell.Column) ||
                    (bivalueCells[cc].Box == cellDropped.Cell.Box))
                {
                    // yes
                    int value1 = -1;
                    int value2 = -1;
                    bool bHasTwoValue = ObtainBilevelValues(bivalueCells[cc], ref value1, ref value2);
                    // Are either of the values match the retained value of the dropped cell
                    // if so, drop that value from this cell
                    if ((value1 == cellDropped.ValueRetained) || (value2 == cellDropped.ValueRetained))
                    {
                        // yes
                        // drop this cell

                        // drop cellDropped.ValueRetained
                        // retain other value

                        int valueDropped = (value1 == cellDropped.ValueRetained) ? value1 : value2;
                        int valueRetained = (valueDropped == value1) ? value2 : value1;

                        DroppedCell cellToDrop = new DroppedCell(bivalueCells[cc], valueDropped,  valueRetained);

#if USE_DOTELLP
                        if (bDoTellP)
                        {
                            Debug.Write(stringDepth);
                            Debug.WriteLine(string.Format("drop {0} dropped {1} retained {2}",
                                cellToDrop.Cell.RowAndCol, cellToDrop.ValueDropped, cellToDrop.ValueRetained));
                        }
#endif
#if USE_DOTELLS                        
                        if (bDoTellS)
                        {
                            Debug.WriteLine(string.Format("{0}PropagateCellValueDropped Drop Cell {1}", 
                                stringDepth,
                                cellToDrop.Cell.RowAndCol));
                        }
#endif                        
                                              
                        droppedCells.Add(cellToDrop);
                       
                        // create a new list of bivalue cells without dropped cells
                        List<Cell> newBivalueCells = new List<Cell>();

                        for (int ii = 0; ii < bivalueCells.Count; ii++)
                        {                           
                            bool bDropThisCell = false;
                            for (int dd = 0; (dd < droppedCells.Count) && (!bDropThisCell); dd++)
                            {
                                Cell cellC1 = bivalueCells[ii];
                                Cell cellC2 = droppedCells[dd].Cell;
                                bDropThisCell = IsSameCellRefLocation(ref cellC1, ref cellC2); 
                            }
                            if (!bDropThisCell) 
                            newBivalueCells.Add(bivalueCells[ii]);
                        }

                        System.Diagnostics.Stopwatch timerPropagateCellValueDroppedInner = new System.Diagnostics.Stopwatch();
                        timerPropagateCellValueDroppedInner.Restart();
#if USE_DOTELLS
                        if (bDoTellS)
                        {
                            Debug.WriteLine("Recurse ropagateCellValueDropped");
                        }
#endif                        

                        List<DroppedCell> additionalDroppedCells = PropagateCellValueDropped(
                            depth  + 1,
                            cellToDrop,
                            newBivalueCells
                            );
                        
                        timerPropagateCellValueDroppedInner.Stop();
                        TimeSpan elapsedPropagateCellValueDroppedInner = timerPropagateCellValueDroppedInner.Elapsed;
                        double microsecondPropagateCellValueDroppedInner = elapsedPropagateCellValueDroppedInner.TotalMicroseconds;
                    
                        timerPropagateCellValueDroppedInnerInvocations++;
                        timerPropagateCellValueDroppedInnerTotalTime += microsecondPropagateCellValueDroppedInner;

                        totalMicrosecondPropagateCellValueDroppedInner += microsecondPropagateCellValueDroppedInner;
      
                        droppedCells = AddDroppedCellsToList(depth, droppedCells, additionalDroppedCells);
                    }                    
                }
            }
#if USE_DOTELLP            
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine("End PropagateCellValueDropped");
            }
#endif            

            timerPropagateCellValueDroppedOuter.Stop();
            TimeSpan elapsedPropagateCellValueDroppedOuter = timerPropagateCellValueDroppedOuter.Elapsed;
            double microsecondPropagateCellValueDroppedOuter = elapsedPropagateCellValueDroppedOuter.TotalMicroseconds;
                    
            timerPropagateCellValueDroppedOuterInvocations++;
            timerPropagateCellValueDroppedOuterTotalTime += 
                microsecondPropagateCellValueDroppedOuter - totalMicrosecondPropagateCellValueDroppedInner;
            return droppedCells;
        }

       
        private List<Cell> PropagateChainToCellsUseFirstCached(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks,
            ref List<DroppedCell> droppedCells,
            bool bUseFirst)
        {
            string stringDepth = EncodeDepth(depth);
            //Debug.WriteLine(string.Format("{0}PropagateChainToCellsUseFirstCached", stringDepth));
            
            string hashKey = chain.CreateHashKey(bilevelStrongLinks);

#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}Start PropagateChainToCellsUseFirst depth (1)",
                    stringDepth, depth));
                Debug.WriteLine(string.Format("{0}{1}", stringDepth, hashKey));
                Debug.WriteLine(string.Format("{0}{1} droppedCells", stringDepth, droppedCells.Count));
            }
#endif            
            
            System.Diagnostics.Stopwatch timerPropagateChainToCells = new System.Diagnostics.Stopwatch();
            timerPropagateChainToCells.Restart();
           

            // find bilevel cells
            List<Cell> bilevelCells = new List<Cell>();
            for (int cc = 0; cc < candidateCells.Count; cc++)
            {
                if (candidateCells[cc].ValueCount == 2)
                {
                    bilevelCells.Add(new Cell(candidateCells[cc]));
                }
            }

#if USE_DOTELLP
            if (bDoTellP)
            {
                DisplayIndentedMessage(stringDepth, string.Format("There are {0} bilevel cells", bilevelCells.Count));
            }
#endif
            double totalMicrosecondPropagateCellValueDropped = 0;

            for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
            {
                CellLink cellLink = bilevelStrongLinks[chain.LinkIndices[cc]];
#if USE_DOTELLP                
                if (bDoTellP)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("Processing chainIndex {0} {1} {2}",
                        cc, chain.LinkIndices[cc], EncodeBilevelCellLink(cellLink)));
                }
#endif                
                
                
                Cell firstCell = cellLink.FirstCell;
                // Test if this cell was already added to the dropped cell list
                // when we iterated on a previous link

                bool bAlreadyInDroppedList = false;
                for (int ii = 0; (ii < droppedCells.Count) && !bAlreadyInDroppedList; ii++)
                {
                    Cell cellA = droppedCells[ii].Cell;
                    bAlreadyInDroppedList = IsSameCellRefLocation(ref firstCell, ref cellA);
                }

                if (bAlreadyInDroppedList)
                {
                    continue;
                }

                int value1 = -1;
                int value2 = -1;
                bool bHasTwoValues = ObtainBilevelValues(firstCell, ref value1, ref value2);
                
                // drop the value of the link
                int valueDropped = cellLink.Value;
                int valueRetained = (value1 == cellLink.Value) ? value2 : value1;

                if (!bUseFirst)
                {
                    // swap dropped and retained values
                    int temp = valueRetained;
                    valueRetained = valueDropped;
                    valueDropped = temp;
                }
                DroppedCell cellToDrop = new DroppedCell(firstCell, valueDropped, valueRetained);
                droppedCells.Add(cellToDrop);

#if USE_DOTELLS
                if (bDoTellS)
                {
                    Debug.WriteLine(string.Format("{0}Add 1 cell to droppedCells Cell {1} Retained {2}",
                        stringDepth, cellToDrop.Cell.RowAndCol, cellToDrop.ValueRetained));
                }
#endif
#if USE_DOTELLS
                if (bDoTellS)
                {
                    Debug.WriteLine(string.Format("{0}PropagateChainToCellsUseFirst Drop Cell {1}", stringDepth, firstCell.RowAndCol));
                }
#endif
#if USE_DOTELLP
                if (bDoTellP)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("Dropped {0} Dropped {1} Retained {2}",
                        EncodeBilevelCell(cellToDrop.Cell), cellToDrop.ValueDropped, cellToDrop.ValueRetained));
                }
#endif
                // create a new list of bivalue cells without the dropped cell
                List<Cell> newBilevelCells = new List<Cell>();
                for (int ii = 0; ii < bilevelCells.Count; ii++)
                {
                    Cell cellA1 = bilevelCells[ii];
                    Cell cellA2 = cellToDrop.Cell;
                    if (IsSameCellRefLocation(ref cellA1, ref cellA2))
                    {
                        newBilevelCells.Add(bilevelCells[ii]);
                    }
                }

                System.Diagnostics.Stopwatch timerPropagateCellValueDropped = new System.Diagnostics.Stopwatch();
                timerPropagateCellValueDropped.Restart();
                

                List<DroppedCell> additionalDroppedCells = PropagateCellValueDroppedCached(
                    depth + 1,
                    cellToDrop,
                    newBilevelCells);

#if USE_DOTELLP
                if (bDoTellP)
                {
                    Debug.WriteLine(string.Format("{0}{1} additionalDroppedCells", stringDepth, additionalDroppedCells.Count));
                }
#endif
                timerPropagateCellValueDropped.Stop();
                TimeSpan elapsedPropagateCellValueDropped = timerPropagateCellValueDropped.Elapsed;
                double microsecondPropagateCellValueDropped = elapsedPropagateCellValueDropped.TotalMicroseconds;
                    
                timerPropagateCellValueDroppedInvocations++;
                timerPropagateCellValueDroppedTotalTime += microsecondPropagateCellValueDropped;

                totalMicrosecondPropagateCellValueDropped += microsecondPropagateCellValueDropped;
                
                droppedCells = AddDroppedCellsToList(depth, droppedCells, additionalDroppedCells);

                // eliminate all dropped cells from the list of bilevel cells
                
                List<Cell> oldBilevelCells = new List<Cell>();
                for (int ii = 0; ii < bilevelCells.Count; ii++)
                {
                    oldBilevelCells.Add(bilevelCells[ii]);
                }

                bilevelCells = new List<Cell>();

                
                for (int ii = 0; ii < oldBilevelCells.Count; ii++)
                {
                    bool bFoundInDropped = false;
                    for (int jj = 0; (jj < droppedCells.Count) && (!bFoundInDropped); jj++)
                    {
                        Cell cellB1 = oldBilevelCells[ii];
                        Cell cellB2 = droppedCells[jj].Cell;
                        bFoundInDropped = IsSameCellRefLocation(ref cellB1, ref cellB2);
                    }
                    if (!bFoundInDropped)    
                    {
                        bilevelCells.Add(oldBilevelCells[ii]);
                    }
                }
            }

#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("dropped {0} cells", droppedCells.Count));
            }
#endif
#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine("End PropagateChainToCells");
            }
#endif            

            timerPropagateChainToCells.Stop();
            TimeSpan elapsedPropagateChainToCells = timerPropagateChainToCells.Elapsed;
            double microsecondPropagateChainToCells = elapsedPropagateChainToCells.TotalMicroseconds;
                    
            timerPropagateChainToCellsInvocations++;
            timerPropagateChainToCellsTotalTime += 
                microsecondPropagateChainToCells - totalMicrosecondPropagateCellValueDropped;
            return bilevelCells;
        }

        // do normal and incremental calculation

        private List<Cell> PropagateChainToCellsCached(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks,
            ref List<DroppedCell> droppedCells)  
        {
            string stringDepth = EncodeDepth(depth);
            
            // declare bilevelCells outside the loop
            List<Cell> bilevelCells = new List<Cell>();

            
            for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
            {
                // process one link at a time
                Chain tempChain = new Chain(chain.CommonValue);
                tempChain.LinkIndices.Add(chain.LinkIndices[cc]);

                Chain tempChain2 = new Chain(chain.CommonValue);
                for (int cc1 = 0; cc1 <= cc; cc1++)
                {
                    tempChain2.LinkIndices.Add(chain.LinkIndices[cc1]);
                }

                string hashKey = tempChain2.CreateHashKey(bilevelStrongLinks);

                if (caches.ContainsKey(hashKey))
                {
                    PropagateCache cache = caches[hashKey];
                    // we already know the dropped cells
                    droppedCells = cache.DroppedCells;
                    cache.Count++;
                }
                else
                {   
                    // add results of new single link chain to dropped cells

                    bilevelCells = PropagateChainToCellsUseFirstCached(
                        depth, 
                        tempChain, 
                        candidateCells, 
                        bilevelStrongLinks, 
                        //ref droppedCells2,
                        ref droppedCells,
                        true);
                    PropagateCache cache = new PropagateCache();
                    cache.Count = 1;
                    cache.ChainHash = hashKey;
                    cache.DroppedCells = droppedCells;
                    caches.Add(hashKey, cache);
                }
            }

            return bilevelCells;
        }      
	}
}
